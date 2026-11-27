using Microsoft.CodeAnalysis;

namespace JsonSkim.Generator;

public sealed partial class ProjectionGenerator
{
    private sealed partial class Binder
    {
        private sealed class Member(ISymbol symbol, ITypeSymbol type, string jsonName, bool writable, bool required, bool ignored)
        {
            public ISymbol Symbol { get; } = symbol;
            public ITypeSymbol Type { get; } = type;
            public string Name { get; } = jsonName;
            public bool Writable { get; } = writable;
            public bool Required { get; } = required;
            public bool Ignored { get; } = ignored;
            public IParameterSymbol? Parameter { get; set; }
        }

        private bool SetsRequiredMembers(IMethodSymbol ctor) => ctor.GetAttributes().Any(a =>
            framework.Matches(a.AttributeClass, "SetsRequiredMembersAttribute"));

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
                throw new ContractException(type, Rules.InvalidModel, type);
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
                throw new ContractException(type, Rules.AmbiguousConstructor, type);
            return ctor;
        }

        private List<Member> BindMembers(INamedTypeSymbol type, IMethodSymbol ctor)
        {
            var members = new List<Member>();
            var ignoredOverrides = new HashSet<IPropertySymbol>(SymbolEqualityComparer.Default);
            for (var t = type;
                t != null && t.SpecialType is not (SpecialType.System_Object or SpecialType.System_ValueType); t = t.BaseType)
            {
                RejectContractAttributes(t);
                foreach (var symbol in t.GetMembers())
                {
                    if (symbol.IsStatic) continue;
                    bool include = HasJsonAttribute(symbol, "JsonIncludeAttribute");
                    if (!include &&
                        (symbol is IFieldSymbol || symbol is IPropertySymbol { DeclaredAccessibility: not Accessibility.Public }))
                    {
                        if (symbol is (IFieldSymbol { IsRequired: true } or IPropertySymbol { IsRequired: true })
                            && !SetsRequiredMembers(ctor))
                            throw new ContractException(symbol, Rules.ExcludedRequiredMember, symbol);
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
                            throw new ContractException(p, Rules.InaccessibleMember, "Setter", p);
                        keywordRequired = p.IsRequired;
                    }
                    else if (symbol is IFieldSymbol field)
                    {
                        if (!compilation.IsSymbolAccessibleWithin(field, context))
                            throw new ContractException(field, Rules.InaccessibleMember, "Field", field);
                        memberType = field.Type;
                        writable = !field.IsReadOnly;
                        keywordRequired = field.IsRequired;
                    }
                    else continue;

                    var name = symbol.GetAttributes().FirstOrDefault(a =>
                        framework.Matches(a.AttributeClass, "JsonPropertyNameAttribute"));
                    string key = name == null ? symbol.Name : name.ConstructorArguments[0].Value as string ??
                        throw new ContractException(symbol, Rules.NullPropertyName, symbol);
                    if (members.Any(m => !m.Ignored && m.Symbol.Name == symbol.Name && m.Name == key)) continue; // Hidden base member.
                    var member = new Member(symbol, memberType, key, writable,
                        HasJsonAttribute(symbol, "JsonRequiredAttribute") || keywordRequired && !SetsRequiredMembers(ctor),
                        IgnoredOnRead(symbol));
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
                    throw new ContractException(parameter, Rules.UnboundParameter, parameter.Name);
                foreach (var match in matches) match.Parameter = parameter;
            }

            var keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var m in members)
            {
                if (m.Required && (m.Ignored || !m.Writable && m.Parameter == null))
                    throw new ContractException(m.Symbol, Rules.UnreadableRequiredMember, m.Symbol);
                if (m.Ignored || (!m.Writable && m.Parameter == null)) continue;
                bool unique = keys.Add(m.Name);
                if (HasUnpairedSurrogate(m.Name))
                {
                    invalidNameCount++;
                    reportInvalidName(m.Symbol.OriginalDefinition);
                }
                else if (!unique)
                    throw new ContractException(m.Symbol, Rules.DuplicateName, m.Name, type);
            }
            if (keys.Count == 0 && members.FirstOrDefault(m => !m.Ignored) is { } unbound)
                throw new ContractException(unbound.Symbol, Rules.NoBindableMembers, type);
            return members.Where(m => !m.Ignored && (m.Writable || m.Parameter != null)).ToList();
        }

        private static bool HasUnpairedSurrogate(string name)
        {
            for (int i = 0; i < name.Length; i++)
            {
                if (!char.IsSurrogate(name[i])) continue;
                if (!char.IsSurrogatePair(name, i)) return true;
                i++;
            }
            return false;
        }

        private static ISymbol OriginalProperty(ISymbol symbol)
        {
            while (symbol is IPropertySymbol { OverriddenProperty: { } parent }) symbol = parent;
            return symbol;
        }
    }
}
