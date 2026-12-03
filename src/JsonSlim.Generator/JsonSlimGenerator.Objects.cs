using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Globalization;

namespace JsonSlim.Generator;

public sealed partial class JsonSlimGenerator
{
    private sealed partial class Binder
    {
        private ObjectReader BindObject(INamedTypeSymbol type)
        {
            var constructor = SelectConstructor(type);
            var members = BindMembers(type, constructor);
            var locals = new PlanList<string>(constructor.Parameters.Select(p =>
                $"{TypeName(p.Type)} arg{p.Ordinal} = {ParameterDefault(p)};"));
            // Register constructor-argument readers before deferred setters, retaining
            // the span decoder's discovery order while keeping members in wire-match order.
            var bound = new BoundMember[members.Count];
            for (int i = 0; i < members.Count; i++)
            {
                var member = members[i];
                if (member.Parameter is { } parameter)
                    bound[i] = new(member.Name, member.Required, parameter.Ordinal, BindRead(member.Type, member.Symbol), null);
            }
            var create = ConstructorCall(constructor);
            for (int i = 0; i < members.Count; i++)
            {
                var member = members[i];
                if (member.Parameter == null)
                    bound[i] = new(member.Name, member.Required, null, BindRead(member.Type, member.Symbol), BindAssignment(type, member));
            }
            return new ObjectReader(TypeName(type), type.IsReferenceType, create, locals, new(bound));
        }

        private Assignment BindAssignment(INamedTypeSymbol type, Member member)
        {
            string receiver = type.IsValueType ? "ref result" : "result";
            if (member.Symbol is IPropertySymbol { SetMethod: { } setter } &&
                (setter.IsInitOnly || !compilation.IsSymbolAccessibleWithin(setter, context)))
                return new Assignment(Accessor(setter), receiver);
            if (member.Symbol is IFieldSymbol field && !compilation.IsSymbolAccessibleWithin(field, context))
                return new Assignment(Accessor(field, $"({receiver})"), null);
            string target = SymbolEqualityComparer.Default.Equals(type, member.Symbol.ContainingType)
                ? "result" : $"(({TypeName(member.Symbol.ContainingType)})result)";
            return new Assignment(new CodeReference($"{target}.@{member.Symbol.Name}"), null);
        }

        private CodeReference ConstructorCall(IMethodSymbol constructor)
        {
            var type = constructor.ContainingType;
            var args = string.Join(", ", constructor.Parameters.Select(p => $"arg{p.Ordinal}"));
            if ((!HasRequiredMembers(type) || SetsRequiredMembers(constructor)) && CallsSelectedConstructor(constructor))
                return new CodeReference($"new {TypeName(type)}({args})");

            // Bind the original constructor signature directly. This also avoids an
            // object initializer overwriting absent required members' constructor defaults.
            return constructor.IsImplicitlyDeclared && type.IsValueType && constructor.Parameters.IsEmpty
                ? new CodeReference($"default({TypeName(type)})") : Accessor(constructor, $"({args})");
        }

        private bool CallsSelectedConstructor(IMethodSymbol selected)
        {
            var constructors = selected.ContainingType.InstanceConstructors;
            if (constructors.Length == 1 || !constructors.Any(other =>
                !SymbolEqualityComparer.Default.Equals(selected, other) &&
                (other.Parameters.Length == selected.Parameters.Length || other.Parameters.Any(p => p.IsOptional || p.IsParams)) &&
                compilation.IsSymbolAccessibleWithin(other, context)))
                return true;

            // Closing Model<T> can make (T) and (int) equally applicable. Ask Roslyn
            // which constructor the emitted call would use, including overload priorities.
            var parser = (ClassDeclarationSyntax)context.DeclaringSyntaxReferences[0].GetSyntax(cancellationToken);
            var semantics = compilation.GetSemanticModel(parser.SyntaxTree);
            // An array element has the type and variable classification of the generated
            // argument local, without introducing constant-expression conversions.
            var args = string.Join(", ", selected.Parameters.Select(p => $"default({TypeName(p.Type)}[])[0]"));
            var call = SyntaxFactory.ParseExpression($"new {TypeName(selected.ContainingType)}({args})");
            var bound = semantics.GetSpeculativeSymbolInfo(parser.OpenBraceToken.Span.End, call, SpeculativeBindingOption.BindAsExpression);
            return SymbolEqualityComparer.Default.Equals(bound.Symbol, selected);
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
                    ?? throw new ContractException(parameter, Rules.UnsupportedDefault, parameter.Name)
            };
            return $"({TypeName(parameter.Type)})({literal})";
        }
    }

    private sealed partial class Emitter
    {
        private void EmitObject(ObjectReader model)
        {
            var members = model.Members;
            Line("reader.BeginObject();");
            if (model.ParameterLocals.Count == 0)
            {
                Line($"var result = {Resolve(model.Constructor)};");
                EmitOnDeserializing(model);
                EmitTrackedMemberLoop(members, member => Line(Write(member.Setter!, Read(member.Read))));
                // System.Text.Json invokes this callback before checking required properties on an existing instance.
                EmitOnDeserialized(model);
                EmitRequiredChecks(members);
            }
            else
            {
                EmitConstructorBoundObject(model);
                EmitOnDeserialized(model);
            }
            Line("return result;");
            if (members.Count >= IndexedDispatchThreshold) EmitMatcher(members.Select(m => m.Name));
        }

        private void EmitTrackedMemberLoop(PlanList<BoundMember> members, Action<BoundMember> read)
        {
            for (int i = 0; i < members.Count; i++)
                if (members[i].Required) Line($"bool seen{i} = false;");

            EmitMemberLoop(members, (member, index) =>
            {
                if (member.Required) Line($"seen{index} = true;");
                read(member);
            });
        }

        private void EmitRequiredChecks(PlanList<BoundMember> members)
        {
            for (int i = 0; i < members.Count; i++)
            {
                if (!members[i].Required) continue;
                var name = SymbolDisplay.FormatLiteral(members[i].Name, true);
                Line($"if (!seen{i}) reader.ThrowMissingProperty({name});");
            }
        }

        private void EmitConstructorBoundObject(ObjectReader model)
        {
            var members = model.Members;
            foreach (string local in model.ParameterLocals) Line(local);

            bool hasSetters = members.Any(member => member.Parameter == null);
            bool replaySetters = !streaming && hasSetters && typesWithStartingCallbacks.Contains(model.Type);
            if (replaySetters)
                Line("var objectStart = reader;");
            else if (hasSetters)
                Line($"global::System.Collections.Generic.List<{PrivateName("ApplySetter")}<{model.Type}>>? pending = null;");

            EmitTrackedMemberLoop(members, member =>
            {
                if (member.Parameter is { } parameter)
                    Line($"arg{parameter} = {Read(member.Read)};");
                else if (replaySetters)
                    Line("reader.SkipValue();");
                else
                {
                    Line($"var value = {Read(member.Read)};");
                    Open($"(pending ??= new()).Add((ref {model.Type} result) =>");
                    Line(Write(member.Setter!, "value"));
                    Close(");");
                }
            });
            EmitRequiredChecks(members);
            Line($"var result = {Resolve(model.Constructor)};");
            EmitOnDeserializing(model);
            if (replaySetters)
            {
                Line("reader = objectStart;");
                EmitMemberLoop(members, (member, _) =>
                    Line(member.Setter is { } setter ? Write(setter, Read(member.Read)) : "reader.SkipValue();"));
            }
            else if (hasSetters)
                Line("if (pending != null) foreach (var apply in pending) apply(ref result);");
        }

        private void EmitMemberLoop(PlanList<BoundMember> members, Action<BoundMember, int> emit)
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
                    Open($"{(i == 0 ? "if" : "else if")} (escaped ? {SpanReaderType}.NameEquals(name, {key}) : " +
                        $"global::System.MemoryExtensions.SequenceEqual<byte>(name, {key}))");
                    emit(members[i], i);
                    Close();
                }
                Line(members.Count == 0 ? "reader.SkipValue();" : "else reader.SkipValue();");
            }
            Close();
            Line("while (reader.MoreMembers((byte)'}'));");
            Close();
        }
    }
}
