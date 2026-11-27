using System.Buffers;
using System.Text.Json;
using System.Text.Json.Serialization;
using BenchmarkDotNet.Attributes;
using IsraelLot.SimdJson;

[MemoryDiagnoser]
public class PropertyDispatchBenchmarks
{
    [Params("names_4", "names_8", "names_16", "names_32", "names_32_misses", "names_32_escaped")]
    public string Dataset { get; set; } = null!;
    private byte[] input = null!;
    private static readonly string[] Keys = [
        "CpuUserTicks", "CpuIdleTicks", "CpuSysTicks", "CpuWaitTicks",
        "NetRxBytes", "NetTxBytes", "DiskReadBytes", "DiskWriteBytes",
        "HttpRequests", "HttpFailures", "CacheHits", "CacheMisses",
        "LocalReads", "LocalWrites", "RemoteReads", "RemoteWrites",
        "QueueWait", "QueueDepth", "GcPause", "GcCount",
        "FileReads", "FileWrites", "DbQueries", "DbCommits",
        "OpenSockets", "OpenHandles", "ActiveUsers", "ActiveTasks",
        "PageFaults", "PageReads", "PeakBytes", "FreeBytes"];

    [GlobalSetup]
    public void SetUp()
    {
        var random = new Random(4217);
        string[] unknown = Keys.Select(k => k[..^1] + "X").ToArray();
        int width = Dataset switch { "names_4" => 4, "names_8" => 8, "names_16" => 16, _ => 32 };
        var buffer = new ArrayBufferWriter<byte>();
        using (var writer = new Utf8JsonWriter(buffer))
        {
            writer.WriteStartObject();
            writer.WriteStartArray("Rows");
            for (int row = 0; row < 512; row++)
            {
                writer.WriteStartObject();
                var fields = Keys.Take(Dataset == "names_32_misses" ? 2 : width).Concat(unknown).ToArray();
                random.Shuffle(fields);
                foreach (string key in fields)
                    writer.WriteNumber(key, random.Next());
                writer.WriteEndObject();
            }
            writer.WriteEndArray();
            writer.WriteEndObject();
        }
        input = buffer.WrittenSpan.ToArray();
        if (Dataset == "names_32_escaped")
            input = System.Text.Encoding.UTF8.GetBytes(System.Text.Encoding.UTF8.GetString(input).Replace("\"Cpu", "\"\\u0043pu", StringComparison.Ordinal));
        var actual = SimdJsonSourceGenerated();
        var expected = JsonSerializer.Deserialize(input, actual.GetType())!;
        if (JsonSerializer.Serialize(actual) != JsonSerializer.Serialize(expected))
            throw new InvalidOperationException("Projected values differ.");
    }

    [Benchmark]
    public object SimdJsonSourceGenerated() => Dataset switch
    {
        "names_4" => FieldContext.DeserializeSmallRows(input)!,
        "names_8" => FieldContext.DeserializeMediumRows(input)!,
        "names_16" => FieldContext.DeserializeLargeRows(input)!,
        _ => FieldContext.DeserializeWideRows(input)!
    };
}

[MemoryDiagnoser]
public class EarlyProjectionBenchmarks
{
    [Params("first", "last", "missing")]
    public string Position { get; set; } = null!;
    private byte[] input = null!;

    [GlobalSetup]
    public void SetUp()
    {
        byte[] payload = Datasets.Load("twitter");
        input = Position switch
        {
            "first" => [.. """{"Id":42,"Label":"ok","Payload":"""u8, .. payload, (byte)'}'],
            "last" => [.. """{"Payload":"""u8, .. payload, .. ""","Id":42,"Label":"ok"}"""u8],
            _ => [.. """{"Id":42,"Payload":"""u8, .. payload, (byte)'}']
        };
        var expected = JsonSerializer.Deserialize<ProjectedHeader>(input)!;
        foreach (var result in new[] { Strict(), First(), SystemTextJson() })
            if (result.Id != expected.Id || result.Label != expected.Label) throw new InvalidOperationException("Header mismatch.");
    }

    [Benchmark(Baseline = true)] public ProjectedHeader Strict() => FieldContext.DeserializeProjectedHeader(input)!;
    [Benchmark] public ProjectedHeader First() => FieldContext.ProjectFirstProjectedHeader(input)!;
    [Benchmark] public ProjectedHeader SystemTextJson() =>
        JsonSerializer.Deserialize(input, HeaderFrameworkContext.Default.ProjectedHeader)!;
}

[JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Metadata)]
[JsonSerializable(typeof(ProjectedHeader))]
internal partial class HeaderFrameworkContext : JsonSerializerContext { }

[SimdJsonSerializable(typeof(SmallRows))]
[SimdJsonSerializable(typeof(MediumRows))]
[SimdJsonSerializable(typeof(LargeRows))]
[SimdJsonSerializable(typeof(WideRows))]
[SimdJsonSerializable(typeof(ProjectedHeader), GenerateFirstMatch = true)]
internal static partial class FieldContext { }

public sealed class ProjectedHeader
{
    public long Id { get; set; }
    public string? Label { get; set; }
}
public sealed class SmallRows { public SmallFields[] Rows { get; set; } = []; }
public sealed class MediumRows { public MediumFields[] Rows { get; set; } = []; }
public sealed class LargeRows { public LargeFields[] Rows { get; set; } = []; }
public sealed class WideRows { public WideFields[] Rows { get; set; } = []; }

public class SmallFields
{
    public int CpuUserTicks { get; set; }
    public int CpuIdleTicks { get; set; }
    public int CpuSysTicks { get; set; }
    public int CpuWaitTicks { get; set; }
}

public class MediumFields : SmallFields
{
    public int NetRxBytes { get; set; }
    public int NetTxBytes { get; set; }
    public int DiskReadBytes { get; set; }
    public int DiskWriteBytes { get; set; }
}

public class LargeFields : MediumFields
{
    public int HttpRequests { get; set; }
    public int HttpFailures { get; set; }
    public int CacheHits { get; set; }
    public int CacheMisses { get; set; }
    public int LocalReads { get; set; }
    public int LocalWrites { get; set; }
    public int RemoteReads { get; set; }
    public int RemoteWrites { get; set; }
}

public class WideFields : LargeFields
{
    public int QueueWait { get; set; }
    public int QueueDepth { get; set; }
    public int GcPause { get; set; }
    public int GcCount { get; set; }
    public int FileReads { get; set; }
    public int FileWrites { get; set; }
    public int DbQueries { get; set; }
    public int DbCommits { get; set; }
    public int OpenSockets { get; set; }
    public int OpenHandles { get; set; }
    public int ActiveUsers { get; set; }
    public int ActiveTasks { get; set; }
    public int PageFaults { get; set; }
    public int PageReads { get; set; }
    public int PeakBytes { get; set; }
    public int FreeBytes { get; set; }
}
