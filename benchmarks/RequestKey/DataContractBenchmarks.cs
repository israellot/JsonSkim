using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using BenchmarkDotNet.Attributes;

namespace RequestKeyStudy;

[MemoryDiagnoser]
public class DataContractBenchmarks
{
    private static ReadOnlySpan<byte> Json => """{"status":503}"""u8;

    public struct Plain
    {
        [JsonPropertyName("status")] public int Status { get; set; }
    }

    [DataContract]
    public struct PublicMember
    {
        [DataMember(Name = "status")] public int Status { get; set; }
    }

    [DataContract]
    public struct PrivateMember
    {
        [DataMember(Name = "status")] private int status = 0;
        public PrivateMember() { }
        public readonly int Status => status;
    }

    [Benchmark(Baseline = true)] public int JsonPropertyName() => JsonSlimParser.Deserialize<Plain>(Json).Status;
    [Benchmark] public int PublicDataMember() => JsonSlimParser.Deserialize<PublicMember>(Json).Status;
    [Benchmark] public int PrivateDataMember() => JsonSlimParser.Deserialize<PrivateMember>(Json).Status;
}
