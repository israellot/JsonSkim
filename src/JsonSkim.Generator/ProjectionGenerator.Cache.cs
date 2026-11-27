using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace JsonSkim.Generator;

// Binding a reader queries the semantic model, which is costly to repeat for every
// model on each edit. The generator keeps the result of its last completed run and
// binds again only the readers that an edit can have affected.
//
// A run has four steps:
//   1. BindingCache.Inspect collects a fingerprint of every declaration in the
//      compilation and compares them with the previous run. See SourceSurface.
//   2. BindingRun.ReusePlan returns the previous plan, and nothing is bound, if no
//      declaration changed, the calls request the same types and that plan had no errors.
//   3. Otherwise the binder asks BindingRun.TryGet for each reader. A reader is reused
//      unless a name it depends on changed.
//   4. BindingCache.Complete keeps the readers this run used for the next one.
//
// Method bodies are not part of a fingerprint, so editing one invalidates no reader.
public sealed partial class ProjectionGenerator
{
    // A bound reader, the child readers it links to, and the names that invalidate it.
    private sealed record CachedReader(Reader Reader, Binder.ChildSlot[] Children, Dependencies Dependencies);

    // Everything one completed run leaves for the next.
    private sealed record BindingSnapshot(SourceSurface Surface, Dictionary<string, CachedReader> Readers,
        ParserPlan? Plan, PlanList<string> CallTypes, CallBindings Calls);

    // Driver forks may run concurrently. They can share an immutable predecessor;
    // only a completed run replaces the one snapshot kept by this driver.
    private sealed class BindingCache(Action<ITypeSymbol>? contractBound)
    {
        private readonly ConditionalWeakTable<SyntaxTree, FileSurface> files = new();
        private BindingSnapshot? previous;

        public BindingInputs Inspect(Compilation compilation, string? rootNamespace, CancellationToken token) =>
            new(new SourceSurface(compilation, rootNamespace, files, token), Volatile.Read(ref previous), contractBound);

        public void Complete(BindingRun run, ParserPlan? plan, PlanList<string> callTypes, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            Interlocked.Exchange(ref previous, run.Finish(plan, callTypes));
        }
    }

    // The current declarations and what changed in them since the previous run.
    private sealed class BindingInputs
    {
        public SourceSurface Surface { get; }
        public Action<ITypeSymbol>? ContractBound { get; }

        // Null when nothing from the previous run can be reused.
        public BindingSnapshot? Previous { get; }

        // Names whose members changed, and names that may now resolve differently.
        public HashSet<string> ChangedModels { get; } = new(StringComparer.Ordinal);
        public HashSet<string> ChangedLookups { get; } = new(StringComparer.Ordinal);

        public bool Unchanged => Previous != null && ChangedModels.Count == 0 && ChangedLookups.Count == 0;
        public CallBindings Calls { get; }

        public BindingInputs(SourceSurface surface, BindingSnapshot? previous, Action<ITypeSymbol>? contractBound)
        {
            Surface = surface;
            ContractBound = contractBound;
            if (previous != null && surface.TryDiff(previous.Surface, ChangedModels, ChangedLookups)) Previous = previous;
            Calls = Unchanged ? Previous!.Calls : new CallBindings();
        }
    }

    // Within one declaration version a call in an unchanged tree has the same
    // semantic context. A new tree must recheck local aliases, receiver shadowing
    // and overload resolution even if its declarations are equivalent.
    private sealed class CallBindings
    {
        private readonly ConditionalWeakTable<SyntaxTree, ConcurrentDictionary<int, string?>> byTree = new();

        public CallSite? Discover(GenericNameSyntax node, ParserProject project, CancellationToken token)
        {
            var calls = byTree.GetOrCreateValue(node.SyntaxTree);
            if (!calls.TryGetValue(node.SpanStart, out string? type))
            {
                type = DiscoverCall(node, project.Facade, token)?.Type;
                calls.TryAdd(node.SpanStart, type);
            }
            return type == null ? null : new CallSite(type, node.TypeArgumentList.Arguments[0].GetLocation());
        }
    }

    // The readers one run reused or bound. They become the next snapshot.
    private sealed class BindingRun(BindingInputs inputs)
    {
        private Dictionary<string, CachedReader> used = new(StringComparer.Ordinal);
        public SourceSurface Surface => inputs.Surface;
        public Action<ITypeSymbol>? ContractBound => inputs.ContractBound;

        public bool TryGet(string type, out CachedReader reader)
        {
            if (used.TryGetValue(type, out reader!)) return true;
            if (inputs.Previous == null || !inputs.Previous.Readers.TryGetValue(type, out reader!)) return false;
            if (reader.Dependencies.Models.Overlaps(inputs.ChangedModels) ||
                reader.Dependencies.Lookups.Overlaps(inputs.ChangedLookups))
                return false;
            used.Add(type, reader);
            return true;
        }

        public void Save(string type, CachedReader reader) => used[type] = reader;

        public ParserPlan? ReusePlan(PlanList<string> callTypes)
        {
            if (!inputs.Unchanged || inputs.Previous!.Plan is not { } plan || !callTypes.Equals(inputs.Previous.CallTypes))
                return null;
            // No reader is requested when the plan is reused, so carry all of them forward.
            used = inputs.Previous.Readers;
            return plan;
        }

        public BindingSnapshot Finish(ParserPlan? plan, PlanList<string> callTypes) =>
            new(Surface, used, plan, callTypes, inputs.Calls);
    }

    // The simple names a reader was bound against. A change to one of them invalidates the reader.
    private sealed class Dependencies
    {
        // Models holds the names whose members the reader depends on.
        // Lookups holds the names it only needs to resolve the same way.
        public HashSet<string> Models { get; } = new(StringComparer.Ordinal);
        public HashSet<string> Lookups { get; } = new(StringComparer.Ordinal);

        public void Observe(ITypeSymbol type, bool members, SourceSurface surface)
        {
            if (type is IArrayTypeSymbol array) Observe(array.ElementType, members: false, surface);
            if (type is not INamedTypeSymbol named) return;
            for (var current = named; current != null; current = current.BaseType)
            {
                surface.Include(current.Name, members, this);
                for (var outer = current.ContainingType; outer != null; outer = outer.ContainingType)
                    surface.Include(outer.Name, members: false, this);
            }
            if (named.ContainingType != null)
                foreach (var argument in named.ContainingType.TypeArguments) Observe(argument, members: false, surface);
            foreach (var argument in named.TypeArguments) Observe(argument, members: false, surface);
        }
    }

    private sealed partial class Binder
    {
        // Both are set only while a reader is being bound, not while one is reused.
        private List<ChildSlot>? recording;
        private Dependencies? dependencies;

        private Reader GetReader(ITypeSymbol type)
        {
            string name = TypeName(type);
            if (run.TryGet(name, out var cached))
            {
                // A reused reader is not walked again, so register its children here for this run to emit.
                foreach (var child in cached.Children)
                {
                    var (target, owner) = child.Resolve(type, framework);
                    RegisterReader(target, owner);
                }
                return cached.Reader;
            }

            recording = new List<ChildSlot>();
            dependencies = new Dependencies();
            run.Surface.IncludeGlobalImports(dependencies);
            dependencies.Observe(type, members: true, run.Surface);
            run.ContractBound?.Invoke(type);
            int errorsBefore = invalidNameCount;
            var reader = BindReader(type);
            // A reader with an invalid name is not kept, so the next run binds it and reports the name again.
            if (invalidNameCount == errorsBefore)
                run.Save(name, new CachedReader(reader, recording.ToArray(), dependencies));
            recording = null;
            dependencies = null;
            return reader;
        }

        // A cached edge stores how to obtain the child from the current parent.
        // This keeps symbols and syntax locations out of reusable reader plans.
        // Member is null for the element of an array or collection. BaseDepth counts
        // the base classes between the parent and the type that declares the member.
        internal readonly record struct ChildSlot(int BaseDepth, string? Member)
        {
            public static ChildSlot From(ITypeSymbol parent, ISymbol owner)
            {
                if (owner is not (IPropertySymbol or IFieldSymbol)) return default;
                var declaring = (INamedTypeSymbol)parent;
                int depth = 0;
                while (!SymbolEqualityComparer.Default.Equals(declaring, owner.ContainingType))
                {
                    declaring = declaring.BaseType!;
                    depth++;
                }
                return new ChildSlot(depth, owner.Name);
            }

            public (ITypeSymbol Type, ISymbol Owner) Resolve(ITypeSymbol parent, FrameworkTypes framework)
            {
                if (Member == null)
                {
                    if (parent is IArrayTypeSymbol array) return (Unwrap(array.ElementType), array.ElementType);
                    var collection = framework.CollectionBase(parent)!;
                    var element = collection.TypeArguments.Last();
                    return (Unwrap(element), collection.Arity == 1 ? element : collection);
                }
                var declaring = (INamedTypeSymbol)parent;
                for (int i = 0; i < BaseDepth; i++) declaring = declaring.BaseType!;
                var member = declaring.GetMembers(Member).First(m => m is IFieldSymbol or IPropertySymbol { IsIndexer: false });
                return (Unwrap(member is IFieldSymbol f ? f.Type : ((IPropertySymbol)member).Type), member);
            }

            private static ITypeSymbol Unwrap(ITypeSymbol type) =>
                type is INamedTypeSymbol n && n.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T
                    ? n.TypeArguments[0] : type;
        }
    }
}
