using System.Text.Json;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using RequestKeyStudy;

if (args is ["--verify"])
{
    foreach (var workload in Enum.GetValues<RequestKeyBenchmarks.Workload>())
        new RequestKeyBenchmarks { Task = workload }.Setup();
    foreach (int size in StreamArrayBenchmarks.ReadSizes)
    {
        var stream = new StreamArrayBenchmarks { ReadSize = size };
        try
        {
            await stream.Setup();
            if (stream.EnumerateArray() != await stream.SystemTextJson())
                throw new InvalidOperationException("Stream benchmark checksums disagree.");
        }
        finally { stream.Cleanup(); }
    }
}
else if (args is ["--datacontract", .. var contractOptions])
    BenchmarkSwitcher.FromTypes([typeof(DataContractBenchmarks)]).Run(contractOptions);
else if (args is ["--stream", .. var options])
    BenchmarkSwitcher.FromTypes([typeof(StreamArrayBenchmarks)]).Run(options);
else
    BenchmarkSwitcher.FromTypes([typeof(RequestKeyBenchmarks)]).Run(args);

namespace RequestKeyStudy
{
    [MemoryDiagnoser]
    public class RequestKeyBenchmarks
    {
        private RequestCorpus corpus = null!;
        private readonly RequestKey[] failures = new RequestKey[RequestCorpus.Count];
        public enum Workload { Decode, FilterAndSort }
        [ParamsAllValues] public Workload Task { get; set; }

        [GlobalSetup]
        public void Setup()
        {
            corpus = new RequestCorpus();
            Verify<Slim>();
            Verify<HandWritten>();
            Verify<Framework>();
            Verify<CheckedUnicode<HandWritten>>();
            Verify<CheckedUnicode<Framework>>();
            VerifyUnicode<Slim>();
            VerifyUnicode<CheckedUnicode<HandWritten>>();
            VerifyUnicode<CheckedUnicode<Framework>>();
            // Warm the exact loop before measuring managed bytes across the entire batch.
            Run<Slim>();
            long before = GC.GetAllocatedBytesForCurrentThread();
            Run<Slim>();
            long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
            if (bytes != 0) throw new InvalidOperationException($"JsonSlim allocated {bytes} bytes on the warmed batch.");
        }

        private void Verify<T>() where T : struct, IRequestDecoder
        {
            for (int i = 0; i < corpus.Records.Length; i++)
            {
                RequestKey actual = T.Decode(corpus.Records[i]);
                if (actual.Status != corpus.Keys[i].Status || actual.ElapsedUs != corpus.Keys[i].ElapsedUs)
                    throw new InvalidOperationException($"{typeof(T)} disagrees with the corpus at record {i}.");
            }
            var expected = corpus.Keys.Where(k => k.Status >= 500).OrderBy(k => k.ElapsedUs).ToArray();
            int count = FilterAndSort<T>();
            if (count != expected.Length || !failures.AsSpan(0, count).SequenceEqual(expected))
                throw new InvalidOperationException($"{typeof(T)} filter and sort mismatch.");

            var duplicate = T.Decode("""{"Status":200,"x":{"ElapsedUs":99},"\u0053tatus":504} """u8);
            if (duplicate.Status != 504 || duplicate.ElapsedUs != 0) throw new InvalidOperationException("Key matching mismatch.");
            ExpectRejected<T>("""{"Status":200,"x":[1,]}"""u8);
            ExpectRejected<T>("{} {}"u8);
        }

        private static void VerifyUnicode<T>() where T : struct, IRequestDecoder
        {
            ExpectRejected<T>([.. "{\"x\":{\"bad\":\""u8, 0xff, 0x22, 0x7d, 0x7d]);
            ExpectRejected<T>("""{"x":{"bad":"\uD800"}}"""u8);
            T.Decode("""{"x":["\\uD800","\uD83D\uDE00"]}"""u8);
        }

        private static void ExpectRejected<T>(ReadOnlySpan<byte> json) where T : struct, IRequestDecoder
        {
            try { T.Decode(json); }
            catch (Exception e) when (e is JsonException or InvalidOperationException) { return; }
            throw new InvalidOperationException($"{typeof(T)} accepted a malformed record.");
        }

        private long Run<T>() where T : struct, IRequestDecoder
        {
            if (Task == Workload.FilterAndSort)
            {
                int count = FilterAndSort<T>();
                return count == 0 ? 0 : failures[count / 2].ElapsedUs;
            }
            long checksum = 0;
            foreach (var json in corpus.Records)
            {
                var key = T.Decode(json);
                checksum += key.Status + key.ElapsedUs;
            }
            return checksum;
        }

        private int FilterAndSort<T>() where T : struct, IRequestDecoder
        {
            int count = 0;
            foreach (var json in corpus.Records)
            {
                var key = T.Decode(json);
                if (key.Status >= 500) failures[count++] = key;
            }
            failures.AsSpan(0, count).Sort(static (a, b) => a.ElapsedUs.CompareTo(b.ElapsedUs));
            return count;
        }

        [Benchmark] public long JsonSlim() => Run<Slim>();
        [Benchmark(Baseline = true)] public long SystemTextJson() => Run<Framework>();
        [Benchmark] public long Utf8Reader() => Run<HandWritten>();
        [Benchmark] public long SystemTextJsonChecked() => Run<CheckedUnicode<Framework>>();
        [Benchmark] public long Utf8ReaderChecked() => Run<CheckedUnicode<HandWritten>>();
    }
}
