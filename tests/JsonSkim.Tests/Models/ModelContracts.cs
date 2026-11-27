using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace JsonSkim.Tests;

public enum WireStatus : ushort { Ok = 200, Failure = 503 }
public readonly record struct ReadonlyKey([property: JsonPropertyName("code")] WireStatus Status, long Elapsed);
public sealed record RequestRecord([property: JsonPropertyName("id")] long Id, int Attempts = 3,
    WireStatus Status = WireStatus.Failure, decimal Cost = 0.25m);
public sealed class StatusCounts : Dictionary<string, int>
{
    internal StatusCounts() : base(StringComparer.OrdinalIgnoreCase) { }
    public int Label { get; set; } = 99;
    public new int this[string key] { get => -1; set => throw new InvalidOperationException(); }
}

public class RequestListBase<T> : List<T>
{
    public new void Add(T key) => throw new InvalidOperationException();
}
public sealed class RequestList : RequestListBase<ReadonlyKey> { }
public sealed record CollectionsEnvelope(StatusCounts Counts, RequestList Keys, int[][] Rows);

public class GenericInput<T> where T : struct
{
    public required string? Tag { get; init; }
    [JsonRequired] public int Priority { get; set; }
    public T Value { get; init; }
    public int Fallback { get; init; } = 41;
    [JsonIgnore] public int Ignore { get; init; } = 7;
}
public readonly record struct GenericKey<T>(T Value) where T : struct;

public sealed class MixedModel
{
    [JsonConstructor]
    public MixedModel(int id, string name = "unknown") { Id = id; Name = name; }
    [JsonPropertyName("key")] public int Id { get; }
    public string Name { get; }
    public required string? Note { get; init; }
    private int accumulator;
    public int Next { get => accumulator; set => accumulator = accumulator * 10 + value; }
}
public sealed class Initialized
{
    [SetsRequiredMembers] public Initialized() => Label = "from ctor";
    public required string Label { get; init; }
    [JsonInclude, JsonRequired] public int Code;
}
public sealed record ScalarValues(char Letter, DateOnly Day, TimeOnly Time, TimeSpan Duration, Half Small, Int128 Big, UInt128 Unsigned, byte[] Data);

[JsonSerializable(typeof(ReadonlyKey[]))]
[JsonSerializable(typeof(RequestRecord))]
[JsonSerializable(typeof(ScalarValues))]
internal partial class ModelJsonContext : JsonSerializerContext { }
