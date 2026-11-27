using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Globalization;

namespace JsonSkim.Generator;

public sealed partial class ProjectionGenerator
{
    private sealed partial class Emitter
    {
        private void EmitObject(INamedTypeSymbol type)
        {
            if (type.AllInterfaces.Any(i => i.ToDisplayString() is JsonNamespace + "IJsonOnDeserializing" or JsonNamespace + "IJsonOnDeserialized"))
                throw new ContractException(type, $"'{type}' uses unsupported deserialization callbacks.");

            var constructor = SelectConstructor(type);
            var members = BindMembers(type, constructor);
            Line("reader.BeginObject();");
            if (constructor.Parameters.IsEmpty)
            {
                Line($"var result = {ConstructorCall(constructor)};");
                EmitCheckedMemberLoop(members, member => EmitMemberWrite(type, member));
            }
            else
            {
                EmitConstructorBoundObject(constructor, members);
            }
            Line("return result;");
            if (members.Count >= IndexedDispatchThreshold) EmitMatcher(members.Select(m => m.Name));
        }

        private string ConstructorCall(IMethodSymbol constructor)
        {
            var type = constructor.ContainingType;
            var args = string.Join(", ", constructor.Parameters.Select(p => $"arg{p.Ordinal}"));
            if (!HasRequiredMembers(type) || SetsRequiredMembers(constructor))
                return $"new {TypeName(type)}({args})";

            // Presence is validated while reading. An object initializer would invoke
            // setters for absent members and overwrite their constructor defaults.
            return constructor.IsImplicitlyDeclared && type.IsValueType
                ? $"default({TypeName(type)})" : $"{Accessor(constructor)}({args})";
        }

        private void EmitCheckedMemberLoop(List<Member> members, Action<Member> read)
        {
            for (int i = 0; i < members.Count; i++)
                if (members[i].Required) Line($"bool seen{i} = false;");

            EmitMemberLoop(members, (member, index) =>
            {
                if (member.Required) Line($"seen{index} = true;");
                read(member);
            });

            for (int i = 0; i < members.Count; i++)
            {
                if (!members[i].Required) continue;
                var message = SymbolDisplay.FormatLiteral($"Missing required property '{members[i].Name}'.", true);
                Line($"if (!seen{i}) throw new global::System.Text.Json.JsonException({message});");
            }
        }

        private void EmitConstructorBoundObject(IMethodSymbol constructor, List<Member> members)
        {
            var type = constructor.ContainingType;
            foreach (var p in constructor.Parameters)
                Line($"{TypeName(p.Type)} arg{p.Ordinal} = {ParameterDefault(p)};");

            bool hasSetters = members.Any(member => member.Parameter == null);
            if (hasSetters)
            {
                if (streaming) Line($"global::System.Collections.Generic.List<{PrivateName("ApplySetter")}<{TypeName(type)}>>? pending = null;");
                else
                {
                    Line("var membersStart = reader;");
                    Line("bool hasSetters = false;");
                }
            }

            EmitCheckedMemberLoop(members, member =>
            {
                if (member.Parameter is { } parameter)
                    Line($"arg{parameter.Ordinal} = {ReadExpression(member.Type, member.Symbol)};");
                else
                    EmitDeferredSetter(type, member);
            });
            Line($"var result = {ConstructorCall(constructor)};");
            if (hasSetters) EmitDeferredAssignments(type, members);
        }

        private void EmitDeferredSetter(INamedTypeSymbol type, Member member)
        {
            if (streaming)
            {
                Line($"var value = {ReadExpression(member.Type, member.Symbol)};");
                Open($"(pending ??= new()).Add((ref {TypeName(type)} result) =>");
                EmitMemberWrite(type, member, "value");
                Close(");");
            }
            else
            {
                Line("hasSetters = true;");
                Line("reader.SkipValue();");
            }
        }

        private void EmitDeferredAssignments(INamedTypeSymbol type, List<Member> members)
        {
            if (streaming)
            {
                Line("if (pending != null) foreach (var apply in pending) apply(ref result);");
                return;
            }

            // Re-read span-backed setters in wire order, including duplicates.
            Open("if (hasSetters)");
            Line("reader = membersStart;");
            EmitMemberLoop(members, (member, _) =>
            {
                if (member.Parameter == null) EmitMemberWrite(type, member);
                else Line("reader.SkipValue();");
            });
            Close();
        }

        private static string ParameterDefault(IParameterSymbol parameter)
        {
            if (!parameter.HasExplicitDefaultValue || parameter.ExplicitDefaultValue is not { } value) return "default";
            var culture = CultureInfo.InvariantCulture;
            string literal = value switch
            {
                decimal n => n.ToString(culture) + "M",
                float n when float.IsNaN(n) => "float.NaN",
                float n when float.IsInfinity(n) => n > 0 ? "float.PositiveInfinity" : "float.NegativeInfinity",
                float n => n.ToString("R", culture) + "F",
                double n when double.IsNaN(n) => "double.NaN",
                double n when double.IsInfinity(n) => n > 0 ? "double.PositiveInfinity" : "double.NegativeInfinity",
                double n => n.ToString("R", culture) + "D",
                uint n => n.ToString(culture) + "U",
                long n => n.ToString(culture) + "L",
                ulong n => n.ToString(culture) + "UL",
                DateTime dt => $"new global::System.DateTime({dt.Ticks.ToString(culture)}L)",
                _ => SymbolDisplay.FormatPrimitive(value, quoteStrings: true, useHexadecimalNumbers: false)
                    ?? throw new ContractException(parameter, $"Unsupported constructor default for '{parameter.Name}'.")
            };
            return $"({TypeName(parameter.Type)})({literal})";
        }

        private void EmitMemberLoop(List<Member> members, Action<Member, int> emit)
        {
            Open("if (reader.HasMembers((byte)'}'))");
            Open("do");
            Line(streaming
                ? $"var name = reader.ReadPropertyName({members.Select(m => m.Name.Length * 6).DefaultIfEmpty().Max()}, out bool escaped);"
                : "var name = reader.ReadPropertyName(out bool escaped);");
            if (members.Count >= IndexedDispatchThreshold)
            {
                Open("switch (MatchName(name, escaped))");
                for (int i = 0; i < members.Count; i++)
                {
                    Open($"case {i}:");
                    emit(members[i], i);
                    Line("break;");
                    Close();
                }
                Line("default: reader.SkipValue(); break;");
                Close();
            }
            else
            {
                for (int i = 0; i < members.Count; i++)
                {
                    string key = SymbolDisplay.FormatLiteral(members[i].Name, true) + "u8";
                    Open($"{(i == 0 ? "if" : "else if")} (escaped ? {SpanReaderType}.NameEquals(name, {key}) : global::System.MemoryExtensions.SequenceEqual<byte>(name, {key}))");
                    emit(members[i], i);
                    Close();
                }
                Line(members.Count == 0 ? "reader.SkipValue();" : "else reader.SkipValue();");
            }
            Close();
            Line("while (reader.MoreMembers((byte)'}'));");
            Close();
        }

        private void EmitMemberWrite(INamedTypeSymbol type, Member m, string? value = null)
        {
            value ??= ReadExpression(m.Type, m.Symbol);
            if (m.Symbol is IPropertySymbol { SetMethod: { IsInitOnly: true } setter })
            {
                Line($"{Accessor(setter)}({(type.IsValueType ? "ref " : "")}result, {value});");
                return;
            }
            string target = SymbolEqualityComparer.Default.Equals(type, m.Symbol.ContainingType)
                ? "result" : $"(({TypeName(m.Symbol.ContainingType)})result)";
            Line($"{target}.@{m.Symbol.Name} = {value};");
        }
    }
}
