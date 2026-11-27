using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace JsonSkim.Generator;

[Generator(LanguageNames.CSharp)]
public sealed partial class ProjectionGenerator : IIncrementalGenerator
{
    private const string Marker = "JsonSkim.JsonSkimSerializableAttribute";
    private const string JsonNamespace = "System.Text.Json.Serialization.";
    private const int IndexedDispatchThreshold = 32;
    private static readonly DiagnosticDescriptor InvalidContract = new(
        "JSONSKIM001", "Unsupported JSON projection", "{0}", "JsonSkim", DiagnosticSeverity.Error, true);

    private sealed class ContractException(ISymbol symbol, string message) : Exception(message)
    {
        public Location? Location { get; } = symbol.Locations.FirstOrDefault(l => l.IsInSource);
    }

    private sealed partial class Emitter(INamedTypeSymbol context, Compilation compilation, CancellationToken cancellationToken)
    {
        private readonly StringBuilder code = new();
        private readonly List<ITypeSymbol> readers = new();
        private readonly Dictionary<ITypeSymbol, int> readerIds = new(SymbolEqualityComparer.Default);
        private readonly List<int> parents = new();
        private int emittingReader = -1;
        private int indent;
        private bool streaming;
        private const string SpanReaderType = "global::JsonSkim.ProjectionReader";
        private string ReaderType => streaming ? "global::JsonSkim.StreamProjectionReader" : SpanReaderType;

        // A generated member cannot have the same identifier as its enclosing parser.
        private string PrivateName(string name) => name == context.Name ? "_" + name : name;
        private string PrivateName(string prefix, int index) => PrivateName(prefix + index);

        private void EmitReaders()
        {
            // Readers discovered while emitting one model are emitted later. A recursive model
            // resolves to its already-registered method and uses the runtime's input depth limit.
            for (int i = 0; i < readers.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                emittingReader = i;
                EmitReader(readers[i], i);
            }
        }

        private void EmitReader(ITypeSymbol type, int id)
        {
            Open($"private static {TypeName(type)} {PrivateName("Read", id)}(ref {ReaderType} reader)");
            if (type.IsReferenceType) Line("if (reader.TryReadNull()) return null;");
            if (type is IArrayTypeSymbol array) EmitCollection(array.ElementType, null);
            else if (CollectionBase(type) is { } collection)
            {
                var target = (INamedTypeSymbol)type;
                var ctor = target.InstanceConstructors.FirstOrDefault(c => c.Parameters.Length == 0 && compilation.IsSymbolAccessibleWithin(c, context));
                if (target.IsAbstract || ctor == null)
                    throw new ContractException(target, $"Collection '{type}' needs an accessible parameterless constructor.");
                if (HasRequiredMembers(target) && !SetsRequiredMembers(ctor))
                    throw new ContractException(target, $"Collection '{target}' needs a constructor marked [SetsRequiredMembers] because only its entries are read from JSON.");
                string create = $"new {TypeName(target)}()";
                if (collection.Arity == 1) EmitCollection(collection.TypeArguments[0], create);
                else EmitDictionary(collection, create);
            }
            else EmitObject((INamedTypeSymbol)type);
            Close();
        }

        private void EmitCollection(ITypeSymbol element, string? create)
        {
            Line("reader.BeginArray();");
            string list = $"global::System.Collections.Generic.List<{TypeName(element)}>";
            Line($"var result = {create ?? $"new {list}()"};");
            Open("if (reader.HasMembers((byte)']'))");
            Open("do");
            Line($"(({list})result).Add({ReadExpression(element, element)});");
            Close();
            Line("while (reader.MoreMembers((byte)']'));");
            Close();
            Line(create == null ? "return result.ToArray();" : "return result;");
        }

        private void EmitDictionary(INamedTypeSymbol collection, string create)
        {
            var valueType = collection.TypeArguments[1];
            Line("reader.BeginObject();");
            Line($"var result = {create};");
            Open("if (reader.HasMembers((byte)'}'))");
            Open("do");
            Line("string key = reader.ReadDictionaryKey();");
            Line($"(({TypeName(collection)})result)[key] = {ReadExpression(valueType, collection)};");
            Close();
            Line("while (reader.MoreMembers((byte)'}'));");
            Close();
            Line("return result;");
        }

        private void EmitMatcher(IEnumerable<string> names)
        {
            var keys = names.Select((name, id) => (Id: id, Literal: SymbolDisplay.FormatLiteral(name, true) + "u8", Bytes: Encoding.UTF8.GetBytes(name))).ToArray();
            Open("static int MatchName(global::System.ReadOnlySpan<byte> name, bool escaped)");
            Open("if (escaped)");
            foreach (var key in keys)
                Line($"if ({SpanReaderType}.NameEquals(name, {key.Literal})) return {key.Id};");
            Line("return -1;");
            Close();
            Open("switch (name.Length)");
            foreach (var group in keys.GroupBy(k => k.Bytes.Length).OrderBy(g => g.Key))
            {
                Line($"case {group.Key}:");
                indent++;
                EmitBucket(group.ToArray(), 0);
                indent--;
            }
            Line("default: return -1;");
            Close();
            Close();
        }

        private void EmitBucket((int Id, string Literal, byte[] Bytes)[] keys, int depth)
        {
            // Prefer a byte that splits even names with a long common prefix. Bound
            // both the emitted decision depth and generation work on unusual schemas.
            int best = -1;
            if (keys.Length >= 3 && depth < 4)
            {
                long cost = (long)keys.Length * keys.Length;
                for (int i = 0; i < keys[0].Bytes.Length; i++)
                {
                    long collisions = keys.GroupBy(k => k.Bytes[i]).Sum(g => (long)g.Count() * g.Count());
                    if (collisions < cost) { cost = collisions; best = i; }
                    if (cost == keys.Length) break;
                }
            }
            if (best >= 0)
            {
                Open($"switch (name[{best}])");
                foreach (var group in keys.GroupBy(k => k.Bytes[best]).OrderBy(g => g.Key))
                {
                    Line($"case {group.Key}:");
                    indent++;
                    EmitBucket(group.ToArray(), depth + 1);
                    indent--;
                }
                Line("default: return -1;");
                Close();
            }
            else
            {
                foreach (var key in keys)
                    Line($"if (global::System.MemoryExtensions.SequenceEqual<byte>(name, {key.Literal})) return {key.Id};");
                Line("return -1;");
            }
        }

        private string ReadExpression(ITypeSymbol type, ISymbol owner)
        {
            if (type is INamedTypeSymbol { IsUnboundGenericType: true } or INamedTypeSymbol { IsFileLocal: true } ||
                !compilation.IsSymbolAccessibleWithin(type, context))
                throw new ContractException(owner, $"Projection type '{type}' must be closed and accessible to the context.");
            RejectContractAttributes(type);
            string scalar = streaming ? "reader.ReadScalar()." : "reader.";
            if (type is INamedTypeSymbol { EnumUnderlyingType: { } underlying })
                return $"({TypeName(type)}){scalar}ReadEnumNumber<{TypeName(type)}, {TypeName(underlying)}>()";
            if (type is INamedTypeSymbol nullable && nullable.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T)
                return $"(reader.TryReadNull() ? ({TypeName(type)})null : {ReadExpression(nullable.TypeArguments[0], owner)})";
            string? method = type.SpecialType switch
            {
                SpecialType.System_Boolean => "ReadBoolean",
                SpecialType.System_Char => "ReadChar",
                SpecialType.System_Byte => "ReadByte",
                SpecialType.System_SByte => "ReadSByte",
                SpecialType.System_Int16 => "ReadInt16",
                SpecialType.System_UInt16 => "ReadUInt16",
                SpecialType.System_Int32 => "ReadInt32",
                SpecialType.System_Int64 => "ReadInt64",
                SpecialType.System_UInt32 => "ReadUInt32",
                SpecialType.System_UInt64 => "ReadUInt64",
                SpecialType.System_Single => "ReadSingle",
                SpecialType.System_Double => "ReadDouble",
                SpecialType.System_Decimal => "ReadDecimal",
                SpecialType.System_DateTime => "ReadDateTime",
                SpecialType.None when type.ToDisplayString() == "System.DateTimeOffset" => "ReadDateTimeOffset",
                SpecialType.None when type.ToDisplayString() == "System.Guid" => "ReadGuid",
                SpecialType.None when type.ToDisplayString() == "System.DateOnly" => "ReadDateOnly",
                SpecialType.None when type.ToDisplayString() == "System.TimeOnly" => "ReadTimeOnly",
                SpecialType.None when type.ToDisplayString() == "System.TimeSpan" => "ReadTimeSpan",
                SpecialType.None when type.ToDisplayString() == "System.Half" => "ReadHalf",
                SpecialType.None when type.ToDisplayString() == "System.Int128" => "ReadInt128",
                SpecialType.None when type.ToDisplayString() == "System.UInt128" => "ReadUInt128",
                _ => null
            };
            if (method != null) return scalar + method + "()";
            if (type.SpecialType == SpecialType.System_String)
                return $"(reader.TryReadNull() ? null : {scalar}ReadString())";
            if (type is IArrayTypeSymbol { Rank: 1, ElementType.SpecialType: SpecialType.System_Byte })
                return $"(reader.TryReadNull() ? null : {scalar}ReadByteArray())";
            bool supportedCollection = CollectionBase(type) != null;
            if (type is not IArrayTypeSymbol { Rank: 1 } && !supportedCollection &&
                (type is not INamedTypeSymbol poco || !IsObjectModel(poco) ||
                 poco.AllInterfaces.Any(i => i.SpecialType == SpecialType.System_Collections_IEnumerable) ||
                 poco.ToDisplayString() is "System.Uri" or "System.Version" or "System.Text.Json.JsonDocument" or "System.Text.Json.JsonElement"))
                throw new ContractException(owner, $"Type '{type}' on '{owner}' is unsupported for direct projection.");
            if (!readerIds.TryGetValue(type, out int id))
            {
                if (type is INamedTypeSymbol { IsGenericType: true } && !IsList(type) && !IsStringDictionary(type))
                {
                    // Node<T>.Child of type Node<List<T>> would produce infinitely many
                    // closed readers. A same-type back edge already has a registered ID.
                    for (int ancestor = emittingReader; ancestor >= 0; ancestor = parents[ancestor])
                        if (SymbolEqualityComparer.Default.Equals(type.OriginalDefinition, readers[ancestor].OriginalDefinition) &&
                            !ContainsTypeArgument(readers[ancestor], type))
                            throw new ContractException(owner, $"Recursive generic model '{type}' changes the type arguments of '{readers[ancestor]}'.");
                }
                id = readers.Count;
                readerIds.Add(type, id);
                readers.Add(type);
                parents.Add(emittingReader);
            }
            return $"{PrivateName("Read", id)}(ref reader)";
        }

        private static bool IgnoredOnRead(ISymbol property)
        {
            var attr = property.GetAttributes().FirstOrDefault(a => a.AttributeClass?.ToDisplayString() == JsonNamespace + "JsonIgnoreAttribute");
            if (attr == null) return false;
            foreach (var argument in attr.NamedArguments)
                if (argument.Key == "Condition")
                    return argument.Value.Value is 1 or 5; // Always, WhenReading
            return true; // JsonIgnore's own default is Always.
        }

        private static void RejectContractAttributes(ISymbol symbol)
        {
            foreach (var attr in symbol.GetAttributes())
            {
                for (var parent = attr.AttributeClass?.BaseType; parent != null; parent = parent.BaseType)
                    if (parent.ToDisplayString() == JsonNamespace + "JsonConverterAttribute")
                        throw new ContractException(symbol, $"'{symbol}' uses unsupported custom JSON conversion.");
                if (attr.AttributeClass?.ContainingNamespace.ToDisplayString() != "System.Text.Json.Serialization") continue;
                if (attr.AttributeClass.Name is "JsonConverterAttribute" or "JsonNumberHandlingAttribute" or
                    "JsonExtensionDataAttribute" or "JsonPolymorphicAttribute" or
                    "JsonDerivedTypeAttribute" or "JsonObjectCreationHandlingAttribute" or "JsonUnmappedMemberHandlingAttribute")
                    throw new ContractException(symbol, $"'{symbol}' uses unsupported {attr.AttributeClass.Name}.");
            }
        }

        private static bool HasJsonAttribute(ISymbol symbol, string name) =>
            symbol.GetAttributes().Any(a => a.AttributeClass?.ToDisplayString() == JsonNamespace + name);

        private static bool IsList(ITypeSymbol type) => type is INamedTypeSymbol { Arity: 1 } named &&
            named.OriginalDefinition.ToDisplayString() == "System.Collections.Generic.List<T>";

        private static bool IsStringDictionary(ITypeSymbol type) => type is INamedTypeSymbol { Arity: 2 } named &&
            named.TypeArguments[0].SpecialType == SpecialType.System_String &&
            named.OriginalDefinition.ToDisplayString() == "System.Collections.Generic.Dictionary<TKey, TValue>";

        private static INamedTypeSymbol? CollectionBase(ITypeSymbol type)
        {
            for (var current = type as INamedTypeSymbol; current != null; current = current.BaseType)
                if (IsList(current) || IsStringDictionary(current)) return current;
            return null;
        }

        // Box<Box<int>> can terminate at its inner Box<int>. In contrast, recursively
        // constructing Node<List<T>> from Node<T> would keep creating new readers.
        private static bool ContainsTypeArgument(ITypeSymbol container, ITypeSymbol target) => container switch
        {
            IArrayTypeSymbol a => SymbolEqualityComparer.Default.Equals(a.ElementType, target) || ContainsTypeArgument(a.ElementType, target),
            INamedTypeSymbol n => n.TypeArguments.Any(t => SymbolEqualityComparer.Default.Equals(t, target) || ContainsTypeArgument(t, target)),
            _ => false
        };

        private static bool IsObjectModel(INamedTypeSymbol type) => type.SpecialType == SpecialType.None &&
            (type.TypeKind == TypeKind.Class || type.TypeKind == TypeKind.Struct &&
             !type.IsRefLikeType && !type.IsTupleType &&
             type.OriginalDefinition.SpecialType != SpecialType.System_Nullable_T);

        private static string TypeName(ITypeSymbol type) =>
            type.WithNullableAnnotation(NullableAnnotation.None).ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

        private void Line(string text) => code.Append(' ', 4 * indent).AppendLine(text);
        private void Open(string header) { Line(header); Line("{"); indent++; }
        private void Close(string suffix = "") { indent--; Line("}" + suffix); }
    }
}
