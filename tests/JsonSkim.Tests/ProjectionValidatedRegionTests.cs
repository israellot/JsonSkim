using System.Text;
using System.Text.Json;
using Xunit;

namespace JsonSkim.Tests;

public class ProjectionValidatedRegionTests
{
    [Fact]
    public void RepeatedLargeSkippedObjectsAndArraysReachTheProjectedSibling()
    {
        string text = new('x', 180);
        string obj = "{\"v\":[\"" + text + "\",true]}";
        string array = "[\"" + text + "\",null,{}]";
        byte[] json = Encoding.UTF8.GetBytes($$"""{"a":{{obj}},"b":{{array}},"c":{{obj}},"d":{{array}},"Id":37}""");
        Assert.Equal(37, JsonSkimParser.Deserialize<ProjectionRecord>(json)!.Id);
    }

    [Fact]
    public void DifferentOrMalformedSuffixAfterACommonPrefixIsParsed()
    {
        string prefix = "[\"" + new string('x', 200) + "\",";
        string first = prefix + "0]";
        byte[] Make(string second) =>
            Encoding.UTF8.GetBytes($$"""{"first":{{first}},"second":{{second}},"Id":12}""");
        Assert.Equal(12, JsonSkimParser.Deserialize<ProjectionRecord>(Make(prefix + "12345]"))!.Id);
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<ProjectionRecord>(Make(prefix + "x]")));
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<ProjectionRecord>(Make(prefix + "0}")));
    }

    [Fact]
    public void AnIdenticalSubtreeMustFitAtItsNewNestingDepth()
    {
        string obj = "{\"data\":[\"" + new string('a', 180) + "\"]}";
        byte[] json = Encoding.UTF8.GetBytes($$"""{"shallow":{{obj}},"points":[{"deep":{{obj}},"Value":4}]}""");
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<ProjectionRecord>(json, maxDepth: 4));
        Assert.Equal(4d, JsonSkimParser.Deserialize<ProjectionRecord>(json, maxDepth: 5)!.Points![0]!.Value);
    }
}
