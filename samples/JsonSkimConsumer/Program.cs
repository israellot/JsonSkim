using JsonSkim;

var batch = LogContext.DeserializeBatch("""{"Day":"2024-02-29","Keys":[{"Status":503}],"Counts":{"OK":3}}"""u8)!;
if (batch.Day != new DateOnly(2024, 2, 29) || batch.Keys[0].Status != 503 || batch.Counts["ok"] != 3)
    throw new InvalidOperationException("Unexpected projection.");
Console.WriteLine("Decoded request batch.");

internal readonly record struct RequestKey(int Status);
internal sealed class Counts() : Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
internal sealed record Batch(DateOnly Day)
{
    public required RequestKey[] Keys { get; init; }
    public required Counts Counts { get; init; }
}

[JsonSkimSerializable(typeof(Batch))]
internal static partial class LogContext { }
