using System.Text.Json;
using Xunit;

namespace JsonSlim.Tests;

public class StructTests
{
    [Fact]
    public void DecodeDirectlyIntoStackStorage()
    {
        Span<StructKey> keys = stackalloc StructKey[2];
        keys[0] = JsonSlimParser.Deserialize<StructKey>("{}"u8);
        keys[1] = JsonSlimParser.Deserialize<StructKey>(
            """{"ElapsedUs":9000000000,"Status":200,"extra":{"Status":404},"\u0053tatus":503}"""u8);
        Assert.Equal(201, keys[0].Status);
        Assert.Equal(503, keys[1].Status);
        Assert.Equal(9_000_000_000, keys[1].ElapsedUs);
    }

    [Fact]
    public void NestedNullableAndCollectionValuesKeepTheirAssignments()
    {
        var model = JsonSlimParser.Deserialize<StructEnvelope>(
            """{"Optional":null,"Key":{"Status":202},"Items":[{},{"Status":404}],"Values":[null,{"Status":503}]}"""u8)!;
        Assert.Equal(202, model.Key.Status);
        Assert.Null(model.Optional);
        Assert.Equal(201, model.Items![0].Status);
        Assert.Equal(404, model.Items[1].Status);
        Assert.Null(model.Values![0]);
        Assert.Equal(503, model.Values[1]!.Value.Status);
        Assert.Equal(307, JsonSlimParser.Deserialize<StructEnvelope>("""{"Optional":{"Status":307}}"""u8)!.Optional!.Value.Status);
    }

    [Fact]
    public void RejectsNullForNonNullableStructs()
    {
        Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<StructKey>("null"u8));
        Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<StructEnvelope>("""{"Key":null}"""u8));
        Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<StructEnvelope>("""{"Items":[null]}"""u8));
    }

    [Fact]
    public void ValidatesIgnoredMembersAndTrailingInput()
    {
        Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<StructKey>("""{"Status":200,"ElapsedUs":87,"x":[1,]}"""u8));
        Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<StructKey>("{} {}"u8));
    }
}
