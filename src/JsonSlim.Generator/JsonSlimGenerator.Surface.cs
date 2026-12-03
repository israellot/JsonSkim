using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace JsonSlim.Generator;

// The binding cache decides what an edit can have affected without asking the
// semantic model. It reads syntax only: every declaration is reduced to a
// fingerprint of its tokens, and two runs are compared fingerprint by fingerprint.
public sealed partial class JsonSlimGenerator
{
    // The tokens of a declaration that binding can observe, and the identifiers among them.
    // Text holds the tokens, length-prefixed so that two different sequences never produce
    // the same text. Names holds every identifier. ExpressionNames holds the identifiers
    // inside attributes, default values and using directives. Those can name constants and
    // enum members, so a reader depends on the members of whatever they refer to.
    private sealed record Fingerprint(string Text, string[] Names, string[] ExpressionNames);

    // One declaration of a simple name. Model covers the whole declaration and changes when
    // a member changes. Lookup covers the header and changes when the name could resolve differently.
    private sealed record DeclaredName(string Name, Fingerprint Model, Fingerprint Lookup);

    // Index declarations by simple name deliberately: introducing another type of
    // the same name can change C# lookup even when the old declaration is untouched.
    private sealed class SourceSurface
    {
        private readonly Dictionary<string, List<DeclaredName>> declarations = new(StringComparer.Ordinal);
        private readonly HashSet<string> globalImportNames = new(StringComparer.Ordinal);

        // A change to any of these can affect every reader, so nothing is reused across it.
        private readonly CompilationOptions options;
        private readonly MetadataReference[] references;
        private readonly ParseOptions[] parseOptions;
        private readonly string? assemblyName, rootNamespace;
        private readonly string[] ambient;

        public SourceSurface(Compilation compilation, string? ns,
            ConditionalWeakTable<SyntaxTree, FileSurface> files, CancellationToken token)
        {
            options = compilation.Options;
            references = compilation.References.ToArray();
            assemblyName = compilation.AssemblyName;
            rootNamespace = ns;
            parseOptions = compilation.SyntaxTrees.Select(t => t.Options).Distinct().ToArray();
            var context = new List<string>();
            foreach (var tree in compilation.SyntaxTrees)
            {
                token.ThrowIfCancellationRequested();
                // An unedited file keeps its syntax tree, so its fingerprints are computed once.
                var file = files.GetValue(tree, t => new FileSurface(t, token));
                globalImportNames.UnionWith(file.GlobalImports.ExpressionNames);
                if (file.Ambient.Length != 0) context.Add(file.Ambient);
                foreach (var declaration in file.Declarations)
                {
                    if (!declarations.TryGetValue(declaration.Name, out var entries))
                        declarations.Add(declaration.Name, entries = new());
                    entries.Add(declaration);
                }
            }
            ambient = context.ToArray();
        }

        // Collects the names that changed since the old run. Returns false when the
        // two runs differ in a way that invalidates every reader.
        public bool TryDiff(SourceSurface old, HashSet<string> changedModels, HashSet<string> changedLookups)
        {
            if (!SharesEnvironmentWith(old)) return false;
            foreach (var pair in declarations)
            {
                string name = pair.Key;
                var current = pair.Value;
                if (!old.declarations.TryGetValue(name, out var prior) || current.Count != prior.Count)
                {
                    MarkChanged(name);
                    continue;
                }
                for (int i = 0; i < prior.Count; i++)
                {
                    // Declarations from an unedited file are the same instances as before.
                    if (ReferenceEquals(current[i], prior[i])) continue;
                    if (current[i].Model.Text != prior[i].Model.Text) changedModels.Add(name);
                    if (current[i].Lookup.Text != prior[i].Lookup.Text) changedLookups.Add(name);
                }
            }
            foreach (string removed in old.declarations.Keys)
                if (!declarations.ContainsKey(removed)) MarkChanged(removed);
            return true;

            void MarkChanged(string name)
            {
                changedModels.Add(name);
                changedLookups.Add(name);
            }
        }

        private bool SharesEnvironmentWith(SourceSurface old)
        {
            if (assemblyName != old.assemblyName || rootNamespace != old.rootNamespace) return false;
            if (!options.Equals(old.options) || !references.SequenceEqual(old.references)) return false;
            // The cache handles only a project whose files all share one set of regular parse options.
            if (parseOptions.Length != 1 || parseOptions[0].Kind != SourceCodeKind.Regular) return false;
            return parseOptions.SequenceEqual(old.parseOptions) && ambient.SequenceEqual(old.ambient);
        }

        public void IncludeGlobalImports(Dependencies dependencies)
        {
            foreach (string name in globalImportNames) Include(name, members: true, dependencies);
        }

        // Adds the name to the dependencies, then every name its declarations mention,
        // and so on until nothing new is reached. Pass members: true when the reader
        // depends on the members of the name, not only on how it resolves.
        public void Include(string name, bool members, Dependencies dependencies)
        {
            if (!Record(name, members)) return;
            var pending = new Stack<(string Name, bool Members)>();
            pending.Push((name, members));
            while (pending.Count != 0)
            {
                var item = pending.Pop();
                foreach (var declaration in declarations[item.Name])
                {
                    var fingerprint = item.Members ? declaration.Model : declaration.Lookup;
                    foreach (string reference in fingerprint.Names)
                        if (Record(reference, withMembers: false)) pending.Push((reference, false));
                    // Attributes and optional defaults can use constructors, constants
                    // and enum members declared outside the model.
                    foreach (string reference in fingerprint.ExpressionNames)
                        if (Record(reference, withMembers: true)) pending.Push((reference, true));
                }
            }

            // Returns true when the name is new and has declarations to follow. A name that source
            // does not declare is recorded too, so that declaring it later invalidates the reader.
            bool Record(string reference, bool withMembers) =>
                (withMembers ? dependencies.Models : dependencies.Lookups).Add(reference) &&
                declarations.ContainsKey(reference);
        }
    }

    // The declarations of one syntax tree. An unedited file keeps its instance between runs.
    private sealed class FileSurface
    {
        public readonly List<DeclaredName> Declarations = new();

        // The parts of the file that affect binding in every other file.
        public string Ambient { get; }
        public Fingerprint GlobalImports { get; }

        public FileSurface(SyntaxTree tree, CancellationToken token)
        {
            var root = (CompilationUnitSyntax)tree.GetRoot(token);
            // Global imports and assembly metadata change the binding environment for every file.
            GlobalImports = Describe(root.Usings.Where(u => !u.GlobalKeyword.IsKind(SyntaxKind.None)), "");
            var directives = root.ContainsDirectives
                ? root.DescendantTrivia().Where(t =>
                    t.IsKind(SyntaxKind.DefineDirectiveTrivia) || t.IsKind(SyntaxKind.UndefDirectiveTrivia))
                    .Select(t => t.GetStructure()!)
                : Enumerable.Empty<SyntaxNode>();
            // Assembly attributes are read with the imports of the file that declares them.
            var assemblyContext = root.AttributeLists.Count == 0 ? Enumerable.Empty<SyntaxNode>() :
                root.Externs.Cast<SyntaxNode>().Concat(root.Usings).Concat(root.AttributeLists);
            Ambient = Describe(assemblyContext.Concat(directives), GlobalImports.Text).Text;
            Visit(root.Members, tree.FilePath, root.Usings.Cast<SyntaxNode>().Concat(root.Externs).ToArray(), token);
        }

        // The scope is the file path followed by the enclosing namespaces and types. The imports
        // are the using and extern directives in effect. Describe writes both into a fingerprint,
        // because the same tokens can bind differently in another scope.
        private void Visit(SyntaxList<MemberDeclarationSyntax> members, string scope, SyntaxNode[] imports, CancellationToken token)
        {
            foreach (var member in members)
            {
                token.ThrowIfCancellationRequested();
                switch (member)
                {
                    case BaseNamespaceDeclarationSyntax ns:
                        AddNamespace(ns, scope, imports, token);
                        break;
                    case BaseTypeDeclarationSyntax type:
                        AddType(type, scope, imports, token);
                        break;
                    case DelegateDeclarationSyntax del:
                        var shape = Describe(imports.Append<SyntaxNode>(del), scope);
                        Declarations.Add(new DeclaredName(del.Identifier.ValueText, shape, shape));
                        break;
                }
            }
        }

        private void AddNamespace(BaseNamespaceDeclarationSyntax ns, string scope, SyntaxNode[] imports, CancellationToken token)
        {
            string inner = scope + "/" + ns.Name.WithoutTrivia();
            Visit(ns.Members, inner, imports.Concat(ns.Usings).Concat(ns.Externs).ToArray(), token);
            // A namespace can shadow an imported type.
            foreach (var id in ns.Name.DescendantTokens().Where(t => t.IsKind(SyntaxKind.IdentifierToken)))
            {
                var name = new Fingerprint(inner, [], []);
                Declarations.Add(new DeclaredName(id.ValueText, name, name));
            }
        }

        private void AddType(BaseTypeDeclarationSyntax type, string scope, SyntaxNode[] imports, CancellationToken token)
        {
            var header = Describe(imports.Append<SyntaxNode>(type), scope, headerOnly: true);
            var model = Describe(imports.Append<SyntaxNode>(type), scope);
            Declarations.Add(new DeclaredName(type.Identifier.ValueText, model, header));
            if (type is TypeDeclarationSyntax container)
            {
                string inner = scope + "/" + container.Identifier.ValueText;
                Visit(container.Members, inner, imports, token);
                // Helper methods do not participate in member/constructor binding,
                // but their declarations can change overload and attribute name lookup.
                foreach (var method in container.Members.OfType<MethodDeclarationSyntax>())
                {
                    var lookup = Describe(imports.Append<SyntaxNode>(method), inner);
                    Declarations.Add(new DeclaredName(method.Identifier.ValueText, lookup, lookup));
                }
                // An attribute or default value can name a constant or an enum member directly. Both carry
                // the fingerprint of the type that declares them, so editing that type invalidates their users.
                foreach (var field in container.Members.OfType<FieldDeclarationSyntax>()
                    .Where(f => f.Modifiers.Any(SyntaxKind.ConstKeyword)))
                    foreach (var variable in field.Declaration.Variables)
                        Declarations.Add(new DeclaredName(variable.Identifier.ValueText, model, model));
            }
            if (type is EnumDeclarationSyntax enumeration)
                foreach (var value in enumeration.Members)
                    Declarations.Add(new DeclaredName(value.Identifier.ValueText, model, model));
        }

        // Fingerprints the tokens that binding can observe. A header leaves out the
        // members and the primary constructor of a type.
        private static Fingerprint Describe(IEnumerable<SyntaxNode> declarations, string scope, bool headerOnly = false)
        {
            var text = new StringBuilder(scope);
            var names = new HashSet<string>(StringComparer.Ordinal);
            var expressions = new HashSet<string>(StringComparer.Ordinal);
            foreach (var declaration in declarations) Write(declaration, inExpression: false);
            return new Fingerprint(text.ToString(), names.ToArray(), expressions.ToArray());

            void Write(SyntaxNode node, bool inExpression)
            {
                // Bodies are left out, so editing one changes no fingerprint.
                if (node is BlockSyntax or ArrowExpressionClauseSyntax) return;
                inExpression |= node is AttributeSyntax or EqualsValueClauseSyntax or UsingDirectiveSyntax;
                foreach (var child in node.ChildNodesAndTokens())
                {
                    if (child.AsNode() is { } nested)
                    {
                        // Binding checks method attributes for deserialization callbacks.
                        if (!headerOnly && node is BaseTypeDeclarationSyntax && nested is MethodDeclarationSyntax method)
                        {
                            foreach (var list in method.AttributeLists) Write(list, inExpression);
                        }
                        else if (!IsUnobservedInitializer(node, nested) && !IsDescribedElsewhere(node, nested))
                            Write(nested, inExpression);
                        continue;
                    }

                    var token = child.AsToken();
                    if (IsLayoutOnly(node, token)) continue;
                    text.Append('|').Append(token.Text.Length).Append(':').Append(token.Text);
                    if (!token.IsKind(SyntaxKind.IdentifierToken)) continue;
                    names.Add(token.ValueText);
                    if (inExpression)
                    {
                        expressions.Add(token.ValueText);
                        // [Name] can refer to a type declared as NameAttribute.
                        expressions.Add(token.ValueText + "Attribute");
                    }
                }
            }

            // Initializers of properties and non-constant fields are left out. Constant values and parameter defaults stay.
            static bool IsUnobservedInitializer(SyntaxNode node, SyntaxNode nested) =>
                nested is EqualsValueClauseSyntax && (node is PropertyDeclarationSyntax ||
                    node is VariableDeclaratorSyntax && node.Parent?.Parent is FieldDeclarationSyntax field &&
                    !field.Modifiers.Any(SyntaxKind.ConstKeyword));

            // Nested types, delegates and methods get fingerprints of their own. A header also leaves out the members.
            bool IsDescribedElsewhere(SyntaxNode node, SyntaxNode nested) =>
                node is BaseTypeDeclarationSyntax &&
                (nested is BaseTypeDeclarationSyntax or DelegateDeclarationSyntax or MethodDeclarationSyntax ||
                 headerOnly && nested is MemberDeclarationSyntax or EnumMemberDeclarationSyntax or ParameterListSyntax);

            // Braces and a closing semicolon say only whether a body follows.
            static bool IsLayoutOnly(SyntaxNode node, SyntaxToken token) =>
                node is BaseMethodDeclarationSyntax && token.IsKind(SyntaxKind.SemicolonToken) ||
                node is BaseTypeDeclarationSyntax && token.Kind() is SyntaxKind.OpenBraceToken or
                    SyntaxKind.CloseBraceToken or SyntaxKind.SemicolonToken;
        }
    }
}
