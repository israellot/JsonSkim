using System.Buffers;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using BenchmarkDotNet.Attributes;
using IsraelLot.SimdJson;

[MemoryDiagnoser]
public class LargeBatchProjectionBenchmarks
{
    private const int RequestCount = 32_768;
    private const long FirstId = 17_000_000_000L;
    private static readonly string[] Services = ["checkout", "catalog", "fulfillment", "returns", "inventory"];
    private static readonly string[] Zones = ["west", "central", "east"];
    private static readonly string[] Components = ["gateway", "cache", "database", "queue"];
    private ReadOnlyMemory<byte> _json;

    [GlobalSetup]
    public void SetUp()
    {
        _json = CreateBatch();
        if (_json.Length is < 20_000_000 or > 50_000_000)
            throw new InvalidOperationException($"Unexpected batch size {_json.Length:N0} bytes.");
        Console.WriteLine($"Batch fixture: {RequestCount} requests, {_json.Length} UTF-8 bytes.");
        Verify(SystemTextJsonSourceGenerated());
        Verify(SystemTextJsonReflection());
        Verify(SimdJsonSourceGenerated());
    }

    [Benchmark(Baseline = true)]
    public RequestBatch SystemTextJsonSourceGenerated() =>
        JsonSerializer.Deserialize(_json.Span, BatchFrameworkContext.Default.RequestBatch)!;

    [Benchmark]
    public RequestBatch SystemTextJsonReflection() => JsonSerializer.Deserialize<RequestBatch>(_json.Span)!;

    [Benchmark]
    public RequestBatch SimdJsonSourceGenerated() => BatchFastContext.DeserializeRequestBatch(_json.Span)!;

    // Compact request telemetry. Each request, response, and span carries its own
    // ID, and each sample array starts at a different value. No skipped container
    // of 128 bytes or more can repeat byte-for-byte across records.
    internal static ReadOnlyMemory<byte> CreateBatch()
    {
        var buffer = new ArrayBufferWriter<byte>(32_000_000);
        using (var writer = new Utf8JsonWriter(buffer))
        {
            writer.WriteStartObject();
            writer.WriteString("format", "request-batch-v1");
            writer.WriteStartArray("requests");
            for (int i = 0; i < RequestCount; i++) WriteRequest(writer, i);
            writer.WriteEndArray();
            writer.WriteEndObject();
        }
        return buffer.WrittenMemory;
    }

    private static void WriteRequest(Utf8JsonWriter writer, int i)
    {
        long id = FirstId + i;
        string service = Services[i % Services.Length];
        string trace = id.ToString("x16", CultureInfo.InvariantCulture);
        writer.WriteStartObject();
        writer.WriteNumber("id", id);
        writer.WriteStartObject("request");
        writer.WriteString("trace", trace);
        writer.WriteString("method", (i & 3) == 0 ? "POST" : "GET");
        writer.WriteString("path", $"/v1/{service}/requests/{trace}");
        writer.WriteStartObject("headers");
        writer.WriteString("accept", "application/json");
        writer.WriteString("user-agent", "telemetry-client/2");
        writer.WriteString("x-request-id", trace);
        writer.WriteEndObject();
        writer.WriteEndObject();

        writer.WriteStartObject("routing");
        writer.WriteString("zone", Zones[i % Zones.Length]);
        writer.WriteString("service", service);
        writer.WriteNumber("worker", i % 89);
        writer.WriteNumber("elapsedMs", ((i * 37) % 12001) / 8.0);
        writer.WriteEndObject();

        writer.WriteStartArray("spans");
        for (int j = 0; j < 2 + i % 4; j++)
        {
            writer.WriteStartObject();
            writer.WriteNumber("id", id * 8 + j);
            writer.WriteString("component", Components[(i + j) % Components.Length]);
            writer.WriteNumber("durationUs", (i * 71 + j * 313) % 2207);
            writer.WriteBoolean("asynchronous", ((i + j) & 1) != 0);
            writer.WriteEndObject();
        }
        writer.WriteEndArray();

        writer.WriteStartObject("response");
        writer.WriteString("trace", trace);
        writer.WriteNumber("bodyBytes", 220 + (i * 211) % 130_007);
        writer.WriteString("diagnostic", $"worker completed request {trace} for \"{service}\"; details retained in span log");
        writer.WriteStartArray("samples");
        for (int j = 0; j < 8 + i % 9; j++)
            writer.WriteNumberValue((i * 64 + j) / 16.0);
        writer.WriteEndArray();
        writer.WriteEndObject();
        writer.WriteNumber("status", i % 101 == 0 ? 503 : 200);
        writer.WriteEndObject();
    }

    internal static void Verify(RequestBatch result)
    {
        if (result.Requests.Length != RequestCount)
            throw new InvalidOperationException("Projected batch length differs.");
        for (int i = 0; i < RequestCount; i++)
        {
            var record = result.Requests[i];
            if (record.Id != FirstId + i || record.Status != (i % 101 == 0 ? 503 : 200) ||
                record.Routing.Service != Services[i % Services.Length] ||
                record.Routing.ElapsedMs != ((i * 37) % 12001) / 8.0)
                throw new InvalidOperationException($"Projected request at index {i} differs.");
        }
    }
}

[JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Metadata)]
[JsonSerializable(typeof(RequestBatch))]
internal partial class BatchFrameworkContext : JsonSerializerContext { }

[SimdJsonSerializable(typeof(RequestBatch))]
internal static partial class BatchFastContext { }
