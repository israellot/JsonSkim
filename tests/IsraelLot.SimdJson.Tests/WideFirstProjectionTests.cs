using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xunit;

namespace IsraelLot.SimdJson.Tests;

public class WideFirstProjectionTests
{
    [Fact]
    public void FieldsInDifferentMaskWordsAreTrackedIndependently()
    {
        var prefix = "{\"\":64,\"\":99," +
            string.Concat(Enumerable.Range(0, 63).Select(i => $"\"Field{i}\":{i},"));
        // Field63 is still required even though Field0 and Field64 have both been seen.
        Assert.Throws<JsonException>(() => WideContext.ProjectFirstManyFields(Encoding.UTF8.GetBytes(prefix + "BAD")));
        var complete = Encoding.UTF8.GetBytes(prefix + "\"métricA\":63,unread");
        var result = WideContext.ProjectFirstManyFields(complete)!;
        Assert.Equal(0, result.Field0);
        Assert.Equal(63, result.Field63);
        Assert.Equal(64, result.Field64);
    }

    [Fact]
    public void WideStrictReaderVerifiesWholeKeysAndDecodesEquivalentNames()
    {
        var model = WideContext.DeserializeManyFields("""{"":5,"m\u00e9tricA":23,"métricX":42,"Field62":1,"FielX62":17,"field62":18,"Field\u00362":9,"Field00":4}"""u8)!;
        Assert.Equal(5, model.Field64);
        Assert.Equal(23, model.Field63);
        Assert.Equal(9, model.Field62);
        Assert.Equal(-1, model.Field0);
        Assert.Equal(-1, model.Field60);
    }
}

[SimdJsonSerializable(typeof(ManyFields), GenerateFirstMatch = true)]
internal static partial class WideContext { }

internal sealed class ManyFields
{
    public int Field0 { get; set; } = -1;
    public int Field1 { get; set; } = -1;
    public int Field2 { get; set; } = -1;
    public int Field3 { get; set; } = -1;
    public int Field4 { get; set; } = -1;
    public int Field5 { get; set; } = -1;
    public int Field6 { get; set; } = -1;
    public int Field7 { get; set; } = -1;
    public int Field8 { get; set; } = -1;
    public int Field9 { get; set; } = -1;
    public int Field10 { get; set; } = -1;
    public int Field11 { get; set; } = -1;
    public int Field12 { get; set; } = -1;
    public int Field13 { get; set; } = -1;
    public int Field14 { get; set; } = -1;
    public int Field15 { get; set; } = -1;
    public int Field16 { get; set; } = -1;
    public int Field17 { get; set; } = -1;
    public int Field18 { get; set; } = -1;
    public int Field19 { get; set; } = -1;
    public int Field20 { get; set; } = -1;
    public int Field21 { get; set; } = -1;
    public int Field22 { get; set; } = -1;
    public int Field23 { get; set; } = -1;
    public int Field24 { get; set; } = -1;
    public int Field25 { get; set; } = -1;
    public int Field26 { get; set; } = -1;
    public int Field27 { get; set; } = -1;
    public int Field28 { get; set; } = -1;
    public int Field29 { get; set; } = -1;
    public int Field30 { get; set; } = -1;
    public int Field31 { get; set; } = -1;
    public int Field32 { get; set; } = -1;
    public int Field33 { get; set; } = -1;
    public int Field34 { get; set; } = -1;
    public int Field35 { get; set; } = -1;
    public int Field36 { get; set; } = -1;
    public int Field37 { get; set; } = -1;
    public int Field38 { get; set; } = -1;
    public int Field39 { get; set; } = -1;
    public int Field40 { get; set; } = -1;
    public int Field41 { get; set; } = -1;
    public int Field42 { get; set; } = -1;
    public int Field43 { get; set; } = -1;
    public int Field44 { get; set; } = -1;
    public int Field45 { get; set; } = -1;
    public int Field46 { get; set; } = -1;
    public int Field47 { get; set; } = -1;
    public int Field48 { get; set; } = -1;
    public int Field49 { get; set; } = -1;
    public int Field50 { get; set; } = -1;
    public int Field51 { get; set; } = -1;
    public int Field52 { get; set; } = -1;
    public int Field53 { get; set; } = -1;
    public int Field54 { get; set; } = -1;
    public int Field55 { get; set; } = -1;
    public int Field56 { get; set; } = -1;
    public int Field57 { get; set; } = -1;
    public int Field58 { get; set; } = -1;
    public int Field59 { get; set; } = -1;
    public int Field60 { get; set; } = -1;
    public int Field61 { get; set; } = -1;
    public int Field62 { get; set; } = -1;
    [JsonPropertyName("métricA")] public int Field63 { get; set; } = -1;
    [JsonPropertyName("")] public int Field64 { get; set; } = -1;
}
