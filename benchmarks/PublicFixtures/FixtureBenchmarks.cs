using System.Text.Json;
using BenchmarkDotNet.Attributes;

namespace PublicFixtureStudy;

[MemoryDiagnoser]
public class BestBuyBenchmarks
{
    public enum Workload { Decode, FilterAndSort }
    [ParamsAllValues] public Workload Task { get; set; }
    private byte[][] records = null!;
    private ProductKey[] output = null!;
    private const decimal PriceLimit = 15m;

    [GlobalSetup]
    public void Setup()
    {
        var file = Fixture.BestBuy.Load();
        var lines = new List<byte[]>();
        foreach (var range in file.AsSpan().Split((byte)'\n'))
        {
            var line = file.AsSpan(range);
            if (!line.Trim((byte)'\r').IsEmpty) lines.Add(line.ToArray());
        }
        records = lines.ToArray();
        output = new ProductKey[records.Length];
        var expected = records.Select(line =>
        {
            using var doc = JsonDocument.Parse(line);
            var row = doc.RootElement;
            return new ProductKey(row.GetProperty("sku").GetInt32(), row.GetProperty("salePrice").GetDecimal(),
                row.GetProperty("onSale").GetBoolean());
        }).ToArray();
        if (expected.Length != 78) throw new InvalidDataException("Unexpected Best Buy row count.");
        var expectedSorted = expected.Where(p => p.SalePrice < PriceLimit)
            .OrderBy(p => p.SalePrice).ThenBy(p => p.Sku).ToArray();
        foreach (var workload in Enum.GetValues<Workload>())
        {
            var target = workload == Workload.Decode ? expected : expectedSorted;
            Verify<Slim>(workload, target);
            Verify<Framework>(workload, target);
            Verify<Manual>(workload, target);
        }
        Console.WriteLine($"Best Buy: {file.Length} bytes, {records.Length} rows, {expectedSorted.Length} below price threshold.");
    }

    private void Verify<T>(Workload task, ProductKey[] expected) where T : struct, IDecoder
    {
        Array.Clear(output);
        int count = Run<T>(task);
        if (count != expected.Length || !output.AsSpan(0, count).SequenceEqual(expected))
            throw new InvalidDataException($"{typeof(T).Name} produced different product keys for {task}.");
    }

    private interface IDecoder { static abstract ProductKey Decode(ReadOnlySpan<byte> input); }
    private struct Slim : IDecoder { public static ProductKey Decode(ReadOnlySpan<byte> input) => JsonSlimParser.Deserialize<ProductKey>(input); }
    private struct Framework : IDecoder { public static ProductKey Decode(ReadOnlySpan<byte> input) => JsonSerializer.Deserialize(input, FrameworkContext.Default.ProductKey); }
    private struct Manual : IDecoder { public static ProductKey Decode(ReadOnlySpan<byte> input) => ManualDecoder.Product(input); }

    private int Run<T>(Workload task) where T : struct, IDecoder
    {
        if (task == Workload.Decode)
        {
            for (int i = 0; i < records.Length; i++) output[i] = T.Decode(records[i]);
            return records.Length;
        }
        int count = 0;
        foreach (var record in records)
        {
            var product = T.Decode(record);
            if (product.SalePrice < PriceLimit) output[count++] = product;
        }
        output.AsSpan(0, count).Sort(static (x, y) =>
        {
            int price = x.SalePrice.CompareTo(y.SalePrice);
            return price == 0 ? x.Sku.CompareTo(y.Sku) : price;
        });
        return count;
    }

    [Benchmark] public int JsonSlim() => Run<Slim>(Task);
    [Benchmark(Baseline = true)] public int SystemTextJson() => Run<Framework>(Task);
    [Benchmark] public int Utf8Reader() => Run<Manual>(Task);
}

[MemoryDiagnoser]
public class GitHubEventsBenchmarks
{
    private byte[] json = null!;

    [GlobalSetup]
    public void Setup()
    {
        json = Fixture.GitHub.Load();
        using var doc = JsonDocument.Parse(json);
        var expected = doc.RootElement.EnumerateArray().Select(e => new EventKey(e.GetProperty("type").GetString(),
            new(e.GetProperty("repo").GetProperty("name").GetString()), e.GetProperty("created_at").GetDateTimeOffset())).ToArray();
        foreach (var result in new[] { JsonSlim(), SystemTextJson(), Utf8Reader() })
            if (expected.Length != 30 || result == null || !expected.AsSpan().SequenceEqual(result) ||
                !result.Zip(expected).All(pair => pair.First.CreatedAt.EqualsExact(pair.Second.CreatedAt)))
                throw new InvalidDataException("GitHub event projection mismatch.");
    }

    [Benchmark] public EventKey[]? JsonSlim() => JsonSlimParser.Deserialize<EventKey[]>(json);
    [Benchmark(Baseline = true)] public EventKey[]? SystemTextJson() => JsonSerializer.Deserialize(json, FrameworkContext.Default.EventKeyArray);
    [Benchmark] public EventKey[]? Utf8Reader() => ManualDecoder.Events(json);
}

[MemoryDiagnoser]
public class UpdateCenterBenchmarks
{
    private byte[] json = null!;

    [GlobalSetup]
    public void Setup()
    {
        json = Fixture.UpdateCenter.Load();
        using var doc = JsonDocument.Parse(json);
        var expected = doc.RootElement.GetProperty("plugins").EnumerateObject().ToDictionary(p => p.Name,
            p => new PluginVersion(p.Value.GetProperty("version").GetString(), p.Value.GetProperty("requiredCore").GetString()));
        foreach (var result in new[] { JsonSlim(), SystemTextJson(), Utf8Reader() })
            if (expected.Count != 654 || result?.Plugins is not { } plugins || plugins.Count != expected.Count ||
                !expected.All(p => plugins.TryGetValue(p.Key, out var value) && value == p.Value))
                throw new InvalidDataException("Update-center plugin projection mismatch.");
    }

    [Benchmark] public UpdateCatalog? JsonSlim() => JsonSlimParser.Deserialize<UpdateCatalog>(json);
    [Benchmark(Baseline = true)] public UpdateCatalog? SystemTextJson() => JsonSerializer.Deserialize(json, FrameworkContext.Default.UpdateCatalog);
    [Benchmark] public UpdateCatalog? Utf8Reader() => ManualDecoder.Catalog(json);
}
