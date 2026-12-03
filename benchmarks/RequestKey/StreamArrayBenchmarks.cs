using System.Text.Json;
using BenchmarkDotNet.Attributes;

namespace RequestKeyStudy;

[MemoryDiagnoser]
public class StreamArrayBenchmarks
{
    private MemoryStream input = null!;

    public static int[] ReadSizes => [64, 8192];

    [ParamsSource(nameof(ReadSizes))]
    public int ReadSize { get; set; }

    [GlobalSetup]
    public async Task Setup()
    {
        var corpus = new RequestCorpus();
        using var array = new MemoryStream();
        array.WriteByte((byte)'[');
        for (int i = 0; i < corpus.Records.Length; i++)
        {
            if (i != 0) array.WriteByte((byte)',');
            array.Write(corpus.Records[i]);
        }
        array.WriteByte((byte)']');
        input = new ChunkedStream(array.ToArray(), ReadSize);
        if (!JsonSlimParser.EnumerateArray<RequestKey>(input).SequenceEqual(corpus.Keys))
            throw new InvalidOperationException("JsonSlim stream projection disagrees with the seeded request keys.");

        input.Position = 0;
        int index = 0;
        await foreach (var key in FrameworkItems())
        {
            if (index >= corpus.Keys.Length || !key.Equals(corpus.Keys[index++]))
                throw new InvalidOperationException("System.Text.Json stream projection disagrees with the seeded request keys.");
        }
        if (index != corpus.Keys.Length)
            throw new InvalidOperationException("System.Text.Json returned the wrong number of request keys.");
    }

    private IAsyncEnumerable<RequestKey> FrameworkItems() =>
        JsonSerializer.DeserializeAsyncEnumerable(input, FrameworkContext.Default.RequestKey);

    [Benchmark]
    public long EnumerateArray()
    {
        input.Position = 0;
        long checksum = 0;
        foreach (var key in JsonSlimParser.EnumerateArray<RequestKey>(input))
            checksum += key.Status + key.ElapsedUs;
        return checksum;
    }

    [Benchmark(Baseline = true)]
    public async Task<long> SystemTextJson()
    {
        input.Position = 0;
        long checksum = 0;
        await foreach (var key in FrameworkItems())
            checksum += key.Status + key.ElapsedUs;
        return checksum;
    }

    [GlobalCleanup]
    public void Cleanup() => input?.Dispose();

    private sealed class ChunkedStream(byte[] bytes, int chunkSize) : MemoryStream(bytes)
    {
        public override int Read(byte[] buffer, int offset, int count) =>
            base.Read(buffer, offset, Math.Min(chunkSize, count));

        public override int Read(Span<byte> buffer) => base.Read(buffer[..Math.Min(chunkSize, buffer.Length)]);

        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) =>
            base.ReadAsync(buffer[..Math.Min(chunkSize, buffer.Length)], cancellationToken);

        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) =>
            base.ReadAsync(buffer, offset, Math.Min(chunkSize, count), cancellationToken);
    }
}
