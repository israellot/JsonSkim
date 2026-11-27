using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace JsonSkim.Generator;

public sealed partial class ProjectionGenerator
{
    // Index declarations by simple name deliberately: introducing another type of
    // the same name can change C# lookup even when the old declaration is untouched.
    private sealed record Stamp(string Text, string[] Names, string[] ExpressionNames);
    private sealed record Part(string Name, Stamp Model, Stamp Lookup);

    private sealed class SourceSurface
    {
        private readonly Dictionary<string, List<Part>> parts = new(StringComparer.Ordinal);
        private readonly CompilationOptions options;
        private readonly MetadataReference[] references;
        private readonly string? assemblyName, rootNamespace;
        private readonly string[] ambient;
        private readonly HashSet<string> importNames = new(StringComparer.Ordinal);
        private readonly ParseOptions[] parseOptions;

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
                var file = files.GetValue(tree, t => new FileSurface(t, token));
                importNames.UnionWith(file.GlobalImports.ExpressionNames);
                if (file.Ambient.Length != 0) context.Add(file.Ambient);
                foreach (var part in file.Parts)
                {
                    if (!parts.TryGetValue(part.Name, out var entries)) parts.Add(part.Name, entries = new());
                    entries.Add(part);
                }
            }
            ambient = context.ToArray();
        }

        public bool Compare(SourceSurface old, HashSet<string> models, HashSet<string> names)
        {
            if (assemblyName != old.assemblyName || rootNamespace != old.rootNamespace || !options.Equals(old.options) ||
                !references.SequenceEqual(old.references) || parseOptions.Length != 1 || parseOptions[0].Kind != SourceCodeKind.Regular ||
                !parseOptions.SequenceEqual(old.parseOptions) ||
                !ambient.SequenceEqual(old.ambient)) return false;
            foreach (var pair in parts)
            {
                if (!old.parts.TryGetValue(pair.Key, out var prior) || pair.Value.Count != prior.Count)
                {
                    models.Add(pair.Key);
                    names.Add(pair.Key);
                    continue;
                }
                for (int i = 0; i < prior.Count; i++)
                {
                    var now = pair.Value[i];
                    if (ReferenceEquals(now, prior[i])) continue;
                    if (now.Model.Text != prior[i].Model.Text) models.Add(pair.Key);
                    if (now.Lookup.Text != prior[i].Lookup.Text) names.Add(pair.Key);
                }
            }
            foreach (string removed in old.parts.Keys)
                if (!parts.ContainsKey(removed)) { models.Add(removed); names.Add(removed); }
            return true;
        }

        public void IncludeGlobalImports(Dependencies dependencies)
        {
            foreach (string name in importNames) Include(name, true, dependencies);
        }

        public void Include(string name, bool members, Dependencies dependencies)
        {
            if (!(members ? dependencies.Models : dependencies.Names).Add(name) || !parts.ContainsKey(name)) return;
            var pending = new Stack<(string Name, bool Members)>();
            pending.Push((name, members));
            while (pending.Count != 0)
            {
                var item = pending.Pop();
                foreach (var part in parts[item.Name])
                {
                    var stamp = item.Members ? part.Model : part.Lookup;
                    foreach (string reference in stamp.Names) Enqueue(reference, false);
                    // Attributes and optional defaults can use constructors, constants
                    // and enum members declared outside the model.
                    foreach (string reference in stamp.ExpressionNames) Enqueue(reference, true);
                }
            }

            void Enqueue(string reference, bool full)
            {
                if ((full ? dependencies.Models : dependencies.Names).Add(reference) && parts.ContainsKey(reference))
                    pending.Push((reference, full));
            }
        }
    }

    private sealed class FileSurface
    {
        public readonly List<Part> Parts = new();
        public string Ambient { get; }
        public Stamp GlobalImports { get; }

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
            var assemblyContext = root.AttributeLists.Count == 0 ? Enumerable.Empty<SyntaxNode>() :
                root.Externs.Cast<SyntaxNode>().Concat(root.Usings).Concat(root.AttributeLists);
            Ambient = Describe(assemblyContext.Concat(directives), GlobalImports.Text).Text;
            Visit(root.Members, tree.FilePath, root.Usings.Cast<SyntaxNode>().Concat(root.Externs).ToArray(), token);
        }

        private void Visit(SyntaxList<MemberDeclarationSyntax> members, string scope, SyntaxNode[] imports, CancellationToken token)
        {
            foreach (var member in members)
            {
                token.ThrowIfCancellationRequested();
                if (member is BaseNamespaceDeclarationSyntax ns)
                {
                    Visit(ns.Members, scope + "/" + ns.Name.WithoutTrivia(), imports.Concat(ns.Usings).Concat(ns.Externs).ToArray(), token);
                    // A namespace can shadow an imported type.
                    foreach (var id in ns.Name.DescendantTokens().Where(t => t.IsKind(SyntaxKind.IdentifierToken)))
                    {
                        var name = new Stamp(scope + "/" + ns.Name.WithoutTrivia(), [], []);
                        Parts.Add(new Part(id.ValueText, name, name));
                    }
                }
                else if (member is BaseTypeDeclarationSyntax type)
                {
                    var header = Describe(imports.Append<SyntaxNode>(type), scope, header: true);
                    var model = Describe(imports.Append<SyntaxNode>(type), scope);
                    Parts.Add(new Part(type.Identifier.ValueText, model, header));
                    if (type is TypeDeclarationSyntax container)
                    {
                        Visit(container.Members, scope + "/" + container.Identifier.ValueText, imports, token);
                        // Helper methods do not participate in member/constructor binding,
                        // but their declarations can change overload and attribute name lookup.
                        foreach (var method in container.Members.OfType<MethodDeclarationSyntax>())
                        {
                            var lookup = Describe(imports.Append<SyntaxNode>(method), scope + "/" + container.Identifier.ValueText);
                            Parts.Add(new Part(method.Identifier.ValueText, lookup, lookup));
                        }
                        foreach (var field in container.Members.OfType<FieldDeclarationSyntax>()
                            .Where(f => f.Modifiers.Any(SyntaxKind.ConstKeyword)))
                            foreach (var variable in field.Declaration.Variables)
                                Parts.Add(new Part(variable.Identifier.ValueText, model, model));
                    }
                    if (type is EnumDeclarationSyntax enumeration)
                        foreach (var value in enumeration.Members) Parts.Add(new Part(value.Identifier.ValueText, model, model));
                }
                else if (member is DelegateDeclarationSyntax del)
                {
                    var shape = Describe(imports.Append<SyntaxNode>(del), scope);
                    Parts.Add(new Part(del.Identifier.ValueText, shape, shape));
                }
            }
        }

        private static Stamp Describe(IEnumerable<SyntaxNode> declarations, string scope, bool header = false)
        {
            var text = new StringBuilder(scope);
            var names = new HashSet<string>(StringComparer.Ordinal);
            var expressions = new HashSet<string>(StringComparer.Ordinal);
            foreach (var declaration in declarations) Write(declaration, false);
            return new Stamp(text.ToString(), names.ToArray(), expressions.ToArray());

            void Write(SyntaxNode node, bool expression)
            {
                if (node is BlockSyntax or ArrowExpressionClauseSyntax) return;
                expression |= node is AttributeSyntax or EqualsValueClauseSyntax or UsingDirectiveSyntax;
                foreach (var child in node.ChildNodesAndTokens())
                {
                    if (child.IsNode)
                    {
                        var nested = child.AsNode()!;
                        if (nested is EqualsValueClauseSyntax && (node is PropertyDeclarationSyntax ||
                            node is VariableDeclaratorSyntax && node.Parent?.Parent is FieldDeclarationSyntax field &&
                            !field.Modifiers.Any(SyntaxKind.ConstKeyword))) continue;
                        if (node is BaseTypeDeclarationSyntax &&
                            (nested is BaseTypeDeclarationSyntax or DelegateDeclarationSyntax or MethodDeclarationSyntax ||
                             header && nested is MemberDeclarationSyntax or EnumMemberDeclarationSyntax or ParameterListSyntax))
                            continue;
                        Write(nested, expression);
                    }
                    else
                    {
                        var t = child.AsToken();
                        if (node is BaseMethodDeclarationSyntax && t.IsKind(SyntaxKind.SemicolonToken)) continue;
                        if (node is BaseTypeDeclarationSyntax && t.Kind() is SyntaxKind.OpenBraceToken or
                            SyntaxKind.CloseBraceToken or SyntaxKind.SemicolonToken) continue;
                        text.Append('|').Append(t.Text.Length).Append(':').Append(t.Text);
                        if (!t.IsKind(SyntaxKind.IdentifierToken)) continue;
                        names.Add(t.ValueText);
                        if (expression)
                        {
                            expressions.Add(t.ValueText);
                            expressions.Add(t.ValueText + "Attribute");
                        }
                    }
                }
            }
        }
    }
}
