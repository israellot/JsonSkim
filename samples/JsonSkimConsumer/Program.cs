using System.Runtime.Serialization;
using JsonSkimConsumer;

var json = """{"Day":"2024-02-29","Keys":[{"Status":503}],"Counts":{"OK":3}}"""u8;
var batch = JsonSkimParser.Deserialize<Batch>(json)!;
if (batch.Day != new DateOnly(2024, 2, 29) || batch.Keys[0].Status != 503 || batch.Counts["ok"] != 3)
    throw new InvalidOperationException("Unexpected result.");
using var document = new MemoryStream(json.ToArray());
var streamed = JsonSkimParser.Deserialize<Batch>(document)!;
if (streamed.Keys[0] != batch.Keys[0] || streamed.Day != batch.Day || streamed.Counts["ok"] != 3)
    throw new InvalidOperationException("Unexpected stream result.");
using var stream = new MemoryStream("""[{"Status":503}]"""u8.ToArray());
if (JsonSkimParser.EnumerateArray<RequestKey>(stream).Single().Status != 503 ||
    JsonSkimParser.Deserialize<RequestKey>("{}").Status != 0)
    throw new InvalidOperationException("Unexpected generic result.");
var counter = JsonSkimParser.Deserialize<Counter<long>>("""{"Count":2,"value":503}"""u8)!;
if (counter.Value != 503 || counter.Count != 2)
    throw new InvalidOperationException("Unexpected DataContract result.");
Console.WriteLine("Decoded request batch.");

internal readonly record struct RequestKey(int Status);
internal sealed class Counts() : Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
internal sealed record Batch(DateOnly Day)
{
    public required RequestKey[] Keys { get; init; }
    public required Counts Counts { get; init; }
}

[DataContract]
internal sealed class Counter<T>
{
    [DataMember(Name = "value", IsRequired = true)] private T? stored = default;
    [DataMember] public int Count { get; private set; }
    public T? Value => stored;
}
