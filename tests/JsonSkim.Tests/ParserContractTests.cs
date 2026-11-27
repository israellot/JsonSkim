using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xunit;

namespace JsonSkim.Tests;

public class ParserContractTests
{
    internal sealed record NamedItem
    {
        public required string Name { get; init; }
    }

    [Fact]
    public void GeneratedParserIsInternalToTheConsumer()
    {
        Assert.True(typeof(JsonSkimParser).IsNotPublic);
    }

    [method: JsonConstructor]
    internal struct SetterTrace(int seed)
    {
        public int Seed { get; } = seed;
        public int Trace { get; private set; } = seed;
        public int A { set => Trace = Trace * 10 + value; }
        public int B { set => Trace = Trace * 10 - value; }
    }

    [Fact]
    public void DeferredSettersRunInWireOrderOnTheConstructedValue()
    {
        const string json = """{"A":2,"B":3,"Seed":1,"A":4}""";
        byte[] bytes = Encoding.UTF8.GetBytes(json);
        using var stream = new MemoryStream(bytes);
        Assert.Equal(1174, JsonSkimParser.Deserialize<SetterTrace>(bytes).Trace);
        Assert.Equal(1174, JsonSkimParser.Deserialize<SetterTrace>(json).Trace);
        Assert.Equal(1174, JsonSkimParser.Deserialize<SetterTrace>(stream).Trace);
    }

    internal sealed class Empty { }
    internal sealed class IgnoredOnly
    {
        [JsonIgnore] public int Id => 7;
    }

    [Fact]
    public void EmptyAndExplicitlyIgnoredContractsStillValidateObjects()
    {
        const string json = """{"Id":{"nested":[1,false]}}""";
        Assert.NotNull(JsonSkimParser.Deserialize<Empty>(json));
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        Assert.Equal(7, JsonSkimParser.Deserialize<IgnoredOnly>(stream)!.Id);
        Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<Empty>("""{"bad":[1,]}"""u8));
    }

    [Fact]
    public void MissingPropertyReportsTheEndOfTheNestedObjectAcrossAllInputs()
    {
        string prefix = "[{\"ignored\":\"" + new string('é', 5000) + "\"}";
        string json = prefix + "]";
        byte[] bytes = Encoding.UTF8.GetBytes(json);
        var expected = $"Missing required property 'Name' at byte {Encoding.UTF8.GetByteCount(prefix)}.";
        Assert.Equal($"Missing required property 'Name' at character {prefix.Length}.",
            Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<NamedItem[]>(json)).Message);
        Assert.Equal(expected, Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<NamedItem[]>(bytes)).Message);
        using var stream = new MemoryStream(bytes);
        Assert.Equal(expected, Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<NamedItem[]>(stream)).Message);
        stream.Position = 0;
        Assert.Equal(expected, Assert.Throws<JsonException>(() => JsonSkimParser.EnumerateArray<NamedItem>(stream).ToArray()).Message);
    }

    [Fact]
    public void TextErrorsUseUtf16IndicesRelativeToTheSuppliedSlice()
    {
        const string json = """{"é€":true,"B":"x"}""";
        const string padded = "🚀" + json;
        Assert.Equal("Unexpected JSON at character 15.", Assert.Throws<JsonException>(() =>
            JsonSkimParser.Deserialize<Dictionary<string, bool>>(padded.AsSpan(2))).Message);
        Assert.Equal("Unexpected JSON at byte 18.", Assert.Throws<JsonException>(() =>
            JsonSkimParser.Deserialize<Dictionary<string, bool>>(Encoding.UTF8.GetBytes(json))).Message);
    }

    [Fact]
    public void InvalidUtf16ReportsTheUnpairedSurrogate()
    {
        foreach (char surrogate in new[] { '\ud800', '\udfff' })
        {
            string json = "\"🚀" + surrogate;
            Assert.Equal("Invalid UTF-16 at character 3.",
                Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<string>(json)).Message);
        }
    }
}
