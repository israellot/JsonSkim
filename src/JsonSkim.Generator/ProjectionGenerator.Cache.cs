using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis;

namespace JsonSkim.Generator;

public sealed partial class ProjectionGenerator
{
    private sealed record CachedReader(Reader Reader, Binder.ChildSlot[] Children, Dependencies Dependencies);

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

    private sealed class BindingInputs
    {
        public SourceSurface Surface { get; }
        public Action<ITypeSymbol>? ContractBound { get; }
        public BindingSnapshot? Previous { get; }
        public HashSet<string> ChangedModels { get; } = new(StringComparer.Ordinal);
        public HashSet<string> ChangedNames { get; } = new(StringComparer.Ordinal);
        public bool Unchanged => Previous != null && ChangedModels.Count == 0 && ChangedNames.Count == 0;
        public CallBindings Calls { get; }

        public BindingInputs(SourceSurface surface, BindingSnapshot? previous, Action<ITypeSymbol>? contractBound)
        {
            Surface = surface;
            ContractBound = contractBound;
            if (previous != null && surface.Compare(previous.Surface, ChangedModels, ChangedNames)) Previous = previous;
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

    private sealed class BindingRun(BindingInputs inputs)
    {
        private Dictionary<string, CachedReader> used = new(StringComparer.Ordinal);
        public SourceSurface Surface => inputs.Surface;
        public Action<ITypeSymbol>? ContractBound => inputs.ContractBound;

        public bool TryGet(string type, out CachedReader reader)
        {
            if (used.TryGetValue(type, out reader!)) return true;
            if (inputs.Previous == null || !inputs.Previous.Readers.TryGetValue(type, out reader!) ||
                reader.Dependencies.Models.Overlaps(inputs.ChangedModels) || reader.Dependencies.Names.Overlaps(inputs.ChangedNames))
                return false;
            used.Add(type, reader);
            return true;
        }

        public void Save(string type, CachedReader reader) => used[type] = reader;

        public ParserPlan? ReusePlan(PlanList<string> callTypes)
        {
            if (!inputs.Unchanged || inputs.Previous!.Plan is not { } plan || !callTypes.Equals(inputs.Previous.CallTypes))
                return null;
            used = inputs.Previous.Readers;
            return plan;
        }

        public BindingSnapshot Finish(ParserPlan? plan, PlanList<string> callTypes) =>
            new(Surface, used, plan, callTypes, inputs.Calls);
    }

    private sealed class Dependencies
    {
        public HashSet<string> Models { get; } = new(StringComparer.Ordinal);
        public HashSet<string> Names { get; } = new(StringComparer.Ordinal);

        public void Observe(ITypeSymbol type, bool members, SourceSurface surface)
        {
            if (type is IArrayTypeSymbol array) Observe(array.ElementType, false, surface);
            if (type is not INamedTypeSymbol named) return;
            for (var current = named; current != null; current = current.BaseType)
            {
                surface.Include(current.Name, members, this);
                for (var outer = current.ContainingType; outer != null; outer = outer.ContainingType)
                    surface.Include(outer.Name, false, this);
            }
            if (named.ContainingType != null)
                foreach (var argument in named.ContainingType.TypeArguments) Observe(argument, false, surface);
            foreach (var argument in named.TypeArguments) Observe(argument, false, surface);
        }
    }
}
