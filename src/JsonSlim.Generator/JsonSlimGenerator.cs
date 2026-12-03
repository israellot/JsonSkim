using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace JsonSlim.Generator;

/// <summary>Generates a typed JSON parser for the consuming assembly.</summary>
[Generator(LanguageNames.CSharp)]
public sealed partial class JsonSlimGenerator : IIncrementalGenerator
{
    private readonly Action<ITypeSymbol>? contractBound;
    /// <summary>Creates the JsonSlim source generator.</summary>
    public JsonSlimGenerator() { }

    // Tests and the edit benchmark use this to count the readers a run binds instead of reusing.
    internal JsonSlimGenerator(Action<ITypeSymbol> contractBound) => this.contractBound = contractBound;

    private const string Marker = "JsonSlim.JsonSlimSerializableAttribute";
    private const string JsonNamespace = "System.Text.Json.Serialization.";
    private const int IndexedDispatchThreshold = 32;

    private sealed partial class Binder(INamedTypeSymbol context, Compilation compilation, FrameworkTypes framework,
        BindingRun run, Action<ISymbol> reportInvalidName, CancellationToken cancellationToken)
    {
        private readonly List<ITypeSymbol> readers = new();
        private readonly Dictionary<ITypeSymbol, int> readerIds = new(SymbolEqualityComparer.Default);
        private readonly List<(int Parent, ISymbol Via)> origins = new();
        private int emittingReader = -1;

        private int invalidNameCount;

        public ParserPlan? Build(string header, ITypeSymbol[] types)
        {
            var roots = new PlanList<Root>(types.Select(type => new Root(TypeName(type), BindRead(type, type))));
            var contracts = new List<Reader>();
            // Binding a member can discover another reader. A back edge reuses its existing ID.
            for (int i = 0; i < readers.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                emittingReader = i;
                contracts.Add(GetReader(readers[i]));
            }
            return invalidNameCount == 0 ? new ParserPlan(context.Name, header, roots, new(contracts)) : null;
        }

        private Reader BindReader(ITypeSymbol type)
        {
            if (type is IArrayTypeSymbol array)
                return BindSequence(type, array.ElementType, isArray: true);
            var target = (INamedTypeSymbol)type;
            Reader reader = framework.CollectionBase(target) is { } collection
                ? BindCollection(target, collection) : BindObject(target);
            return reader with
            {
                HasOnDeserializing = target.AllInterfaces.Any(i => framework.Matches(i, "IJsonOnDeserializing")),
                HasOnDeserialized = target.AllInterfaces.Any(i => framework.Matches(i, "IJsonOnDeserialized"))
            };
        }

        private Reader BindCollection(INamedTypeSymbol target, INamedTypeSymbol collection)
        {
            // Collection readers consume entries only. An object contract or a data member
            // on a collection subclass would otherwise silently lose its state.
            for (var t = target; !SymbolEqualityComparer.Default.Equals(t, collection); t = t.BaseType!)
            {
                RejectContractAttributes(t);
                RejectDataContractCallbacks(t);
                if (HasAttribute(t, "DataContractAttribute"))
                    throw new ContractException(t, Rules.UnsupportedAttribute, t, "DataContract on a collection");
                foreach (var member in t.GetMembers())
                    if (HasAttribute(member, "DataMemberAttribute") && !IgnoredOnRead(member))
                        throw new ContractException(member, Rules.UnsupportedAttribute, member, "DataMember on a collection");
            }
            var ctor = target.InstanceConstructors.FirstOrDefault(c =>
                c.Parameters.Length == 0 && compilation.IsSymbolAccessibleWithin(c, context));
            if (target.IsAbstract || ctor == null)
                throw new ContractException(target, Rules.CollectionConstructor, target);
            if (HasRequiredMembers(target) && !SetsRequiredMembers(ctor))
                throw new ContractException(target, Rules.RequiredCollectionMember, target);
            return collection.Arity == 1
                ? BindSequence(target, collection.TypeArguments[0], isArray: false)
                : new MapReader(TypeName(target), TypeName(collection), BindRead(collection.TypeArguments[1], collection));
        }

        private SequenceReader BindSequence(ITypeSymbol type, ITypeSymbol element, bool isArray) =>
            new(TypeName(type), $"global::System.Collections.Generic.List<{TypeName(element)}>", isArray, BindRead(element, element));

        private ReadValue BindRead(ITypeSymbol type, ISymbol owner)
        {
            dependencies?.Observe(type, members: false, run.Surface);
            if (type is INamedTypeSymbol { IsUnboundGenericType: true } or INamedTypeSymbol { IsFileLocal: true } ||
                !compilation.IsSymbolAccessibleWithin(type, context))
                throw new ContractException(owner, Rules.InaccessibleType, type);
            RejectContractAttributes(type);
            if (type is INamedTypeSymbol { EnumUnderlyingType: { } underlying })
                return ReadValue.Scalar($"ReadEnumNumber<{TypeName(type)}, {TypeName(underlying)}>").Wrap($"({TypeName(type)})");
            if (type is INamedTypeSymbol nullable && nullable.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T)
                return BindRead(nullable.TypeArguments[0], owner).Wrap($"(reader.TryReadNull() ? ({TypeName(type)})null : ", ")");
            string? method = ScalarReader(type);
            if (method != null) return ReadValue.Scalar(method);
            if (type.SpecialType == SpecialType.System_String)
                return ReadValue.Scalar("ReadString").Wrap("(reader.TryReadNull() ? null : ", ")");
            if (type is IArrayTypeSymbol { Rank: 1, ElementType.SpecialType: SpecialType.System_Byte })
                return ReadValue.Scalar("ReadByteArray").Wrap("(reader.TryReadNull() ? null : ", ")");
            bool supportedCollection = framework.CollectionBase(type) != null;
            if (type is not IArrayTypeSymbol { Rank: 1 } && !supportedCollection &&
                (type is not INamedTypeSymbol poco || !IsObjectModel(poco) ||
                 poco.AllInterfaces.Any(i => i.SpecialType == SpecialType.System_Collections_IEnumerable) ||
                 framework.IsUnsupported(poco)))
                throw new ContractException(owner, Rules.UnsupportedType, type, owner);
            if (recording != null) recording.Add(ChildSlot.From(readers[emittingReader], owner));
            RegisterReader(type, owner);
            return new ReadValue("", "", TypeName(type));
        }

        private string? ScalarReader(ITypeSymbol type) => type.SpecialType switch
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
            _ => framework.ScalarReader(type)
        };

        private void RegisterReader(ITypeSymbol type, ISymbol owner)
        {
            if (!readerIds.ContainsKey(type))
            {
                // A member declared with a fixed, closed type starts an independent graph.
                // Node<T>.Child of type Node<int> converges regardless of the parent's T.
                var declaredMemberType = owner.OriginalDefinition switch
                {
                    IPropertySymbol property => property.Type,
                    IFieldSymbol field => field.Type,
                    _ => null
                };
                int parent = declaredMemberType != null && IsClosed(declaredMemberType) ? -1 : emittingReader;
                if (type is INamedTypeSymbol { IsGenericType: true } generic &&
                    !framework.IsList(type) && !framework.IsStringDictionary(type))
                {
                    // Node<T>.Child of type Node<List<T>> would produce infinitely many
                    // closed readers. A same-type back edge already has a registered ID.
                    for (int ancestor = parent; ancestor >= 0; ancestor = origins[ancestor].Parent)
                        if (SymbolEqualityComparer.Default.Equals(type.OriginalDefinition, readers[ancestor].OriginalDefinition) &&
                            !ReusesTypeArguments(readers[ancestor], generic) && ExpandsOnCycle(ancestor, parent, owner))
                            throw new ContractException(owner, Rules.ExpandingRecursion, type, readers[ancestor]);
                }
                int id = readers.Count;
                readerIds.Add(type, id);
                readers.Add(type);
                origins.Add((parent, owner));
            }
        }

        private bool IgnoredOnRead(ISymbol property)
        {
            if (HasAttribute(property, "IgnoreDataMemberAttribute")) return true;
            var attr = GetAttribute(property, "JsonIgnoreAttribute");
            if (attr == null) return false;
            foreach (var argument in attr.NamedArguments)
                if (argument.Key == "Condition")
                    return framework.IsIgnoredCondition(argument.Value.Value);
            return true; // JsonIgnore's own default is Always.
        }

        private void RejectContractAttributes(ISymbol symbol)
        {
            foreach (var attr in symbol.GetAttributes())
            {
                for (var parent = attr.AttributeClass?.BaseType; parent != null; parent = parent.BaseType)
                    if (framework.Matches(parent, "JsonConverterAttribute"))
                        throw new ContractException(symbol, Rules.UnsupportedAttribute, symbol, "custom JSON conversion");
                if (attr.AttributeClass is not { } attribute || !framework.Matches(attribute, attribute.Name)) continue;
                if (attribute.Name is "JsonConverterAttribute" or "JsonNumberHandlingAttribute" or
                    "JsonExtensionDataAttribute" or "JsonPolymorphicAttribute" or
                    "JsonDerivedTypeAttribute" or "JsonObjectCreationHandlingAttribute" or "JsonUnmappedMemberHandlingAttribute" or
                    "KnownTypeAttribute" or "CollectionDataContractAttribute")
                    throw new ContractException(symbol, Rules.UnsupportedAttribute, symbol, attribute.Name);
                if (attribute.Name == "DataContractAttribute" && attr.NamedArguments.Any(a => a.Key == "IsReference" && a.Value.Value is true))
                    throw new ContractException(symbol, Rules.UnsupportedAttribute, symbol, "DataContract(IsReference = true)");
            }
        }

        private AttributeData? GetAttribute(ISymbol symbol, string name) =>
            symbol.GetAttributes().FirstOrDefault(a => framework.Matches(a.AttributeClass, name));

        private bool HasAttribute(ISymbol symbol, string name) => GetAttribute(symbol, name) != null;

        private void RejectDataContractCallbacks(INamedTypeSymbol type)
        {
            if (type.AllInterfaces.Any(i => framework.Matches(i, "IExtensibleDataObject")))
                throw new ContractException(type, Rules.UnsupportedAttribute, type, "IExtensibleDataObject");
            foreach (var method in type.GetMembers().OfType<IMethodSymbol>())
                if (HasAttribute(method, "OnDeserializingAttribute") || HasAttribute(method, "OnDeserializedAttribute"))
                    throw new ContractException(method, Rules.UnsupportedCallback, method);
        }

        // Reordering arguments or selecting one of their subterms can only produce
        // finitely many specializations. Include enclosing types for nested models.
        private static bool ReusesTypeArguments(ITypeSymbol ancestor, INamedTypeSymbol next) =>
            DeclaringTypes(next).SelectMany(t => t.TypeArguments).All(t => ContainsTypeArgument(ancestor, t));

        private static bool ContainsTypeArgument(ITypeSymbol container, ITypeSymbol target) => container switch
        {
            IArrayTypeSymbol a => SymbolEqualityComparer.Default.Equals(a.ElementType, target) ||
                ContainsTypeArgument(a.ElementType, target),
            INamedTypeSymbol n => n.TypeArguments.Any(t => SymbolEqualityComparer.Default.Equals(t, target) ||
                ContainsTypeArgument(t, target))
                || n.ContainingType != null && ContainsTypeArgument(n.ContainingType, target),
            _ => false
        };

        private static bool IsObjectModel(INamedTypeSymbol type) => type.SpecialType == SpecialType.None &&
            (type.TypeKind == TypeKind.Class || type.TypeKind == TypeKind.Struct &&
             !type.IsRefLikeType && !type.IsTupleType &&
             type.OriginalDefinition.SpecialType != SpecialType.System_Nullable_T);

        private static string TypeName(ITypeSymbol type) =>
            type.WithNullableAnnotation(NullableAnnotation.None).ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

    }

    private static string HelperName(string parser, string name) => name == parser ? "_" + name : name;

    private sealed partial class Emitter(string parser, CancellationToken cancellationToken)
    {
        private readonly StringBuilder code = new();
        private readonly Dictionary<string, int> readerIds = new(StringComparer.Ordinal);
        private readonly Dictionary<AccessorDeclaration, int> accessorIds = new();
        private readonly List<AccessorDeclaration> accessors = new();

        private string Read(ReadValue value)
        {
            string call = value.ReaderType == null ? "" : $"{PrivateName("Read", readerIds[value.ReaderType])}(ref reader)";
            return (streaming ? value.Stream : value.Span) + call + value.Suffix;
        }

        private string Resolve(CodeReference reference)
        {
            if (reference.Accessor is not { } accessor) return reference.Text;
            if (!accessorIds.TryGetValue(accessor, out int id))
            {
                id = accessors.Count;
                accessorIds.Add(accessor, id);
                accessors.Add(accessor);
            }
            return PrivateName("__JsonSlimAccess", id) + reference.Text;
        }

        private string Write(Assignment assignment, string value) => assignment.Receiver == null
            ? $"{Resolve(assignment.Target)} = {value};" : $"{Resolve(assignment.Target)}({assignment.Receiver}, {value});";

        private int indent;
        private bool streaming;
        private const string SpanReaderType = "global::JsonSlim.JsonSlimReader";
        private string ReaderType => streaming ? "global::JsonSlim.JsonSlimStreamReader" : SpanReaderType;
        private string PrivateName(string name) => HelperName(parser, name);
        private string PrivateName(string prefix, int index) => PrivateName(prefix + index);

        private void EmitReaders(PlanList<Reader> readers)
        {
            for (int i = 0; i < readers.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var reader = readers[i];
                Open($"private static {reader.Type} {PrivateName("Read", i)}(ref {ReaderType} reader)");
                if (reader.IsReferenceType) Line("if (reader.TryReadNull()) return null;");
                switch (reader)
                {
                    case SequenceReader sequence: EmitCollection(sequence); break;
                    case MapReader map: EmitDictionary(map); break;
                    case ObjectReader model: EmitObject(model); break;
                }
                Close();
            }
        }

        private void EmitOnDeserializing(Reader reader)
        {
            if (reader.HasOnDeserializing) Line($"{PrivateName("InvokeOnDeserializing")}(ref result);");
        }

        private void EmitOnDeserialized(Reader reader)
        {
            if (reader.HasOnDeserialized) Line($"{PrivateName("InvokeOnDeserialized")}(ref result);");
        }

        private void EmitCollection(SequenceReader sequence)
        {
            Line("reader.BeginArray();");
            Line($"var result = new {(sequence.IsArray ? sequence.ListType : sequence.Type)}();");
            EmitOnDeserializing(sequence);
            Open("if (reader.HasMembers((byte)']'))");
            Open("do");
            Line($"(({sequence.ListType})result).Add({Read(sequence.Element)});");
            Close();
            Line("while (reader.MoreMembers((byte)']'));");
            Close();
            EmitOnDeserialized(sequence);
            Line(sequence.IsArray ? "return result.ToArray();" : "return result;");
        }

        private void EmitDictionary(MapReader map)
        {
            Line("reader.BeginObject();");
            Line($"var result = new {map.Type}();");
            EmitOnDeserializing(map);
            Open("if (reader.HasMembers((byte)'}'))");
            Open("do");
            Line("string key = reader.ReadDictionaryKey();");
            Line($"(({map.DictionaryType})result)[key] = {Read(map.Value)};");
            Close();
            Line("while (reader.MoreMembers((byte)'}'));");
            Close();
            EmitOnDeserialized(map);
            Line("return result;");
        }

        private void EmitMatcher(IEnumerable<string> names)
        {
            var keys = names.Select((name, id) => (Id: id,
                Literal: SymbolDisplay.FormatLiteral(name, true) + "u8", Bytes: Encoding.UTF8.GetBytes(name))).ToArray();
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

        private void Line(string text) => code.Append(' ', 4 * indent).AppendLine(text);
        private void Open(string header) { Line(header); Line("{"); indent++; }
        private void Close(string suffix = "") { indent--; Line("}" + suffix); }
    }
}
