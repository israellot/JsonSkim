using System.Text.Json;
using JsonSkim;
using Xunit;

namespace IsraelLot.SimdJson.Tests;

[JsonSkimSerializable(typeof(StructKey))]
[JsonSkimSerializable(typeof(StructEnvelope))]
internal static partial class StructContext { }

internal struct StructKey
{
    public StructKey() { }
    public int Status { get; set; } = 201;
    public long ElapsedUs { get; set; }
}

internal sealed class StructEnvelope
{
    public StructKey Key { get; set; }
    public StructKey? Optional { get; set; }
    public StructKey[]? Items { get; set; }
    public List<StructKey?>? Values { get; set; }
}

public class StructProjectionTests
{
    [Fact]
    public void DecodeDirectlyIntoStackStorage()
    {
        Span<StructKey> keys = stackalloc StructKey[2];
        keys[0] = StructContext.DeserializeStructKey("{}"u8);
        keys[1] = StructContext.DeserializeStructKey(
            """{"ElapsedUs":9000000000,"Status":200,"extra":{"Status":404},"\u0053tatus":503}"""u8);
        Assert.Equal(201, keys[0].Status);
        Assert.Equal(503, keys[1].Status);
        Assert.Equal(9_000_000_000, keys[1].ElapsedUs);
    }

    [Fact]
    public void NestedNullableAndCollectionValuesKeepTheirAssignments()
    {
        var model = StructContext.DeserializeStructEnvelope(
            """{"Optional":null,"Key":{"Status":202},"Items":[{},{"Status":404}],"Values":[null,{"Status":503}]}"""u8)!;
        Assert.Equal(202, model.Key.Status);
        Assert.Null(model.Optional);
        Assert.Equal(201, model.Items![0].Status);
        Assert.Equal(404, model.Items[1].Status);
        Assert.Null(model.Values![0]);
        Assert.Equal(503, model.Values[1]!.Value.Status);
        Assert.Equal(307, StructContext.DeserializeStructEnvelope("""{"Optional":{"Status":307}}"""u8)!.Optional!.Value.Status);
    }

    [Fact]
    public void RejectsNullForNonNullableStructsAndValidatesIgnoredSuffix()
    {
        Assert.Throws<JsonException>(() => StructContext.DeserializeStructKey("null"u8));
        Assert.Throws<JsonException>(() => StructContext.DeserializeStructEnvelope("""{"Key":null}"""u8));
        Assert.Throws<JsonException>(() => StructContext.DeserializeStructEnvelope("""{"Items":[null]}"""u8));
        Assert.Throws<JsonException>(() => StructContext.DeserializeStructKey("""{"Status":200,"ElapsedUs":87,"x":[1,]}"""u8));
        Assert.Throws<JsonException>(() => StructContext.DeserializeStructKey("{} {}"u8));
    }
}
