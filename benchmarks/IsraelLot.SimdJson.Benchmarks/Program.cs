using System.Text.Json;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using IsraelLot.SimdJson;

if (args is ["--list-library-projection-candidates"])
{
    foreach (var candidate in JsonLibraryProjectionBenchmarks.CandidateCases)
        Console.WriteLine(candidate);
    return;
}

if (args is ["--verify-library-projection", var which])
{
    new JsonLibraryProjectionBenchmarks { Case = which }.SetUp();
    Console.WriteLine($"Verified {which}.");
    return;
}
BenchmarkSwitcher.FromAssembly(typeof(DomBenchmarks).Assembly).Run(args);

[MemoryDiagnoser]
public class DomBenchmarks
{
    [Params("orders", "twitter", "citm_catalog", "canada")]
    public string Dataset { get; set; } = null!;
    private byte[] _utf8 = null!;

    [GlobalSetup]
    public void Load() => _utf8 = Datasets.Load(Dataset);

    // JsonDocument borrows the input and defers scalar conversions. Both methods finish
    // their parse and return the root kind without requesting any managed strings.
    [Benchmark(Baseline = true)]
    public JsonValueKind SystemTextJson()
    {
        using var doc = JsonDocument.Parse(_utf8);
        return doc.RootElement.ValueKind;
    }

    [Benchmark]
    public JsonValueKind SimdJson() => SimdJsonDocument.Parse(_utf8).Root.ValueKind;
}

[MemoryDiagnoser]
public class TraversalBenchmarks
{
    private byte[] _utf8 = null!;
    [Params(2, 1000)]
    public int OrderCount { get; set; }

    [GlobalSetup]
    public void Load()
    {
        _utf8 = JsonSerializer.SerializeToUtf8Bytes(new
        {
            orders = Enumerable.Range(1, OrderCount).Select(i => new { id = i, description = $"order {i}" })
        });
        if (SimdJson() != (long)OrderCount * (OrderCount + 1) / 2 || SimdJson() != SystemTextJson())
            throw new InvalidOperationException("Traversal checksum mismatch.");
    }

    [Benchmark(Baseline = true)]
    public long SystemTextJson()
    {
        using var doc = JsonDocument.Parse(_utf8);
        long sum = 0;
        foreach (var order in doc.RootElement.GetProperty("orders"u8).EnumerateArray())
            sum += order.GetProperty("id"u8).GetInt64();
        return sum;
    }

    [Benchmark]
    public long SimdJson()
    {
        var doc = SimdJsonDocument.Parse(_utf8);
        long sum = 0;
        foreach (var order in doc.Root.GetProperty("orders"u8).EnumerateArray())
            sum += order.GetProperty("id"u8).GetInt64();
        return sum;
    }
}

[MemoryDiagnoser]
public class ScannerBenchmarks
{
    [Params("twitter", "citm_catalog", "canada")]
    public string Dataset { get; set; } = null!;
    private byte[] _utf8 = null!;

    [GlobalSetup]
    public void Load() => _utf8 = Datasets.Load(Dataset);
    [Benchmark(Baseline = true)]
    public int Scalar() => Scan(ScannerBackend.Scalar);
    [Benchmark]
    public int Dispatched() => Scan(StructuralIndex.ActiveBackend);

    private int Scan(ScannerBackend backend)
    {
        Span<int> initial = stackalloc int[StructuralIndex.StackCapacity];
        var offsets = new ScratchBuffer<int>(initial);
        try
        {
            StructuralIndex.Build(_utf8, ref offsets, backend);
            return offsets.WrittenSpan.Length;
        }
        finally
        {
            offsets.Dispose();
        }
    }
}

internal static class Datasets
{
    public static byte[] Load(string name)
    {
        if (name == "orders") return """{"orders":[{"id":42},{"id":93}]}"""u8.ToArray();
        var root = new DirectoryInfo(Environment.CurrentDirectory);
        while (root != null && !File.Exists(Path.Combine(root.FullName, "SimdJson.slnx")))
            root = root.Parent;
        if (root == null) throw new DirectoryNotFoundException("Run the benchmark inside the simdjson checkout.");
        var path = Path.Combine(root.FullName, "artifacts", "reference", "fixtures", "jsonexamples", name + ".json");
        if (!File.Exists(path)) throw new FileNotFoundException("Run tools/reference/verify.py to fetch the corpus.", path);
        return File.ReadAllBytes(path);
    }
}
