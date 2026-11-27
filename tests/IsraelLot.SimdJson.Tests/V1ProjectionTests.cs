using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using JsonSkim;
using Xunit;

namespace IsraelLot.SimdJson.Tests;

public enum WireStatus : ushort { Ok = 200, Failure = 503 }
public readonly record struct ReadonlyKey([property: JsonPropertyName("code")] WireStatus Status, long Elapsed);
public sealed record RequestRecord([property: JsonPropertyName("id")] long Id, int Attempts = 3,
    WireStatus Status = WireStatus.Failure, decimal Cost = 0.25m);
public sealed class StatusCounts : Dictionary<string, int>
{
    internal StatusCounts() : base(StringComparer.OrdinalIgnoreCase) { }
    public int Label { get; set; } = 99;
    public new int this[string key] { get => -1; set => throw new InvalidOperationException(); }
}

public class RequestListBase<T> : List<T>
{
    public new void Add(T key) => throw new InvalidOperationException();
}
public sealed class RequestList : RequestListBase<ReadonlyKey> { }
public sealed record CollectionsEnvelope(StatusCounts Counts, RequestList Keys, int[][] Rows);

public class GenericInput<T> where T : struct
{
    public required string? Tag { get; init; }
    [JsonRequired] public int Priority { get; set; }
    public T Value { get; init; }
    public int Fallback { get; init; } = 41;
    [JsonIgnore] public int Ignore { get; init; } = 7;
}
public readonly record struct GenericKey<T>(T Value) where T : struct;

public sealed class MixedModel
{
    [JsonConstructor]
    public MixedModel(int id, string name = "unknown") { Id = id; Name = name; }
    [JsonPropertyName("key")] public int Id { get; }
    public string Name { get; }
    public required string? Note { get; init; }
    private int accumulator;
    public int Next { get => accumulator; set => accumulator = accumulator * 10 + value; }
}
public sealed class Initialized
{
    [SetsRequiredMembers] public Initialized() => Label = "from ctor";
    public required string Label { get; init; }
    [JsonInclude, JsonRequired] public int Code;
}
public sealed record ScalarValues(char Letter, DateOnly Day, TimeOnly Time, TimeSpan Duration, Half Small, Int128 Big, UInt128 Unsigned, byte[] Data);

[JsonSkimSerializable(typeof(ReadonlyKey[]))]
[JsonSkimSerializable(typeof(RequestRecord))]
[JsonSkimSerializable(typeof(CollectionsEnvelope))]
[JsonSkimSerializable(typeof(RequestList))]
[JsonSkimSerializable(typeof(StatusCounts))]
[JsonSkimSerializable(typeof(GenericInput<long>))]
[JsonSkimSerializable(typeof(GenericKey<int>))]
[JsonSkimSerializable(typeof(ReadonlyKey))]
[JsonSkimSerializable(typeof(MixedModel))]
[JsonSkimSerializable(typeof(Initialized))]
[JsonSkimSerializable(typeof(ScalarValues))]
[JsonSkimSerializable(typeof(WireStatus?))]
[JsonSkimSerializable(typeof(int[][]))]
[JsonSkimSerializable(typeof(byte[]))]
[JsonSkimSerializable(typeof(DateOnly))]
[JsonSkimSerializable(typeof(char))]
[JsonSkimSerializable(typeof(UInt128))]
internal static partial class V1Reader { }

[JsonSkimSerializable(typeof(GenericKey<GenericKey<int>>))]
internal static partial class NestedKeyReader { }

[JsonSerializable(typeof(ReadonlyKey[]))]
[JsonSerializable(typeof(RequestRecord))]
[JsonSerializable(typeof(ScalarValues))]
internal partial class V1Framework : JsonSerializerContext { }

public class V1ProjectionTests
{
    [Fact]
    public void ReadonlyRecordArrayMatchesFramework()
    {
        var json = """[{"unknown":[1,2],"Elapsed":81,"code":200,"c\u006fde":503},{"code":65000},{}]"""u8;
        Assert.Equal(JsonSerializer.Deserialize(json, V1Framework.Default.ReadonlyKeyArray), V1Reader.DeserializeReadonlyKeyArray(json));
        Assert.Null(V1Reader.DeserializeReadonlyKeyArray("null"u8));
        Assert.Empty(V1Reader.DeserializeReadonlyKeyArray("[]"u8)!);
        Assert.Equal(new[] { 1, 2 }, V1Reader.DeserializeInt32ArrayArray("[[1,2],[]]"u8)![0]);
        Assert.Equal(new byte[] { 0, 255 }, V1Reader.DeserializeByteArray("\"AP8=\""u8));
        Assert.Equal(19, V1Reader.DeserializeGenericKey("""{"Value":19}"""u8).Value);
        Assert.Equal(31, NestedKeyReader.DeserializeGenericKey("""{"Value":{"Value":31}}"""u8).Value.Value);
    }

    [Fact]
    public void ReadonlyRecordProjectionIntoStackStorageAllocatesZeroBytes()
    {
        var input = """{"code":503,"x":{"items":[1,2,3]},"Elapsed":81}"""u8;
        Span<ReadonlyKey> keys = stackalloc ReadonlyKey[32];
        keys[0] = V1Reader.DeserializeReadonlyKey(input);
        long start = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < keys.Length; i++) keys[i] = V1Reader.DeserializeReadonlyKey(input);
        long allocated = GC.GetAllocatedBytesForCurrentThread() - start;
        Assert.Equal(0, allocated);
        Assert.Equal(new ReadonlyKey(WireStatus.Failure, 81), keys[^1]);
    }

    [Fact]
    public void ConstructsExactCollectionTypesAndUsesBaseCollectionContract()
    {
        var json = """{"Counts":{"ok":1,"OK":2,"Label":3},"Keys":[{"code":200,"Elapsed":17}],"Rows":[[3]]}"""u8;
        var result = V1Reader.DeserializeCollectionsEnvelope(json)!;
        Dictionary<string, int> map = result.Counts;
        Assert.Equal(2, map.Count);
        Assert.Equal(2, map["ok"]);
        Assert.Equal(3, map["label"]);
        Assert.Equal(99, result.Counts.Label);
        Assert.Equal(new ReadonlyKey(WireStatus.Ok, 17), Assert.Single(result.Keys));
        Assert.Equal(3, result.Rows[0][0]);
        Assert.IsType<StatusCounts>(V1Reader.DeserializeStatusCounts("{}"u8));
        Assert.IsType<RequestList>(V1Reader.DeserializeRequestList("[]"u8));
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""{"id":9,"Attempts":4,"id":12}""")]
    public void PositionalRecordHonorsConstructorDefaultsAndJsonNames(string text)
    {
        var json = Encoding.UTF8.GetBytes(text);
        Assert.Equal(JsonSerializer.Deserialize(json, V1Framework.Default.RequestRecord), V1Reader.DeserializeRequestRecord(json));
    }

    [Fact]
    public void ConstructorAndSetterOrderAreIndependentOfJsonOrder()
    {
        var value = V1Reader.DeserializeMixedModel("""{"Next":1,"Note":"first","key":4,"Next":3,"Note":null}"""u8)!;
        Assert.Equal(4, value.Id);
        Assert.Equal("unknown", value.Name);
        Assert.Equal(13, value.Next);
        Assert.Null(value.Note);
        Assert.Throws<JsonException>(() => V1Reader.DeserializeMixedModel("""{"key":4}"""u8));
    }

    [Fact]
    public void RequiredPresenceIncludesNullAndInitDefaultsSurviveMissingInput()
    {
        var value = V1Reader.DeserializeGenericInput("""{"Tag":null,"Priority":0,"Value":9,"Ignore":2}"""u8)!;
        Assert.Null(value.Tag);
        Assert.Equal(9, value.Value);
        Assert.Equal(41, value.Fallback);
        Assert.Equal(7, value.Ignore);
        Assert.Throws<JsonException>(() => V1Reader.DeserializeGenericInput("""{"Tag":null,"Tag":"x"}"""u8));
        Assert.Throws<JsonException>(() => V1Reader.DeserializeGenericInput("""{"Priority":0}"""u8));
        Assert.Equal("from ctor", V1Reader.DeserializeInitialized("""{"Code":1}"""u8)!.Label);
        Assert.Throws<JsonException>(() => V1Reader.DeserializeInitialized("{}"u8));
    }

    [Fact]
    public void NumericEnumsDatesAndWideNumbersMatchFramework()
    {
        var json = """{"Letter":"\u0061","Day":"2024-02-29","Time":"01:02:03.0000004","Duration":"2.03:04:05","Small":1.5,"Big":-170141183460469231731687303715884105728,"Unsigned":340282366920938463463374607431768211455,"Data":"AAE="}"""u8;
        var expected = JsonSerializer.Deserialize(json, V1Framework.Default.ScalarValues)!;
        var actual = V1Reader.DeserializeScalarValues(json)!;
        Assert.Equal(expected.Data, actual.Data);
        Assert.Equal(expected with { Data = actual.Data }, actual);
        Assert.Null(V1Reader.DeserializeNullableWireStatus("null"u8));
        Assert.Equal(WireStatus.Failure, V1Reader.DeserializeNullableWireStatus("503"u8));
        Assert.Throws<JsonException>(() => V1Reader.DeserializeNullableWireStatus("65536"u8));
        Assert.Throws<JsonException>(() => V1Reader.DeserializeNullableWireStatus("\"Ok\""u8));
        Assert.Throws<JsonException>(() => V1Reader.DeserializeDateOnly("\"2024-02-30\""u8));
        Assert.Throws<JsonException>(() => V1Reader.DeserializeChar("\"ab\""u8));
        Assert.Throws<JsonException>(() => V1Reader.DeserializeUInt128("340282366920938463463374607431768211456"u8));
    }
}
