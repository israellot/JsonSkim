using System.Text;
using System.Text.Json;
using JsonSkim;
using Xunit;

namespace IsraelLot.SimdJson.Tests;

[JsonSkimSerializable(typeof(Dictionary<string, int>))]
[JsonSkimSerializable(typeof(DictionaryEnvelope))]
internal static partial class DictionaryContext { }

internal sealed class DictionaryEnvelope
{
    public Dictionary<string, Dictionary<string, List<int?>>>? Groups { get; set; } = new();
    public Dictionary<string, DictionaryEnvelope?>? Children { get; set; }
}

public class DictionaryProjectionTests
{
    [Fact]
    public void RootMatchesFrameworkAndOwnsDecodedKeys()
    {
        var input = """
            {"":1, "code":2, "\u0063ode" : 3, "Code":4, "é🚀":5,
             "\u00e9\uD83D\uDE80":6, "a\\b":7, "a\nb":8}
            """u8.ToArray();
        var expected = JsonSerializer.Deserialize<Dictionary<string, int>>(input)!;
        var result = DictionaryContext.DeserializeDictionary(input)!;
        Array.Clear(input);
        Assert.Equal(expected, result);
        Assert.Equal(3, result["code"]);
        Assert.Equal(4, result["Code"]);
        Assert.Equal(6, result["é🚀"]);
        Assert.Null(DictionaryContext.DeserializeDictionary("null"u8));
        Assert.Empty(DictionaryContext.DeserializeDictionary("{}"u8)!);
    }

    [Fact]
    public void PropertySupportsNestedMapsCollectionsAndRecursiveValues()
    {
        var result = DictionaryContext.DeserializeDictionaryEnvelope("""
            {"ignored":[{}],"Groups":{"old":{}},"Groups":{"api":{"codes":[200,null,503]}},
             "Children":{"next":{"Children":{"end":null}}}}
            """u8)!;
        Assert.Equal("api", Assert.Single(result.Groups!).Key);
        Assert.Equal(new int?[] { 200, null, 503 }, result.Groups!["api"]["codes"]);
        Assert.Null(result.Children!["next"]!.Children!["end"]);
        Assert.Empty(DictionaryContext.DeserializeDictionaryEnvelope("{}"u8)!.Groups!);
        Assert.Null(DictionaryContext.DeserializeDictionaryEnvelope("""{"Groups":null}"""u8)!.Groups);
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("""{"x":null}""")]
    [InlineData("""{"x":"1","x":2}""")]
    [InlineData("""{"x" 1}""")]
    [InlineData("""{"x":1,}""")]
    [InlineData("""{"\uD800":1}""")]
    [InlineData("{} {}")]
    public void InvalidInputIsRejected(string json) =>
        Assert.Throws<JsonException>(() => DictionaryContext.DeserializeDictionary(Encoding.UTF8.GetBytes(json)));

    [Fact]
    public void NestedMapCountsTowardDepthLimit()
    {
        var json = """{"Groups":{"outer":{}}}"""u8.ToArray();
        Assert.Throws<JsonException>(() => DictionaryContext.DeserializeDictionaryEnvelope(json, maxDepth: 2));
        Assert.Empty(DictionaryContext.DeserializeDictionaryEnvelope(json, maxDepth: 3)!.Groups!["outer"]);
    }
}
