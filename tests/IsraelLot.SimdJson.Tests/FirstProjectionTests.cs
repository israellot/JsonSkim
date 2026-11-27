using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xunit;

namespace IsraelLot.SimdJson.Tests;

public class FirstProjectionTests
{
    [Fact]
    public void EarlyProjectionStopsAtLastNeededLeafIncludingInsideAnObject()
    {
        byte[] data = [.. """{"ignored":[1,2],"Id":3,"Id":4,"Detail":{"Label":"yes","unread":"""u8, 0xff];
        var projected = FirstContext.ProjectFirstFirstRecord(data)!;
        Assert.Equal(3, projected.Id);
        Assert.Equal("yes", projected.Detail!.Label);
        Assert.Throws<JsonException>(() => FirstContext.DeserializeFirstRecord(data));
    }

    [Fact]
    public void FieldsMayBeAbsentNullOrOutOfOrder()
    {
        var missing = FirstContext.ProjectFirstFirstRecord("""{"Detail":{"Label":"first","Label":"last"}}"""u8)!;
        Assert.Equal(-1, missing.Id);
        Assert.Equal("first", missing.Detail!.Label);
        var nullable = FirstContext.ProjectFirstFirstRecord("""{"Detail":null,"Id":7,"ignored":"""u8)!;
        Assert.Null(nullable.Detail);
        Assert.Equal(7, nullable.Id);
        Assert.Null(FirstContext.ProjectFirstFirstRecord(" null "u8));
        Assert.Equal(8, FirstContext.DeserializeFirstRecord("""{"Id":2,"Detail":null,"Id":8}"""u8)!.Id);
    }

    [Theory]
    [InlineData("{\"Detail\":null,\"Id\":42x}")]
    [InlineData("{\"Detail\":null,\"Id\":42")]
    [InlineData("{\"Detail\":null,\"Id\":42]")]
    [InlineData("{\"Ignored\":[0,],\"Id\":42,\"Detail\":null}")]
    [InlineData("{\"Detail\":{\"Label\":\"ok\",\"mustSkip\":[0,]},\"Id\":42}")]
    [InlineData("{\"Id\":42} trailing")]
    [InlineData("nullx")]
    public void ValidatesTheConsumedPrefixAndFinalValueBoundary(string json)
    {
        Assert.Throws<JsonException>(() => FirstContext.ProjectFirstFirstRecord(Encoding.UTF8.GetBytes(json)));
    }

    [Fact]
    public void InvalidUtf8InConsumedTextFailsAndAnInvalidTailCanBeIgnored()
    {
        byte[] prefix = [.. "{\"skipped\":\"hi"u8, 0xff, .. "\",\"Detail\":null,\"Id\":42}"u8];
        Assert.Throws<JsonException>(() => FirstContext.ProjectFirstFirstRecord(prefix));
        byte[] tail = [.. """{"Id":2,"Detail":null,"tail":"""u8, 0xff, .. new byte[100]];
        Assert.Equal(2, FirstContext.ProjectFirstFirstRecord(tail)!.Id);
    }

    [Fact]
    public void Utf8LookaheadAcrossTheExitBoundaryOnlyRejectsConsumedBytes()
    {
        for (int alignment = 0; alignment < 64; alignment++)
        {
            var head = Encoding.UTF8.GetBytes("{\"skip\":\"" + new string('a', 160 + alignment) + "\",\"Id\":2,\"Detail\":null,");
            byte[] input = [.. head, 0xff, .. new byte[96]];
            Assert.Equal(2, FirstContext.ProjectFirstFirstRecord(input)!.Id);
            input[16 + alignment] = 0xff; // inside an earlier consumed string, outside the prefix tail
            Assert.Throws<JsonException>(() => FirstContext.ProjectFirstFirstRecord(input));
        }
    }

    [Fact]
    public void AnEmptyProjectionCanFinishAtItsOpeningBrace()
    {
        Assert.NotNull(FirstContext.ProjectFirstEmptyProjection("{ broken"u8));
        Assert.Throws<JsonException>(() => FirstContext.ProjectFirstEmptyProjection("[]"u8));
        Assert.Throws<JsonException>(() => FirstContext.DeserializeEmptyProjection("{ broken"u8));
    }

    [Fact]
    public void ArraysKeepEveryElementBeforeTheProjectionReturns()
    {
        var result = FirstContext.ProjectFirstFirstBatch("""{"Items":[{"Label":"a","other":3},{"other":0,"Label":"b"}],"tail":bad"""u8)!;
        Assert.Equal(new[] { "a", "b" }, result.Items.Select(x => x.Label));
        Assert.Throws<JsonException>(() => FirstContext.ProjectFirstFirstBatch("""{"Items":[{"Label":"a","bad":[]} ,]}"""u8));
    }

    [Fact]
    public void WideMatcherRequiresExactDecodedKeyEvenAfterACandidateHasBeenSelected()
    {
        var input = """{"":1,"métricA":4,"métricZ":33,"métricX":99,"Metric0":2,"Metric1":3,"MétricA":44,"MetriX0":17,"literal\\n":5,"literal\n":6,"m\u00e9tricA":7,"Metric2":8}"""u8;
        var model = FirstContext.DeserializeWideNames(input)!;
        Assert.Equal((1,7,0,33,2,3,8,5,6), (model.Empty,model.A,model.B,model.Z,model.Metric0,model.Metric1,model.Metric2,model.Backslash,model.Newline));
        Assert.Equal(4, FirstContext.ProjectFirstWideNames(input)!.A);
    }
}

[SimdJsonSerializable(typeof(FirstRecord), GenerateFirstMatch = true)]
[SimdJsonSerializable(typeof(FirstBatch), GenerateFirstMatch = true)]
[SimdJsonSerializable(typeof(EmptyProjection), GenerateFirstMatch = true)]
[SimdJsonSerializable(typeof(WideNames), GenerateFirstMatch = true)]
internal static partial class FirstContext { }
internal sealed class EmptyProjection { }
internal sealed class FirstRecord
{
    public int Id { get; set; } = -1;
    public FirstDetail? Detail { get; set; }
}
internal sealed class FirstBatch { public List<FirstDetail> Items { get; set; } = []; }
internal sealed class FirstDetail { public string? Label { get; set; } }
internal sealed class WideNames
{
    [JsonPropertyName("")] public int Empty { get; set; }
    [JsonPropertyName("métricA")] public int A { get; set; }
    [JsonPropertyName("métricB")] public int B { get; set; }
    [JsonPropertyName("métricZ")] public int Z { get; set; }
    public int Metric0 { get; set; }
    public int Metric1 { get; set; }
    public int Metric2 { get; set; }
    [JsonPropertyName("literal\\n")] public int Backslash { get; set; }
    [JsonPropertyName("literal\n")] public int Newline { get; set; }
}
