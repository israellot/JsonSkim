using JsonSkim;
using JsonSkimConsumer;

[assembly: JsonSkimParserName("AuditParser")]

var json = """{"Day":"2024-02-29","Keys":[{"Status":503}],"Counts":{"OK":3}}"""u8;
var batch = AuditParser.Deserialize<Batch>(json)!;
if (batch.Day != new DateOnly(2024, 2, 29) || batch.Keys[0].Status != 503 || batch.Counts["ok"] != 3)
    throw new InvalidOperationException("Unexpected projection.");
using var document = new MemoryStream(json.ToArray());
var streamed = AuditParser.Deserialize<Batch>(document)!;
if (streamed.Keys[0] != batch.Keys[0] || streamed.Day != batch.Day || streamed.Counts["ok"] != 3)
    throw new InvalidOperationException("Unexpected stream projection.");
using var stream = new MemoryStream("""[{"Status":503}]"""u8.ToArray());
if (AuditParser.EnumerateArray<RequestKey>(stream).Single().Status != 503 ||
    AuditParser.Deserialize<RequestKey>("{}").Status != 0)
    throw new InvalidOperationException("Unexpected generic projection.");
Console.WriteLine("Decoded request batch.");

internal readonly record struct RequestKey(int Status);
internal sealed class Counts() : Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
internal sealed record Batch(DateOnly Day)
{
    public required RequestKey[] Keys { get; init; }
    public required Counts Counts { get; init; }
}
