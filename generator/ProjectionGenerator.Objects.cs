using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Globalization;

namespace IsraelLot.SimdJson.Generator;

public sealed partial class ProjectionGenerator
{
    private sealed partial class Emitter
    {
        private sealed class Member(ISymbol symbol, ITypeSymbol type, string jsonName, bool writable, bool required)
        {
            public ISymbol Symbol { get; } = symbol;
            public ITypeSymbol Type { get; } = type;
            public string Name { get; } = jsonName;
            public bool Writable { get; } = writable;
            public bool Required { get; } = required;
            public bool Ignored { get; } = IgnoredOnRead(symbol);
            public IParameterSymbol? Parameter { get; set; }
        }

        private static bool SetsRequiredMembers(IMethodSymbol ctor) => ctor.GetAttributes().Any(a =>
            a.AttributeClass?.ToDisplayString() == "System.Diagnostics.CodeAnalysis.SetsRequiredMembersAttribute");

        private static bool HasRequiredMembers(INamedTypeSymbol type)
        {
            for (var t = type; t != null; t = t.BaseType)
                if (t.GetMembers().Any(s => s is IPropertySymbol { IsRequired: true } or IFieldSymbol { IsRequired: true }))
                    return true;
            return false;
        }

        private IMethodSymbol SelectConstructor(INamedTypeSymbol type)
        {
            if (type.IsAbstract || type.IsFileLocal || !compilation.IsSymbolAccessibleWithin(type, context))
                throw new ContractException(type, $"'{type}' must be concrete and accessible to the projection context.");
            var annotated = type.InstanceConstructors.Where(c => HasJsonAttribute(c, "JsonConstructorAttribute")).ToArray();
            var publicCtors = type.InstanceConstructors.Where(c => c.DeclaredAccessibility == Accessibility.Public).ToArray();
            var ctor = annotated.Length switch
            {
                0 => publicCtors.FirstOrDefault(c => c.Parameters.Length == 0) ??
                    (publicCtors.Length == 1 ? publicCtors[0] : null),
                1 => annotated[0],
                _ => null
            };
            if (ctor == null || !compilation.IsSymbolAccessibleWithin(ctor, context) || ctor.Parameters.Any(p => p.RefKind != RefKind.None))
                throw new ContractException(type, $"'{type}' needs an unambiguous accessible JSON constructor.");
            return ctor;
        }

        private List<Member> BindMembers(INamedTypeSymbol type, IMethodSymbol ctor)
        {
            var members = new List<Member>();
            var overridden = new HashSet<IPropertySymbol>(SymbolEqualityComparer.Default);
            for (var t = type; t != null && t.SpecialType is not (SpecialType.System_Object or SpecialType.System_ValueType); t = t.BaseType)
            {
                RejectContractAttributes(t);
                foreach (var symbol in t.GetMembers())
                {
                    if (symbol.IsStatic) continue;
                    bool include = HasJsonAttribute(symbol, "JsonIncludeAttribute");
                    ITypeSymbol memberType;
                    bool writable, keywordRequired;
                    if (symbol is IPropertySymbol p && !p.IsIndexer && !overridden.Contains(p))
                    {
                        for (var parent = p.OverriddenProperty; parent != null; parent = parent.OverriddenProperty) overridden.Add(parent);
                        if (p.DeclaredAccessibility != Accessibility.Public && !include) continue;
                        memberType = p.Type;
                        writable = p.SetMethod != null && (p.SetMethod.DeclaredAccessibility == Accessibility.Public ||
                            include && compilation.IsSymbolAccessibleWithin(p.SetMethod, context));
                        if (include && p.SetMethod != null && !writable)
                            throw new ContractException(p, $"Setter of '{p}' is inaccessible to the projection context.");
                        keywordRequired = p.IsRequired;
                    }
                    else if (symbol is IFieldSymbol field && include)
                    {
                        if (!compilation.IsSymbolAccessibleWithin(field, context))
                            throw new ContractException(field, $"Field '{field}' is inaccessible to the projection context.");
                        memberType = field.Type;
                        writable = !field.IsReadOnly;
                        keywordRequired = field.IsRequired;
                    }
                    else continue;

                    var name = symbol.GetAttributes().FirstOrDefault(a =>
                        a.AttributeClass?.ToDisplayString() == JsonNamespace + "JsonPropertyNameAttribute");
                    string key = name == null ? symbol.Name : name.ConstructorArguments[0].Value as string ??
                        throw new ContractException(symbol, $"'{symbol}' has a null JSON property name.");
                    if (members.Any(m => m.Symbol.Name == symbol.Name && m.Name == key)) continue; // Hidden base member.
                    var member = new Member(symbol, memberType, key, writable,
                        HasJsonAttribute(symbol, "JsonRequiredAttribute") || keywordRequired && !SetsRequiredMembers(ctor));
                    if (!member.Ignored) RejectContractAttributes(symbol);
                    members.Add(member);
                }
            }

            foreach (var parameter in ctor.Parameters)
            {
                var matches = members.Where(m => string.Equals(m.Symbol.Name, parameter.Name, StringComparison.OrdinalIgnoreCase) &&
                    SymbolEqualityComparer.Default.Equals(m.Type, parameter.Type)).ToArray();
                if (matches.Length != 1)
                    throw new ContractException(parameter, $"Constructor parameter '{parameter.Name}' must match one CLR member by name and type.");
                matches[0].Parameter = parameter;
            }

            var keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var m in members)
            {
                if (m.Required && (m.Ignored || !m.Writable && m.Parameter == null))
                    throw new ContractException(m.Symbol, $"Required member '{m.Symbol}' must be readable from JSON.");
                if (!m.Ignored && (m.Writable || m.Parameter != null) && !keys.Add(m.Name))
                    throw new ContractException(m.Symbol, $"Duplicate JSON property name '{m.Name}' in '{type}'.");
            }
            return members.Where(m => !m.Ignored && (m.Writable || m.Parameter != null)).ToList();
        }

        private void EmitStrictObject(INamedTypeSymbol type)
        {
            if (type.AllInterfaces.Any(i => i.ToDisplayString() is JsonNamespace + "IJsonOnDeserializing" or JsonNamespace + "IJsonOnDeserialized"))
                throw new ContractException(type, $"'{type}' uses unsupported deserialization callbacks.");
            var ctor = SelectConstructor(type);
            var members = BindMembers(type, ctor);
            bool delayed = ctor.Parameters.Length != 0;
            bool replay = delayed && members.Any(m => m.Parameter == null);
            var args = new List<string>();
            foreach (var p in ctor.Parameters)
            {
                string arg = $"arg{p.Ordinal}";
                args.Add(arg);
                Line($"{TypeName(p.Type)} {arg} = {ParameterDefault(p)};");
            }

            string create = $"new {TypeName(type)}({string.Join(", ", args)})";
            // A required-member object initializer would invoke setters even for absent input.
            // Invoke the actual constructor and check presence independently, as the serializer does.
            if (HasRequiredMembers(type) && !SetsRequiredMembers(ctor))
                create = ctor.IsImplicitlyDeclared && type.IsValueType ? $"default({TypeName(type)})" :
                    $"{Accessor(ctor)}({string.Join(", ", args)})";

            Line("reader.BeginObject();");
            if (!delayed) Line($"var result = {create};");
            if (replay && streaming)
                Line($"global::System.Collections.Generic.List<ApplySetter<{TypeName(type)}>>? pending = null;");
            else if (replay)
            {
                Line("var membersStart = reader;");
                Line("bool hasSetters = false;");
            }
            for (int i = 0; i < members.Count; i++)
                if (members[i].Required) Line($"bool seen{i} = false;");

            EmitMemberLoop(members, (m, i) =>
            {
                if (m.Required) Line($"seen{i} = true;");
                if (m.Parameter != null) Line($"arg{m.Parameter.Ordinal} = {ReadExpression(m.Type, m.Symbol)};");
                else if (delayed && streaming)
                {
                    Line($"var value = {ReadExpression(m.Type, m.Symbol)};");
                    Line($"(pending ??= new()).Add((ref {TypeName(type)} result) =>");
                    Line("{");
                    EmitMemberWrite(type, m, "value");
                    Line("});");
                }
                else if (delayed)
                {
                    Line("hasSetters = true;");
                    Line("reader.SkipValue();");
                }
                else EmitMemberWrite(type, m);
            });

            for (int i = 0; i < members.Count; i++)
                if (members[i].Required)
                    Line($"if (!seen{i}) throw new global::System.Text.Json.JsonException({SymbolDisplay.FormatLiteral($"Missing required property '{members[i].Name}'.", true)});");
            if (delayed) Line($"var result = {create};");
            if (replay && streaming)
                Line("if (pending != null) foreach (var apply in pending) apply(ref result);");
            else if (replay)
            {
                // Constructor-bound values are now available. Apply remaining setters in input order,
                // including duplicate names, without allocating a list of boxed pending values.
                Open("if (hasSetters)");
                Line("reader = membersStart;");
                EmitMemberLoop(members, (m, _) =>
                {
                    if (m.Parameter == null) EmitMemberWrite(type, m);
                    else Line("reader.SkipValue();");
                });
                Close();
            }
            Line("return result;");
            if (members.Count >= IndexedDispatchThreshold) EmitMatcher(members.Select(m => m.Name));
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
                    Open($"{(i == 0 ? "if" : "else if")} (escaped ? {spanReaderType}.NameEquals(name, {key}) : global::System.MemoryExtensions.SequenceEqual<byte>(name, {key}))");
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
