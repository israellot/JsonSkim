using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace JsonSlim.Generator;

public sealed partial class JsonSlimGenerator
{
    private const string NamingAttribute = "JsonSlim.JsonSlimParserNameAttribute";
    private const string Bytes = "global::System.ReadOnlySpan<byte>";
    private const string Chars = "global::System.ReadOnlySpan<char>";
    private const string Stream = "global::System.IO.Stream";
    private const string Items = "global::System.Collections.Generic.IEnumerable<T?>";
    private const string Inline = "[global::System.Runtime.CompilerServices.MethodImpl(" +
        "global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]";

    /// <inheritdoc/>
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var cache = new BindingCache(contractBound);
        var rootNamespace = context.AnalyzerConfigOptionsProvider.Select(static (options, _) =>
            options.GlobalOptions.TryGetValue("build_property.RootNamespace", out var ns) ? ns : "");
        var project = context.CompilationProvider.Combine(rootNamespace)
            .Select((input, token) => new ParserProject(input.Left, input.Right, cache.Inspect(input.Left, input.Right, token)));
        var models = context.SyntaxProvider.ForAttributeWithMetadataName(Marker,
            static (node, _) => node is BaseTypeDeclarationSyntax,
            static (ctx, _) => MetadataName((INamedTypeSymbol)ctx.TargetSymbol))
            .WithTrackingName("RegisteredModel");
        var calls = context.SyntaxProvider.CreateSyntaxProvider(
            static (node, _) => node is GenericNameSyntax { Identifier.ValueText: "Deserialize" or "EnumerateArray", Arity: 1 },
            static (ctx, _) => (GenericNameSyntax)ctx.Node)
            .Combine(project)
            .Select(static (input, token) => input.Right.Inputs.Calls.Discover(input.Left, input.Right, token))
            .Where(static site => site != null)
            .Select(static (site, _) => site!);
        var callTypes = calls.Select(static (site, _) => site.Type).WithTrackingName("ConcreteCallType")
            .Collect().Select(static (types, _) => new PlanList<string>(types.Distinct().OrderBy(t => t, StringComparer.Ordinal)));
        var discoveries = models.Collect().Combine(calls.Collect()).Combine(callTypes);
        var generation = project.Combine(discoveries).Select((input, token) =>
        {
            var (project, ((models, calls), types)) = input;
            var diagnostics = ImmutableArray.CreateBuilder<Diagnostic>();
            var run = new BindingRun(project.Inputs);
            var plan = run.ReusePlan(types);
            if (plan == null && project.Facade is { } facade)
            {
                if (facade.Error is { } error) diagnostics.Add(error);
                else plan = BindParser(facade, calls, models, diagnostics, run, token);
            }
            cache.Complete(run, diagnostics.Count == 0 ? plan : null, types, token);
            return (Plan: plan, Diagnostics: diagnostics.ToImmutable());
        });

        var plans = generation.Select(static (result, _) => result.Plan).WithTrackingName("ParserContract");
        var files = plans.Select(static (plan, cancellationToken) => plan == null ? null :
            new GeneratedFile(plan.Name + ".g.cs", new Emitter(plan.Name, cancellationToken).GenerateParser(plan)))
            .WithTrackingName("EmitParser");
        context.RegisterSourceOutput(files, static (output, file) =>
        {
            if (file is { } source) output.AddSource(source.Hint, SourceText.From(source.Source, Encoding.UTF8));
        });
        context.RegisterSourceOutput(generation.SelectMany(static (result, _) => result.Diagnostics),
            static (output, diagnostic) => output.ReportDiagnostic(diagnostic));
    }

    private sealed record GeneratedFile(string Hint, string Source);

    private sealed class ParserProject(Compilation compilation, string ns, BindingInputs inputs)
    {
        public BindingInputs Inputs { get; } = inputs;
        private readonly Lazy<ParserFacade?> facade = new(() => CreateFacade(compilation, ns));
        public ParserFacade? Facade => facade.Value;
    }

    private sealed record ParserFacade(Compilation Compilation, INamedTypeSymbol? Parser, string Header, Diagnostic? Error = null)
    {
        private readonly System.Collections.Concurrent.ConcurrentDictionary<SyntaxTree, SemanticModel> semantics = new();
        public SemanticModel Model(SyntaxTree tree) => semantics.GetOrAdd(tree, t => Compilation.GetSemanticModel(t));
    }

    private sealed record CallSite(string Type, Location Location);

    private static CallSite? DiscoverCall(GenericNameSyntax call, ParserFacade? facade, CancellationToken token)
    {
        if (facade?.Parser == null) return null;
        var semantics = facade.Model(call.SyntaxTree);
        var binding = semantics.GetSymbolInfo(call, token);
        if (!IsParser(binding.Symbol) && !binding.CandidateSymbols.Any(IsParser)) return null;
        var argument = call.TypeArgumentList.Arguments[0];
        var type = semantics.GetTypeInfo(argument, token).Type;
        return type != null && IsClosed(type)
            ? new CallSite(type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat), argument.GetLocation()) : null;

        bool IsParser(ISymbol? symbol) => symbol is IMethodSymbol method &&
            SymbolEqualityComparer.Default.Equals(method.ContainingType, facade.Parser);
    }

    private static string MetadataName(INamedTypeSymbol type)
    {
        if (type.ContainingType is { } parent) return MetadataName(parent) + "+" + type.MetadataName;
        return type.ContainingNamespace.IsGlobalNamespace ? type.MetadataName :
            type.ContainingNamespace.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat
                .WithMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.None)) + "." + type.MetadataName;
    }

    private static ParserFacade? CreateFacade(Compilation compilation, string ns)
    {
        var marker = compilation.GetTypeByMetadataName(Marker);
        if (marker == null || SymbolEqualityComparer.Default.Equals(marker.ContainingAssembly, compilation.Assembly)) return null;
        try { return DeclareFacade(compilation, ns); }
        catch (ContractException error) { return new ParserFacade(compilation, null, "", error.At(error.Location)); }
    }

    private static string NamespaceIdentifier(string segment)
    {
        // ValueText is the name Roslyn uses for an identifier in metadata. It
        // removes a verbatim prefix, decodes Unicode escapes and omits formatting characters.
        var token = SyntaxFactory.ParseToken(segment);
        if (token.IsKind(SyntaxKind.IdentifierToken) && !token.ContainsDiagnostics && token.Text == segment)
            return token.ValueText;

        // MSBuild can also supply a project name that is not a C# token.
        var name = new StringBuilder(segment.Length);
        for (int i = segment.StartsWith("@", StringComparison.Ordinal) ? 1 : 0; i < segment.Length; i++)
        {
            char c = segment[i];
            var category = CharUnicodeInfo.GetUnicodeCategory(segment, i);
            if (char.IsSurrogatePair(segment, i)) i++;
            if (category == UnicodeCategory.Format) continue;

            char part = SyntaxFacts.IsIdentifierPartCharacter(c) ? c : '_';
            if (name.Length == 0 && !SyntaxFacts.IsIdentifierStartCharacter(part)) name.Append('_');
            name.Append(part);
        }
        return name.ToString();
    }

    private static ParserFacade DeclareFacade(Compilation compilation, string ns)
    {
        string name = "JsonSlimParser";
        var naming = compilation.GetTypeByMetadataName(NamingAttribute);
        var rename = compilation.Assembly.GetAttributes().FirstOrDefault(a =>
            naming != null && SymbolEqualityComparer.Default.Equals(a.AttributeClass, naming));
        if (rename != null)
        {
            name = rename.ConstructorArguments.FirstOrDefault().Value as string ?? "";
            if (!SyntaxFacts.IsValidIdentifier(name) || SyntaxFacts.GetKeywordKind(name) != SyntaxKind.None ||
                name is "Deserialize" or "EnumerateArray" || name.StartsWith("@", StringComparison.Ordinal))
                throw new ContractException(compilation.Assembly, Rules.InvalidParserName, name);
        }
        // MSBuild supplies a metadata namespace. C# needs escaped keyword segments
        // in the declaration, while Roslyn's metadata lookup uses their plain names.
        string namespaceDeclaration = "";
        if (ns.Length != 0)
        {
            var segments = ns.Split('.');
            for (int i = 0; i < segments.Length; i++)
            {
                segments[i] = NamespaceIdentifier(segments[i]);
                if (segments[i].Length == 0)
                    throw new ContractException(compilation.Assembly, Rules.InvalidNamespace, ns);
            }
            ns = string.Join(".", segments);
            namespaceDeclaration = "namespace @" + string.Join(".@", segments) + ";\n";
        }
        string fullName = ns.Length == 0 ? name : ns + "." + name;
        if (compilation.Assembly.GetTypeByMetadataName(fullName) != null)
            throw new ContractException(compilation.Assembly, Rules.ParserConflict, fullName);

        // Bind against the proposed facade. This also resolves aliases and using-static imports
        // and keeps unrelated methods named Deserialize<T> out of the generated contract.
        string header = namespaceDeclaration +
            $"/// <summary>Reads JSON into the types registered in this assembly.</summary>\ninternal static class {name}";
        string stub = header + " { " + string.Join(" ", EntryPoints.Select(entry => entry.Signature + " => throw null!;")) + " }";
        var options = compilation.SyntaxTrees.FirstOrDefault()?.Options as CSharpParseOptions;
        // Contract members and deserialization callbacks can be private in a referenced assembly.
        compilation = compilation.WithOptions(compilation.Options.WithMetadataImportOptions(MetadataImportOptions.All));
        compilation = compilation.AddSyntaxTrees(CSharpSyntaxTree.ParseText(stub, options));
        var parser = compilation.Assembly.GetTypeByMetadataName(fullName) ??
            throw new ContractException(compilation.Assembly, Rules.FacadeDeclaration, fullName);
        return new ParserFacade(compilation, parser, header);
    }

    private static ParserPlan BindParser(ParserFacade facade, ImmutableArray<CallSite> calls, ImmutableArray<string> models,
        ImmutableArray<Diagnostic>.Builder diagnostics, BindingRun run, CancellationToken cancellationToken)
    {
        var compilation = facade.Compilation;
        var framework = new FrameworkTypes(compilation);
        var marker = compilation.GetTypeByMetadataName(Marker)!;
        var roots = new Dictionary<ITypeSymbol, List<Location>>(SymbolEqualityComparer.Default);
        foreach (var attr in compilation.Assembly.GetAttributes().Where(a =>
            SymbolEqualityComparer.Default.Equals(a.AttributeClass, marker)))
        {
            var location = attr.ApplicationSyntaxReference!.GetSyntax(cancellationToken).GetLocation();
            if (attr.ConstructorArguments.FirstOrDefault().Value is ITypeSymbol root)
                AddRoot(root, location);
            else
                diagnostics.Add(Diagnostic.Create(Rules.MissingRoot, location));
        }
        foreach (string model in models.Distinct())
        {
            var symbol = compilation.Assembly.GetTypeByMetadataName(model)!;
            foreach (var attr in symbol.GetAttributes().Where(a => SymbolEqualityComparer.Default.Equals(a.AttributeClass, marker)))
            {
                var location = attr.ApplicationSyntaxReference!.GetSyntax(cancellationToken).GetLocation();
                if (attr.ConstructorArguments.Length == 0) AddRoot(symbol, location);
                else diagnostics.Add(Diagnostic.Create(Rules.MisplacedRoot, location));
            }
        }

        // Resolve each distinct call type once in this compilation. Keep all its discovery
        // sites so a bad root can still report related calls and its declaration.
        foreach (var group in calls.GroupBy(call => call.Type))
        {
            var location = group.First().Location;
            var semantics = facade.Model(location.SourceTree!);
            var argument = location.SourceTree!.GetRoot(cancellationToken).FindNode(location.SourceSpan, getInnermostNodeForTie: true);
            var type = semantics.GetTypeInfo(argument, cancellationToken).Type!;
            foreach (var site in group) AddRoot(type, site.Location);
        }

        var ordered = roots.Keys.OrderBy(
            t => t.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat), StringComparer.Ordinal).ToArray();
        HashSet<ISymbol>? reportedNames = null;
        try
        {
            if (Bind(ordered) is { } complete) return complete;
        }
        catch (ContractException)
        {
            // Retry individual roots below to locate contract errors at discovery sites.
        }

        // Keep decoders for independent valid roots. Multiple roots (or closed generic
        // instantiations) can reach the same member declaration.
        var valid = new List<ITypeSymbol>();
        foreach (var root in ordered)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                if (Bind([root]) != null) valid.Add(root);
            }
            catch (ContractException error)
            {
                var sites = roots[root];
                var related = sites.Skip(1);
                if (error.Location is { } declaration && IsLocal(declaration)) related = related.Append(declaration);
                diagnostics.Add(error.At(sites[0], related.Distinct()));
            }
        }
        return Bind(valid.ToArray())!;

        ParserPlan? Bind(ITypeSymbol[] types)
        {
            return new Binder(facade.Parser!, compilation, framework, run, ReportName, cancellationToken).Build(facade.Header, types);

            void ReportName(ISymbol member)
            {
                // A compilation reference can expose a source tree belonging to another project.
                var location = member.Locations.FirstOrDefault(IsLocal);
                if (location == null)
                {
                    if (types.Length != 1) return;
                    location = roots[types[0]][0];
                }
                if ((reportedNames ??= new(SymbolEqualityComparer.Default)).Add(member))
                    diagnostics.Add(Diagnostic.Create(Rules.InvalidPropertyName, location, member));
            }
        }

        bool IsLocal(Location location) => location.SourceTree is { } tree && compilation.ContainsSyntaxTree(tree);

        void AddRoot(ITypeSymbol root, Location location)
        {
            if (!IsClosed(root))
            {
                diagnostics.Add(Diagnostic.Create(Rules.OpenRoot, location, root));
                return;
            }
            if (!roots.TryGetValue(root, out var sites)) roots.Add(root, sites = new List<Location>());
            sites.Add(location);
        }
    }

    private static bool IsClosed(ITypeSymbol type) => type switch
    {
        IArrayTypeSymbol array => IsClosed(array.ElementType),
        INamedTypeSymbol named => !named.IsUnboundGenericType && named.TypeKind != TypeKind.Error &&
            named.TypeArguments.All(IsClosed) && (named.ContainingType == null || IsClosed(named.ContainingType)),
        _ => false
    };

    private sealed class EntryPoint(string method, string inputType, string parameter, string operation, string summary)
    {
        public string Parameters => $"{inputType} {parameter}, int maxDepth";
        public string Arguments => $"{parameter}, maxDepth";
        public string Result => method == "EnumerateArray" ? Items : "T?";
        public string Cast => method == "EnumerateArray" ? Items : "T";
        public string Signature => $"public static {Result} {method}<T>({Parameters} = global::JsonSlim.JsonSlimReader.DefaultMaxDepth)";
        public string Operation { get; } = operation;
        public string Summary { get; } = summary;
        public bool UsesStream => inputType == Stream;
    }

    private static readonly EntryPoint[] EntryPoints =
    [
        new("Deserialize", Bytes, "utf8", "Decode", "Decodes one complete BOM-free UTF-8 JSON value."),
        new("Deserialize", Chars, "json", "DecodeText", "Decodes one complete JSON value from UTF-16 text."),
        new("Deserialize", Stream, "utf8", "DecodeDocument", "Reads one complete UTF-8 value through EOF and leaves the stream open."),
        new("EnumerateArray", Stream, "utf8", "Array",
            "Yields owned array elements from the current stream position. Enumerate once. " +
            "Stopping early leaves the suffix unchecked and buffered bytes may already have been read. The stream remains open.")
    ];

    private sealed partial class Emitter
    {
        // The span converter defers decoding setter values until after construction. Use that
        // ordering wherever a model or one of its children has a deserialization callback.
        private readonly HashSet<string> typesWithCallbacks = new(StringComparer.Ordinal);

        private void FindTypesWithCallbacks(PlanList<Reader> readers)
        {
            var pending = new Stack<string>(readers.Where(r => r.HasOnDeserializing || r.HasOnDeserialized).Select(r => r.Type));
            if (pending.Count == 0) return;
            var parents = readers.SelectMany(reader => Children(reader), (parent, child) => (parent.Type, child.ReaderType))
                .Where(edge => edge.ReaderType != null).ToLookup(edge => edge.ReaderType!, edge => edge.Type);
            while (pending.Count > 0)
            {
                string type = pending.Pop();
                if (typesWithCallbacks.Add(type))
                    foreach (string parent in parents[type]) pending.Push(parent);
            }

            static IEnumerable<ReadValue> Children(Reader reader) => reader switch
            {
                ObjectReader model => model.Members.Select(member => member.Read),
                SequenceReader sequence => [sequence.Element],
                MapReader map => [map.Value],
                _ => throw new InvalidOperationException()
            };
        }

        public string GenerateParser(ParserPlan plan)
        {
            Line("// <auto-generated/>");
            Line("#nullable enable annotations");
            Line("#nullable disable warnings");
            Open(plan.Header);
            FindTypesWithCallbacks(plan.Readers);
            for (int i = 0; i < plan.Readers.Count; i++) readerIds.Add(plan.Readers[i].Type, i);
            foreach (var entry in EntryPoints) EmitDispatch(plan.Roots, entry);
            Line($"private static global::System.NotSupportedException {PrivateName("Unsupported")}<T>() => " +
                "new($\"No JsonSlim decoder was generated for {typeof(T)}. " +
                "Register the type explicitly when using an open generic helper.\");");

            for (int i = 0; i < plan.Roots.Count; i++) EmitSpanRoot(plan.Roots[i], i);
            EmitReaders(plan.Readers);
            streaming = true;
            Line($"private delegate void {PrivateName("ApplySetter")}<T>(ref T result);");
            for (int i = 0; i < plan.Roots.Count; i++)
            {
                EmitStreamRoot(plan.Roots[i], i);
                EmitArrayEnumerator(plan.Roots[i].Type, i);
            }
            EmitReaders(plan.Readers);
            EmitAccessors();
            if (plan.Readers.Any(reader => reader.HasOnDeserializing))
                Line($"private static void {PrivateName("InvokeOnDeserializing")}<T>(ref T value) " +
                    "where T : global::System.Text.Json.Serialization.IJsonOnDeserializing => value.OnDeserializing();");
            if (plan.Readers.Any(reader => reader.HasOnDeserialized))
                Line($"private static void {PrivateName("InvokeOnDeserialized")}<T>(ref T value) " +
                    "where T : global::System.Text.Json.Serialization.IJsonOnDeserialized => value.OnDeserialized();");
            Close();
            return code.ToString();
        }

        private void EmitSpanRoot(Root root, int i)
        {
            string type = root.Type;
            string decode = PrivateName("Decode", i);
            Open($"private static {type} {PrivateName("DecodeText", i)}({Chars} json, int maxDepth)");
            Line($"return global::JsonSlim.JsonSlimInput.Decode<{type}>(json, maxDepth, " +
                $"static (utf8, depth) => {decode}(utf8, depth, useUtf16Offsets: true));");
            Close();
            Open($"private static {root.Type} {decode}({Bytes} utf8, int maxDepth, bool useUtf16Offsets = false)");
            Line($"var reader = {ReaderType}.Create(utf8, maxDepth, useUtf16Offsets);");
            Line($"var value = {Read(root.Read)};");
            Line("reader.Complete();");
            Line("return value;");
            Close();
        }

        private void EmitStreamRoot(Root root, int i)
        {
            string type = root.Type;
            Open($"private static {type} {PrivateName("DecodeDocument", i)}({Stream} utf8, int maxDepth)");
            Line($"var reader = new {ReaderType}(utf8, maxDepth);");
            Line($"var value = {PrivateName("DecodeStream", i)}(ref reader);");
            Line("reader.Complete();");
            Line("return value;");
            Close();
            Open($"private static {type} {PrivateName("DecodeStream", i)}(ref {ReaderType} reader)");
            Line($"return {Read(root.Read)};");
            Close();
        }

        private void EmitArrayEnumerator(string type, int i)
        {
            string items = $"global::System.Collections.Generic.IEnumerable<{type}>";
            Open($"private static {items} {PrivateName("Array", i)}({Stream} utf8, int maxDepth)");
            Line($"return Elements(new {ReaderType}(utf8, maxDepth));");
            Open($"static {items} Elements({ReaderType} reader)");
            Line("reader.BeginArrayEnumeration();");
            Open("if (reader.HasMembers((byte)']'))");
            Line("bool more;");
            Open("do");
            Line($"var value = {PrivateName("DecodeStream", i)}(ref reader);");
            Line("more = reader.MoreMembers((byte)']');");
            Line("yield return value;");
            Close();
            Line("while (more);");
            Close();
            Line("reader.Complete();");
            Close();
            Close();
        }

        private void EmitAccessors()
        {
            foreach (var accessor in accessors)
            {
                Open($"private static class {PrivateName("__JsonSlimAccess", accessorIds[accessor])}{accessor.Header}");
                Line(accessor.Attribute);
                Line(accessor.Signature);
                Close();
            }
        }

        private void EmitDispatch(PlanList<Root> roots, EntryPoint entry)
        {
            // Small inlineable groups let the JIT fold closed typeof(T) tests before
            // reaching a concrete decoder, even when the full dispatch exceeds its IL budget.
            const int groupSize = 12;
            string prefix = entry.Operation + "Group";
            Line($"/// <summary>{entry.Summary}</summary>");
            Line("/// <exception cref=\"global::System.Text.Json.JsonException\">" +
                "Invalid JSON, an incompatible value, or a missing required property.</exception>");
            Line("/// <exception cref=\"global::System.NotSupportedException\">The requested type has no generated decoder.</exception>");
            Line("/// <exception cref=\"global::System.ArgumentOutOfRangeException\">The depth limit must be positive.</exception>");
            if (entry.UsesStream)
                Line("/// <exception cref=\"global::System.ArgumentNullException\">The stream is null.</exception>");
            if (entry.Operation == "Array")
                Line("/// <exception cref=\"global::System.InvalidOperationException\">" +
                    "A second enumeration was started on the same sequence.</exception>");
            for (int start = 0; start < Math.Max(1, roots.Count); start += groupSize)
            {
                Line(Inline);
                Open(start == 0 ? entry.Signature : $"private static {entry.Result} {PrivateName(prefix, start)}<T>({entry.Parameters})");
                int end = Math.Min(start + groupSize, roots.Count);
                for (int i = start; i < end; i++)
                    Line($"if (typeof(T) == typeof({roots[i].Type})) return ({entry.Cast})(object)" +
                        $"{PrivateName(entry.Operation, i)}({entry.Arguments})!;");
                Line(end == roots.Count
                    ? $"throw {PrivateName("Unsupported")}<T>();"
                    : $"return {PrivateName(prefix, end)}<T>({entry.Arguments});");
                Close();
            }
        }
    }
}
