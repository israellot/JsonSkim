using System.Collections;
using System.Collections.Immutable;

namespace JsonSlim.Generator;

public sealed partial class JsonSlimGenerator
{
    // Only values that affect the emitted C# cross the incremental boundary.
    // Symbols and diagnostic locations belong to the current compilation.
    private sealed record ParserPlan(string Name, string Header, PlanList<Root> Roots,
        PlanList<Reader> Readers);
    private sealed record Root(string Type, ReadValue Read);
    private abstract record Reader(string Type, bool IsReferenceType)
    {
        public bool HasOnDeserializing { get; init; }
        public bool HasOnDeserialized { get; init; }
    }
    private sealed record SequenceReader(string Type, string ListType, bool IsArray, ReadValue Element) : Reader(Type, true);
    private sealed record MapReader(string Type, string DictionaryType, ReadValue Value) : Reader(Type, true);
    private sealed record ObjectReader(string Type, bool IsReferenceType, CodeReference Constructor,
        PlanList<string> ParameterLocals, PlanList<BoundMember> Members) : Reader(Type, IsReferenceType);
    private sealed record BoundMember(string Name, bool Required, int? Parameter, ReadValue Read, Assignment? Setter);
    private sealed record Assignment(CodeReference Target, string? Receiver);
    private sealed record CodeReference(string Text, AccessorDeclaration? Accessor = null);
    private sealed record AccessorDeclaration(string Header, string Attribute, string Signature);

    private readonly record struct ReadValue(string Span, string Stream, string? ReaderType = null, string Suffix = "")
    {
        public ReadValue Wrap(string prefix, string suffix = "") =>
            new(prefix + Span, prefix + Stream, ReaderType, Suffix + suffix);
        public static ReadValue Scalar(string method) => new($"reader.{method}()", $"reader.ReadScalar().{method}()");
    }

    // ImmutableArray's default equality uses storage identity. Plans from two
    // compilations compare by element value, including the order used for reader IDs.
    private sealed class PlanList<T>(IEnumerable<T> items) : IReadOnlyList<T>, IEquatable<PlanList<T>>
    {
        private readonly ImmutableArray<T> values = items.ToImmutableArray();
        public int Count => values.Length;
        public T this[int index] => values[index];
        public bool Equals(PlanList<T>? other) => other != null && values.SequenceEqual(other.values);
        public override bool Equals(object? obj) => obj is PlanList<T> other && Equals(other);
        public override int GetHashCode()
        {
            int hash = 17;
            foreach (var item in values) hash = unchecked(hash * 31 + (item?.GetHashCode() ?? 0));
            return hash;
        }
        public ImmutableArray<T>.Enumerator GetEnumerator() => values.GetEnumerator();
        IEnumerator<T> IEnumerable<T>.GetEnumerator() => ((IEnumerable<T>)values).GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable<T>)this).GetEnumerator();
    }
}
