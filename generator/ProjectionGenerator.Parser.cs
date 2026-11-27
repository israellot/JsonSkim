using System.Collections.Immutable;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace IsraelLot.SimdJson.Generator;

public sealed partial class ProjectionGenerator
{
    private const string NamingAttribute = "JsonSkim.JsonSkimParserNameAttribute";
    private const string Bytes = "global::System.ReadOnlySpan<byte>";
    private const string Chars = "global::System.ReadOnlySpan<char>";
    private const string Stream = "global::System.IO.Stream";
    private const string Items = "global::System.Collections.Generic.IEnumerable<T?>";
    private const string Inline = "[global::System.Runtime.CompilerServices.MethodImpl(global::System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]";

    private static void RegisterParser(IncrementalGeneratorInitializationContext context)
    {
        var calls = context.SyntaxProvider.CreateSyntaxProvider(
            static (node, _) => node is GenericNameSyntax { Identifier.ValueText: "Deserialize" or "EnumerateArray", Arity: 1 },
            static (ctx, _) => (GenericNameSyntax)ctx.Node).Collect();
        var models = context.SyntaxProvider.ForAttributeWithMetadataName(Marker,
            static (node, _) => node is BaseTypeDeclarationSyntax,
            static (ctx, _) => (BaseTypeDeclarationSyntax)ctx.TargetNode).Collect();
        var rootNamespace = context.AnalyzerConfigOptionsProvider.Select(static (options, _) =>
            options.GlobalOptions.TryGetValue("build_property.RootNamespace", out var ns) ? ns : null);
        context.RegisterSourceOutput(context.CompilationProvider.Combine(rootNamespace).Combine(calls).Combine(models),
            static (output, input) =>
            {
                var (((compilation, ns), calls), models) = input;
                if (compilation.GetTypeByMetadataName(Marker) is not { } marker ||
                    SymbolEqualityComparer.Default.Equals(marker.ContainingAssembly, compilation.Assembly)) return;
                try { GenerateParser(output, compilation, ns ?? "", calls, models); }
                catch (ContractException error)
                {
                    output.ReportDiagnostic(Diagnostic.Create(InvalidContract, error.Location, error.Message));
                }
            });
    }

    private static void GenerateParser(SourceProductionContext output, Compilation compilation, string ns,
        ImmutableArray<GenericNameSyntax> calls, ImmutableArray<BaseTypeDeclarationSyntax> models)
    {
        string name = "JsonSkimParser";
        var rename = compilation.Assembly.GetAttributes().FirstOrDefault(a => a.AttributeClass?.ToDisplayString() == NamingAttribute);
        if (rename != null)
        {
            name = rename.ConstructorArguments.FirstOrDefault().Value as string ?? "";
            if (!SyntaxFacts.IsValidIdentifier(name) || SyntaxFacts.GetKeywordKind(name) != SyntaxKind.None ||
                name is "Deserialize" or "EnumerateArray" || name.StartsWith("@", StringComparison.Ordinal))
                throw new ContractException(compilation.Assembly, $"Invalid JsonSkim parser name '{name}'.");
        }
        string fullName = ns.Length == 0 ? name : ns + "." + name;
        if (compilation.Assembly.GetTypeByMetadataName(fullName) != null)
            throw new ContractException(compilation.Assembly, $"JsonSkim parser name '{fullName}' is already declared.");

        // Bind against the proposed facade. This also resolves aliases and using-static imports
        // and keeps unrelated methods named Deserialize<T> out of the generated contract.
        string header = (ns.Length == 0 ? "" : $"namespace {ns};\n") + $"public static class {name}";
        string stub = header + " { " + string.Join(" ", ParserSignatures().Select(s => s + " => throw null!;")) + " }";
        var options = compilation.SyntaxTrees.FirstOrDefault()?.Options as CSharpParseOptions;
        compilation = compilation.AddSyntaxTrees(CSharpSyntaxTree.ParseText(stub, options));
        var parser = compilation.Assembly.GetTypeByMetadataName(fullName)!;
        var roots = new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default);
        foreach (var attr in compilation.Assembly.GetAttributes().Where(a => a.AttributeClass?.ToDisplayString() == Marker))
        {
            if (attr.ConstructorArguments.FirstOrDefault().Value is not ITypeSymbol root)
                throw new ContractException(compilation.Assembly, "An assembly registration requires a closed root type.");
            AddRoot(root);
        }
        foreach (var model in models)
        {
            var symbol = compilation.GetSemanticModel(model.SyntaxTree).GetDeclaredSymbol(model)!;
            foreach (var attr in symbol.GetAttributes().Where(a => a.AttributeClass?.ToDisplayString() == Marker))
            {
                if (attr.ConstructorArguments.Length != 0)
                    throw new ContractException(symbol, "Annotate the model with [JsonSkimSerializable], or register a closed type on the assembly.");
                AddRoot(symbol);
            }
        }
        foreach (var group in calls.GroupBy(call => call.SyntaxTree))
        {
            var semantics = compilation.GetSemanticModel(group.Key);
            foreach (var call in group)
            {
                output.CancellationToken.ThrowIfCancellationRequested();
                var binding = semantics.GetSymbolInfo(call);
                if (!IsParser(binding.Symbol) && !binding.CandidateSymbols.Any(IsParser)) continue;
                var type = semantics.GetTypeInfo(call.TypeArgumentList.Arguments[0]).Type;
                if (type != null && IsClosed(type)) AddRoot(type);
            }
        }

        var emitter = new Emitter(parser, compilation, Marker, "global::JsonSkim.ProjectionReader", output.CancellationToken);
        output.AddSource(name + ".g.cs", SourceText.From(emitter.GenerateParser(header,
            roots.OrderBy(t => t.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat), StringComparer.Ordinal).ToArray()), Encoding.UTF8));

        bool IsParser(ISymbol? symbol) => symbol is IMethodSymbol method &&
            SymbolEqualityComparer.Default.Equals(method.ContainingType, parser);
        void AddRoot(ITypeSymbol root)
        {
            if (!IsClosed(root)) throw new ContractException(root, $"JsonSkim registration '{root}' must be a closed type.");
            roots.Add(root);
        }
    }

    private static bool IsClosed(ITypeSymbol type) => type switch
    {
        IArrayTypeSymbol array => IsClosed(array.ElementType),
        INamedTypeSymbol named => !named.IsUnboundGenericType && named.TypeKind != TypeKind.Error &&
            named.TypeArguments.All(IsClosed) && (named.ContainingType == null || IsClosed(named.ContainingType)),
        _ => false
    };

    private static string[] ParserSignatures() =>
    [
        $"public static T? Deserialize<T>({Bytes} utf8, int maxDepth = 64)",
        $"public static T? Deserialize<T>({Chars} json, int maxDepth = 64)",
        $"public static T? Deserialize<T>({Stream} utf8, int maxDepth = 64)",
        $"public static {Items} EnumerateArray<T>({Stream} utf8, int maxDepth = 64)"
    ];

    private sealed partial class Emitter
    {
        public string GenerateParser(string header, ITypeSymbol[] roots)
        {
            Line("// <auto-generated/>");
            Line("#nullable enable annotations");
            Line("#nullable disable warnings");
            Open(header);
            var api = ParserSignatures();
            EmitDispatch(roots, api[0], Bytes + " utf8, int maxDepth", "utf8, maxDepth", "Decode", "T");
            EmitDispatch(roots, api[1], Chars + " json, int maxDepth", "json, maxDepth", "DecodeText", "T");
            EmitDispatch(roots, api[2], Stream + " utf8, int maxDepth", "utf8, maxDepth", "DecodeDocument", "T");
            EmitDispatch(roots, api[3], Stream + " utf8, int maxDepth", "utf8, maxDepth", "Array", Items);
            Line("private static global::System.NotSupportedException Unsupported<T>() => new($\"No JsonSkim decoder was generated for {typeof(T)}. Register the type explicitly when using an open generic helper.\");");
            for (int i = 0; i < roots.Length; i++)
            {
                var root = roots[i];
                string type = TypeName(root);
                Open($"private static {type} DecodeText{i}({Chars} json, int maxDepth)");
                Line("global::System.ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxDepth);");
                Line("global::System.Span<byte> scratch = stackalloc byte[512];");
                Line("using var encoded = new global::JsonSkim.ProjectionInput(json, scratch);");
                Line($"return Decode{i}(encoded.Bytes, maxDepth);");
                Close();
                Open($"private static {TypeName(root)} Decode{i}({Bytes} utf8, int maxDepth)");
                Line($"var reader = new {ReaderType}(utf8, maxDepth);");
                Line($"var value = {ReadExpression(root, root)};");
                Line("reader.Complete();");
                Line("return value;");
                Close();
            }
            EmitReaders();
            streaming = true;
            emittingReader = -1;
            Line("private delegate void ApplySetter<T>(ref T result);");
            for (int i = 0; i < roots.Length; i++)
            {
                string type = TypeName(roots[i]);
                Open($"private static {type} DecodeDocument{i}({Stream} utf8, int maxDepth)");
                Line($"var reader = new {ReaderType}(utf8, maxDepth);");
                Line($"var value = DecodeStream{i}(ref reader);");
                Line("reader.Complete();");
                Line("return value;");
                Close();
                Open($"private static {type} DecodeStream{i}(ref {ReaderType} reader)");
                Line($"return {ReadExpression(roots[i], roots[i])};");
                Close();
                string items = $"global::System.Collections.Generic.IEnumerable<{type}>";
                Open($"private static {items} Array{i}({Stream} utf8, int maxDepth)");
                Line($"return Elements(new {ReaderType}(utf8, maxDepth));");
                Open($"static {items} Elements({ReaderType} reader)");
                Line("reader.BeginArray();");
                Open("if (reader.HasMembers((byte)']'))");
                Line("bool more;");
                Open("do");
                Line($"var value = DecodeStream{i}(ref reader);");
                Line("more = reader.MoreMembers((byte)']');");
                Line("yield return value;");
                Close();
                Line("while (more);");
                Close();
                Line("reader.Complete();");
                Close();
                Close();
            }
            EmitReaders();
            EmitAccessors();
            Close();
            return code.ToString();
        }

        private void EmitDispatch(ITypeSymbol[] roots, string signature, string parameters, string args, string operation, string cast)
        {
            // Small inlineable groups let the JIT fold closed typeof(T) tests before
            // reaching a concrete decoder, even when the full dispatch exceeds its IL budget.
            const int groupSize = 12;
            string prefix = operation + "Group";
            string result = cast == "T" ? "T?" : cast;
            for (int start = 0; start < Math.Max(1, roots.Length); start += groupSize)
            {
                Line(Inline);
                Open(start == 0 ? signature : $"private static {result} {prefix}{start}<T>({parameters})");
                int end = Math.Min(start + groupSize, roots.Length);
                for (int i = start; i < end; i++)
                    Line($"if (typeof(T) == typeof({TypeName(roots[i])})) return ({cast})(object){operation}{i}({args})!;");
                Line(end == roots.Length ? "throw Unsupported<T>();" : $"return {prefix}{end}<T>({args});");
                Close();
            }
        }
    }
}
