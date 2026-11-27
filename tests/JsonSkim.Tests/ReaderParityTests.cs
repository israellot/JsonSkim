using System.Text;
using System.Text.Json;
using Xunit;

namespace JsonSkim.Tests;

public class ReaderParityTests
{
    [Theory]
    [InlineData(""" "\"\\\/\b\f\n\r\t" """)]
    [InlineData(""" "\uD800\uDC00\ud900\udfff\uDa00\uDC01\uDBFF\uDFFF" """)]
    public void StringAndDictionaryKeyDecodeEscapesIdentically(string literal)
    {
        var expected = JsonSerializer.Deserialize<string>(literal)!;
        Assert.Equal(expected, JsonSkimParser.Deserialize<string>(literal));
        var json = Encoding.UTF8.GetBytes("{" + literal + ": true}");
        var map = JsonSkimParser.Deserialize<Dictionary<string, bool>>(json)!;
        Assert.True(map[expected]);
        using var stream = new MemoryStream(json);
        Assert.True(JsonSkimParser.Deserialize<Dictionary<string, bool>>(stream)![expected]);
    }

    [Theory]
    [InlineData("""{"Key":"\q"}""")]
    [InlineData("""{"Key":"\u01"}""")]
    [InlineData("""{"Key":"\ud800\uGGGG"}""")]
    [InlineData("""{"Key":"\ud800\u0041"}""")]
    [InlineData("{\"Key\":\"abc\\")]
    [InlineData("{\"Key\":42")]
    [InlineData("{\"Key\":42]")]
    [InlineData("{\"skip\":[0,")]
    [InlineData("{\"skip\":{\"next\":")]
    public void InvalidSkippedContentIsRejectedByBothReaders(string json)
    {
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<StructKey>(json));
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<StructKey>(stream));
    }

    [Theory]
    [InlineData(": ")]
    [InlineData(":\t")]
    [InlineData(" : ")]
    [InlineData(": \n")]
    public void MemberSeparatorsWorkAtVectorAndTailPositions(string separator)
    {
        foreach (int pad in new[] { 0, 64, 128 })
        {
            string json = "{\"Status\"" + separator + "418,\"padding\":\"" + new string('x', pad) + "\"}";
            Assert.Equal(418, JsonSkimParser.Deserialize<StructKey>(json).Status);
        }
    }

    [Fact]
    public void IntegralOverflowIsRejectedAtTheDeclaredWidth()
    {
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<int>("2147483648"));
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<uint>("-1"));
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<long>("9223372036854775808"));
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<ulong>("18446744073709551616"));
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<int>("1.25"));
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<long>("1e2"));
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<uint>("1.5"));
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<bool>("0"));
    }

    [Theory]
    [InlineData("true")]
    [InlineData("false")]
    [InlineData("null")]
    [InlineData("0.5e+21")]
    [InlineData("-1.2E-03")]
    [InlineData("1e2")]
    [InlineData(""" "skip me" """)]
    public void StreamSkipsUnselectedScalarsAndResumesAtNextMember(string value)
    {
        var json = Encoding.UTF8.GetBytes("{\"ignore\":" + value + ",\"Status\":200}");
        using var stream = new MemoryStream(json);
        Assert.Equal(200, JsonSkimParser.Deserialize<StructKey>(stream).Status);
    }
}
