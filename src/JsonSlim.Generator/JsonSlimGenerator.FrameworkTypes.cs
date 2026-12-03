using Microsoft.CodeAnalysis;

namespace JsonSlim.Generator;

public sealed partial class JsonSlimGenerator
{
    private sealed class FrameworkTypes
    {
        private readonly Dictionary<ITypeSymbol, string> scalarReaders = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ITypeSymbol> unsupported = new(SymbolEqualityComparer.Default);
        private readonly Dictionary<string, INamedTypeSymbol> attributes = new(StringComparer.Ordinal);
        private readonly HashSet<object> ignoredConditions = new();
        private readonly INamedTypeSymbol? list;
        private readonly INamedTypeSymbol? dictionary;

        public FrameworkTypes(Compilation compilation)
        {
            foreach (var name in new[] { "DateTimeOffset", "Guid", "DateOnly", "TimeOnly", "TimeSpan", "Half", "Int128", "UInt128" })
                if (Resolve("System." + name) is { } type) scalarReaders.Add(type, "Read" + name);
            foreach (var name in new[] { "System.Uri", "System.Version", "System.Text.Json.JsonDocument", "System.Text.Json.JsonElement" })
                if (Resolve(name) is { } type) unsupported.Add(type);

            list = Resolve("System.Collections.Generic.List`1");
            dictionary = Resolve("System.Collections.Generic.Dictionary`2");
            var conditions = Resolve(JsonNamespace + "JsonIgnoreCondition");
            foreach (var name in new[] { "Always", "WhenReading" })
                if (conditions?.GetMembers(name).FirstOrDefault() is IFieldSymbol { ConstantValue: { } value })
                    ignoredConditions.Add(value);

            foreach (var name in new[] {
                "JsonIgnoreAttribute", "JsonIncludeAttribute", "JsonRequiredAttribute", "JsonConstructorAttribute",
                "JsonPropertyNameAttribute", "JsonConverterAttribute", "JsonNumberHandlingAttribute",
                "JsonExtensionDataAttribute", "JsonPolymorphicAttribute", "JsonDerivedTypeAttribute",
                "JsonObjectCreationHandlingAttribute", "JsonUnmappedMemberHandlingAttribute",
                "IJsonOnDeserializing", "IJsonOnDeserialized" })
                if (Resolve(JsonNamespace + name) is { } symbol) attributes.Add(name, symbol);
            if (Resolve("System.Diagnostics.CodeAnalysis.SetsRequiredMembersAttribute") is { } required)
                attributes.Add(required.Name, required);
            foreach (var name in new[] { "DataContractAttribute", "DataMemberAttribute", "IgnoreDataMemberAttribute",
                "KnownTypeAttribute", "CollectionDataContractAttribute", "OnDeserializingAttribute",
                "OnDeserializedAttribute", "IExtensibleDataObject" })
                if (Resolve("System.Runtime.Serialization." + name) is { } symbol) attributes.Add(name, symbol);

            // A consumer can declare a type with the same qualified name as a framework type.
            // Match only the symbol supplied by its references.
            INamedTypeSymbol? Resolve(string name)
            {
                var type = compilation.GetTypeByMetadataName(name);
                return SymbolEqualityComparer.Default.Equals(type?.ContainingAssembly, compilation.Assembly) ? null : type;
            }
        }

        public string? ScalarReader(ITypeSymbol type) => scalarReaders.TryGetValue(type, out var method) ? method : null;
        public bool IsUnsupported(ITypeSymbol type) => unsupported.Contains(type);
        public bool IsIgnoredCondition(object? value) => value != null && ignoredConditions.Contains(value);
        public bool Matches(INamedTypeSymbol? symbol, string name) =>
            attributes.TryGetValue(name, out var expected) && SymbolEqualityComparer.Default.Equals(expected, symbol);

        public bool IsList(ITypeSymbol type) => SymbolEqualityComparer.Default.Equals(list, type.OriginalDefinition);

        public bool IsStringDictionary(ITypeSymbol type) =>
            type is INamedTypeSymbol { Arity: 2 } named && named.TypeArguments[0].SpecialType == SpecialType.System_String &&
            SymbolEqualityComparer.Default.Equals(dictionary, named.OriginalDefinition);

        public INamedTypeSymbol? CollectionBase(ITypeSymbol type)
        {
            for (var current = type as INamedTypeSymbol; current != null; current = current.BaseType)
                if (IsList(current) || IsStringDictionary(current)) return current;
            return null;
        }
    }
}
