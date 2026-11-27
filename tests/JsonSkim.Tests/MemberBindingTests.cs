using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xunit;

namespace JsonSkim.Tests;

public class MemberBindingTests
{
    public class BaseModel
    {
        [JsonPropertyName("wire_key")]
        public virtual int Key { get; set; }
    }

    public class MiddleModel : BaseModel
    {
        public override int Key { get; set; }
    }

    public sealed class RenamedModel : MiddleModel
    {
        [JsonPropertyName("new_key")]
        public override int Key { get; set; }
    }

    public sealed class HiddenModel : BaseModel
    {
        [JsonIgnore]
        public new int Key { get; set; } = -1;
    }

    public sealed class ConstructedModel(int key) : BaseModel
    {
        public override int Key { get; set; } = key;
        public int ConstructorArgument { get; } = key;
    }

    public sealed class IgnoredOverride : BaseModel
    {
        [JsonIgnore]
        public override int Key { get; set; } = -1;
    }

    public sealed class HiddenSameName : PlainModel
    {
        [JsonIgnore]
        public new int Key { get; set; } = -1;
    }

    public class PlainModel
    {
        public int Key { get; set; }
    }

    public sealed class RequiredField
    {
        [JsonInclude] public required string? Id;
    }

    public sealed class ConstructedField
    {
        [SetsRequiredMembers] public ConstructedField() => Id = "from constructor";
        public required string Id;
    }

    [Theory]
    [InlineData("""{"wire_key":17}""", 17)]
    [InlineData("""{"Key":23,"wire_key":17}""", 17)]
    [InlineData("""{"wire_key":17,"new_key":42,"Key":23}""", 23)]
    public void OverridesAcceptEachWireNameInInputOrder(string json, int expected)
    {
        Assert.Equal(expected, JsonSerializer.Deserialize<RenamedModel>(json)!.Key);
        Assert.Equal(expected, JsonSkimParser.Deserialize<RenamedModel>(json)!.Key);
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        Assert.Equal(expected, JsonSkimParser.Deserialize<RenamedModel>(stream)!.Key);
    }

    [Fact]
    public void OverrideAliasesBindToTheSameConstructorArgument()
    {
        var json = """{"Key":23,"wire_key":17}"""u8;
        Assert.Equal(17, JsonSkimParser.Deserialize<ConstructedModel>(json)!.ConstructorArgument);
        using var stream = new MemoryStream(json.ToArray());
        Assert.Equal(17, JsonSkimParser.Deserialize<ConstructedModel>(stream)!.ConstructorArgument);
    }

    [Fact]
    public void IgnoringAHidingMemberLeavesTheBaseSetterAvailable()
    {
        var json = """{"Key":23}"""u8;
        var value = JsonSkimParser.Deserialize<HiddenSameName>(json)!;
        Assert.Equal(-1, value.Key);
        Assert.Equal(23, ((PlainModel)value).Key);
        using var stream = new MemoryStream(json.ToArray());
        Assert.Equal(23, ((PlainModel)JsonSkimParser.Deserialize<HiddenSameName>(stream)!).Key);
    }

    [Fact]
    public void IgnoredVirtualOverrideSuppressesTheBaseWireName()
    {
        var json = """{"Key":23,"wire_key":17}"""u8;
        Assert.Equal(-1, JsonSkimParser.Deserialize<IgnoredOverride>(json)!.Key);
        var hidden = JsonSkimParser.Deserialize<HiddenModel>(json)!;
        Assert.Equal(-1, hidden.Key);
        Assert.Equal(17, ((BaseModel)hidden).Key);
    }

    [Fact]
    public void RequiredFieldsCanOptInOrBeSatisfiedByTheConstructor()
    {
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<RequiredField>("{}"));
        Assert.Null(JsonSkimParser.Deserialize<RequiredField>("""{"Id":null}""")!.Id);
        Assert.Equal("abc", JsonSkimParser.Deserialize<RequiredField>("""{"Id":"abc"}""")!.Id);
        Assert.Equal("from constructor", JsonSkimParser.Deserialize<ConstructedField>("{}")!.Id);
    }
}
