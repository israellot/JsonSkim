using System.Text;
using System.Text.Json;
using Xunit;

namespace JsonSkim.Tests;

public class ModelDeserializationTests
{
    [Fact]
    public void ReadonlyRecordArrayMatchesFramework()
    {
        var json = """[{"unknown":[1,2],"Elapsed":81,"code":200,"c\u006fde":503},{"code":65000},{}]"""u8;
        Assert.Equal(JsonSerializer.Deserialize(json, ModelJsonContext.Default.ReadonlyKeyArray), JsonSkimParser.Deserialize<ReadonlyKey[]>(json));
    }

    [Fact]
    public void NullRecordArrayReturnsNull()
    {
        Assert.Null(JsonSkimParser.Deserialize<ReadonlyKey[]>("null"u8));
    }

    [Fact]
    public void EmptyRecordArrayReturnsAnEmptyArray()
    {
        Assert.Empty(JsonSkimParser.Deserialize<ReadonlyKey[]>("[]"u8)!);
    }

    [Fact]
    public void JaggedArrayReadsNestedElements()
    {
        Assert.Equal(new[] { 1, 2 }, JsonSkimParser.Deserialize<int[][]>("[[1,2],[]]"u8)![0]);
    }

    [Fact]
    public void Base64StringDecodesToBytes()
    {
        Assert.Equal(new byte[] { 0, 255 }, JsonSkimParser.Deserialize<byte[]>("\"AP8=\""u8));
    }

    [Fact]
    public void ClosedGenericStructReadsItsValue()
    {
        Assert.Equal(19, JsonSkimParser.Deserialize<GenericKey<int>>("""{"Value":19}"""u8).Value);
    }

    [Fact]
    public void NestedGenericStructReadsItsInnerValue()
    {
        Assert.Equal(31, JsonSkimParser.Deserialize<GenericKey<GenericKey<int>>>("""{"Value":{"Value":31}}"""u8).Value.Value);
    }

    [Fact]
    public void ReadingReadonlyRecordsIntoStackStorageAllocatesZeroBytes()
    {
        var input = """{"code":503,"x":{"items":[1,2,3]},"Elapsed":81}"""u8;
        Span<ReadonlyKey> keys = stackalloc ReadonlyKey[32];
        keys[0] = JsonSkimParser.Deserialize<ReadonlyKey>(input);
        long start = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < keys.Length; i++) keys[i] = JsonSkimParser.Deserialize<ReadonlyKey>(input);
        long allocated = GC.GetAllocatedBytesForCurrentThread() - start;
        Assert.Equal(0, allocated);
        Assert.Equal(new ReadonlyKey(WireStatus.Failure, 81), keys[^1]);
    }

    [Fact]
    public void DerivedDictionaryUsesItsComparerAndBaseIndexer()
    {
        var result = JsonSkimParser.Deserialize<StatusCounts>("""{"ok":1,"OK":2,"Label":3}"""u8)!;
        Dictionary<string, int> map = result;
        Assert.Equal(2, map.Count);
        Assert.Equal(2, map["ok"]);
        Assert.Equal(3, map["label"]);
        Assert.Equal(99, result.Label);
    }

    [Fact]
    public void DerivedListPopulatesThroughBaseAdd()
    {
        var result = JsonSkimParser.Deserialize<RequestList>("""[{"code":200,"Elapsed":17}]"""u8)!;
        Assert.Equal(new ReadonlyKey(WireStatus.Ok, 17), Assert.Single(result));
    }

    [Fact]
    public void NestedCollectionsRetainTheirDeclaredTypes()
    {
        var result = JsonSkimParser.Deserialize<CollectionsEnvelope>("""{"Counts":{},"Keys":[],"Rows":[[3]]}"""u8)!;
        Assert.IsType<StatusCounts>(result.Counts);
        Assert.IsType<RequestList>(result.Keys);
        Assert.Equal(3, result.Rows[0][0]);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""{"id":9,"Attempts":4,"id":12}""")]
    public void PositionalRecordHonorsConstructorDefaultsAndJsonNames(string text)
    {
        var json = Encoding.UTF8.GetBytes(text);
        Assert.Equal(JsonSerializer.Deserialize(json, ModelJsonContext.Default.RequestRecord), JsonSkimParser.Deserialize<RequestRecord>(json));
    }

    [Fact]
    public void ConstructorAndSetterOrderAreIndependentOfJsonOrder()
    {
        var value = JsonSkimParser.Deserialize<MixedModel>("""{"Next":1,"Note":"first","key":4,"Next":3,"Note":null}"""u8)!;
        Assert.Equal(4, value.Id);
        Assert.Equal("unknown", value.Name);
        Assert.Equal(13, value.Next);
        Assert.Null(value.Note);
    }

    [Fact]
    public void MissingRequiredInitPropertyThrows()
    {
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<MixedModel>("""{"key":4}"""u8));
    }

    [Fact]
    public void ExplicitNullSatisfiesARequiredReferenceMember()
    {
        var value = JsonSkimParser.Deserialize<GenericInput<long>>("""{"Tag":null,"Priority":0,"Value":9}"""u8)!;
        Assert.Null(value.Tag);
        Assert.Equal(9, value.Value);
    }

    [Fact]
    public void AbsentInitOnlyMemberKeepsItsInitializer()
    {
        var value = JsonSkimParser.Deserialize<GenericInput<long>>("""{"Tag":"ok","Priority":1}"""u8)!;
        Assert.Equal(41, value.Fallback);
    }

    [Fact]
    public void IgnoredInitOnlyMemberKeepsItsInitializer()
    {
        var value = JsonSkimParser.Deserialize<GenericInput<long>>("""{"Tag":"ok","Priority":1,"Ignore":2}"""u8)!;
        Assert.Equal(7, value.Ignore);
    }

    [Fact]
    public void DuplicateKeysCannotSupplyAMissingRequiredField()
    {
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<GenericInput<long>>("""{"Tag":null,"Tag":"x"}"""u8));
    }

    [Fact]
    public void MissingRequiredPropertyThrows()
    {
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<GenericInput<long>>("""{"Priority":0}"""u8));
    }

    [Fact]
    public void ConstructorCanSupplyARequiredValue()
    {
        Assert.Equal("from ctor", JsonSkimParser.Deserialize<Initialized>("""{"Code":1}"""u8)!.Label);
    }

    [Fact]
    public void JsonRequiredFieldMustAppearEvenWithSetsRequiredMembers()
    {
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<Initialized>("{}"u8));
    }

    [Fact]
    public void ScalarRecordMatchesFramework()
    {
        var json = """{"Letter":"\u0061","Day":"2024-02-29","Time":"01:02:03.0000004","Duration":"2.03:04:05","Small":1.5,"Big":-170141183460469231731687303715884105728,"Unsigned":340282366920938463463374607431768211455,"Data":"AAE="}"""u8;
        var expected = JsonSerializer.Deserialize(json, ModelJsonContext.Default.ScalarValues)!;
        var actual = JsonSkimParser.Deserialize<ScalarValues>(json)!;
        Assert.Equal(expected.Data, actual.Data);
        Assert.Equal(expected with { Data = actual.Data }, actual);
    }

    [Fact]
    public void NullableEnumAcceptsNull()
    {
        Assert.Null(JsonSkimParser.Deserialize<WireStatus?>("null"u8));
    }

    [Fact]
    public void NumericEnumReadsItsUnderlyingValue()
    {
        Assert.Equal(WireStatus.Failure, JsonSkimParser.Deserialize<WireStatus?>("503"u8));
    }

    [Fact]
    public void EnumRejectsUnderlyingOverflow()
    {
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<WireStatus?>("65536"u8));
    }

    [Fact]
    public void NumericEnumRejectsStringName()
    {
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<WireStatus?>("\"Ok\""u8));
    }

    [Fact]
    public void InvalidCalendarDateThrows()
    {
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<DateOnly>("\"2024-02-30\""u8));
    }

    [Fact]
    public void CharRejectsMultipleCharacters()
    {
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<char>("\"ab\""u8));
    }

    [Fact]
    public void UInt128RejectsOverflow()
    {
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<UInt128>("340282366920938463463374607431768211456"u8));
    }
}
