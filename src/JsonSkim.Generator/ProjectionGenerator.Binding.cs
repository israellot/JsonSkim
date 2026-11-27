using Microsoft.CodeAnalysis;

namespace JsonSkim.Generator;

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
            var ignoredOverrides = new HashSet<IPropertySymbol>(SymbolEqualityComparer.Default);
            for (var t = type; t != null && t.SpecialType is not (SpecialType.System_Object or SpecialType.System_ValueType); t = t.BaseType)
            {
                RejectContractAttributes(t);
                foreach (var symbol in t.GetMembers())
                {
                    if (symbol.IsStatic) continue;
                    bool include = HasJsonAttribute(symbol, "JsonIncludeAttribute");
                    if (!include && (symbol is IFieldSymbol || symbol is IPropertySymbol { DeclaredAccessibility: not Accessibility.Public }))
                    {
                        if (symbol is (IFieldSymbol { IsRequired: true } or IPropertySymbol { IsRequired: true }) && !SetsRequiredMembers(ctor))
                            throw new ContractException(symbol, $"Required member '{symbol}' needs [JsonInclude] or a constructor marked [SetsRequiredMembers].");
                        continue;
                    }

                    ITypeSymbol memberType;
                    bool writable, keywordRequired;
                    if (symbol is IPropertySymbol p && !p.IsIndexer && !ignoredOverrides.Contains(p))
                    {
                        // Distinct wire names on overrides and base declarations can target the same
                        // virtual setter. An ignored override suppresses that entire override chain.
                        if (IgnoredOnRead(p))
                            for (var parent = p.OverriddenProperty; parent != null; parent = parent.OverriddenProperty)
                                ignoredOverrides.Add(parent);
                        memberType = p.Type;
                        writable = p.SetMethod != null && (p.SetMethod.DeclaredAccessibility == Accessibility.Public ||
                            include && compilation.IsSymbolAccessibleWithin(p.SetMethod, context));
                        if (include && p.SetMethod != null && !writable)
                            throw new ContractException(p, $"Setter of '{p}' is inaccessible to the projection context.");
                        keywordRequired = p.IsRequired;
                    }
                    else if (symbol is IFieldSymbol field)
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
                    if (members.Any(m => !m.Ignored && m.Symbol.Name == symbol.Name && m.Name == key)) continue; // Hidden base member.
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
                // An ignored hiding member leaves its base member available for binding.
                if (matches.Any(m => !m.Ignored)) matches = matches.Where(m => !m.Ignored).ToArray();
                if (matches.Length == 0 || matches.Any(m => !SymbolEqualityComparer.Default.Equals(
                    OriginalProperty(m.Symbol), OriginalProperty(matches[0].Symbol))))
                    throw new ContractException(parameter, $"Constructor parameter '{parameter.Name}' must match one CLR member by name and type.");
                foreach (var match in matches) match.Parameter = parameter;
            }

            var keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var m in members)
            {
                if (m.Required && (m.Ignored || !m.Writable && m.Parameter == null))
                    throw new ContractException(m.Symbol, $"Required member '{m.Symbol}' must be readable from JSON.");
                if (!m.Ignored && (m.Writable || m.Parameter != null) && !keys.Add(m.Name))
                    throw new ContractException(m.Symbol, $"Duplicate JSON property name '{m.Name}' in '{type}'.");
            }
            if (keys.Count == 0 && members.FirstOrDefault(m => !m.Ignored) is { } unbound)
                throw new ContractException(unbound.Symbol, $"'{type}' has no bindable JSON members. " +
                    "Use a writable member or a matching constructor parameter, or mark intentionally omitted members with [JsonIgnore].");
            return members.Where(m => !m.Ignored && (m.Writable || m.Parameter != null)).ToList();
        }

        private static ISymbol OriginalProperty(ISymbol symbol)
        {
            while (symbol is IPropertySymbol { OverriddenProperty: { } parent }) symbol = parent;
            return symbol;
        }
    }
}
