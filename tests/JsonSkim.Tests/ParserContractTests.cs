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

    internal sealed record Node<T>(T Value, Node<int>? Child);

    internal sealed record Link<T, U>(T Value, Link<U, T>? Next);

    internal sealed record Chain<T, U>(T Value, Chain<U, int>? Next);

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

    internal sealed class ConstructorChoice<T>
    {
        public T Value { get; }
        public bool UsedAnnotatedConstructor { get; }

        [JsonConstructor]
        public ConstructorChoice(T value) => (Value, UsedAnnotatedConstructor) = (value, true);
        public ConstructorChoice(int value) => Value = default!;
    }

    [Fact]
    public void ClosedGenericOverloadsHonorTheAnnotatedConstructor()
    {
        const string json = """{"Value":42}""";
        var bytes = Encoding.UTF8.GetBytes(json);
        using var document = new MemoryStream(bytes);
        using var array = new MemoryStream(Encoding.UTF8.GetBytes("[" + json + "]"));
        var results = new[]
        {
            JsonSkimParser.Deserialize<ConstructorChoice<int>>(bytes),
            JsonSkimParser.Deserialize<ConstructorChoice<int>>(json),
            JsonSkimParser.Deserialize<ConstructorChoice<int>>(document),
            Assert.Single(JsonSkimParser.EnumerateArray<ConstructorChoice<int>>(array))
        };
        Assert.All(results, result =>
        {
            Assert.True(result!.UsedAnnotatedConstructor);
            Assert.Equal(42, result.Value);
        });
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
    public void RecursiveMemberCanForwardOneArgumentAndFixAnother()
    {
        const string json = """{"Value":"first","Next":{"Value":true,"Next":{"Value":3,"Next":{"Value":4}}}}""";
        var expected = new Chain<string, bool>("first", new(true, new(3, new(4, null))));
        var bytes = Encoding.UTF8.GetBytes(json);
        Assert.Equal(expected, JsonSkimParser.Deserialize<Chain<string, bool>>(bytes));
        Assert.Equal(expected, JsonSkimParser.Deserialize<Chain<string, bool>>(json));
        using var stream = new MemoryStream(bytes);
        Assert.Equal(expected, JsonSkimParser.Deserialize<Chain<string, bool>>(stream));
        using var array = new MemoryStream(Encoding.UTF8.GetBytes("[" + json + "]"));
        Assert.Equal(expected, Assert.Single(JsonSkimParser.EnumerateArray<Chain<string, bool>>(array)));
    }

    [Fact]
    public void RecursionCanReorderExistingTypeArguments()
    {
        const string json = """{"Value":1,"Next":{"Value":"two","Next":{"Value":3}}}""";
        var expected = new Link<int, string>(1, new("two", new(3, null)));
        Assert.Equal(expected, JsonSkimParser.Deserialize<Link<int, string>>(json));
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        Assert.Equal(expected, JsonSkimParser.Deserialize<Link<int, string>>(stream));
    }

    [Fact]
    public void ClosedRecursiveMemberCanChangeToAFixedType()
    {
        const string json = """{"Value":"root","Child":{"Value":42,"Child":{"Value":7}}}""";
        var expected = new Node<string>("root", new(42, new(7, null)));
        Assert.Equal(expected, JsonSkimParser.Deserialize<Node<string>>(json));
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        Assert.Equal(expected, JsonSkimParser.Deserialize<Node<string>>(stream));
    }

    [Fact]
    public void ExplicitNullSatisfiesRequiredReferencePresence()
    {
        var item = JsonSkimParser.Deserialize<NamedItem>("""{"Name":null}"""u8);
        Assert.Null(Assert.IsType<NamedItem>(item).Name);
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

    [Fact]
    public void StreamArrayCanOnlyStartOnce()
    {
        using var stream = new MemoryStream("[1,2]"u8.ToArray());
        var items = JsonSkimParser.EnumerateArray<int>(stream);
        using var original = items.GetEnumerator();
        Assert.True(original.MoveNext());
        Assert.Equal(1, original.Current);
        using var competing = items.GetEnumerator();
        Assert.Throws<InvalidOperationException>(() => competing.MoveNext());
        Assert.True(original.MoveNext());
        Assert.Equal(2, original.Current);
        Assert.False(original.MoveNext());
        Assert.Throws<InvalidOperationException>(() => items.ToArray());
        Assert.True(stream.CanRead);
    }

    [Fact]
    public void LargeSelectedTokensSurviveScratchReleaseDuringEnumeration()
    {
        string large = new('x', 160_000);
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes($"[\"{large}\",\"small\",\"{large}\"]"));
        Assert.Equal(new[] { large, "small", large }, JsonSkimParser.EnumerateArray<string>(stream));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(15, 240)]
    [InlineData(63, 130)]
    [InlineData(511, 0)]
    public void InvalidUtf8ReportsTheStartOfTheInvalidSequence(int prefix, int suffix)
    {
        using var bytes = new MemoryStream();
        bytes.WriteByte((byte)'"');
        bytes.Write(Encoding.UTF8.GetBytes(new string('é', prefix)));
        var invalidStart = bytes.Position;
        bytes.Write([0xe2, 0x28, 0xa1]);
        bytes.Write(Encoding.UTF8.GetBytes(new string('x', suffix)));
        bytes.WriteByte((byte)'"');
        var expected = $"Invalid UTF-8 at byte {invalidStart}.";
        Assert.Equal(expected, Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<string>(bytes.ToArray())).Message);
        bytes.Position = 0;
        Assert.Equal(expected, Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<string>(bytes)).Message);
    }

    [Fact]
    public void CopiesOfLargeTranscodedInputsOwnStableBytes()
    {
        string text = new('a', 1024);
        var first = new ProjectionInput(text, Span<byte>.Empty);
        var copy = first;
        first.Dispose();
        copy.Dispose();
        using var other = new ProjectionInput(new string('b', text.Length), Span<byte>.Empty);
        Assert.Equal(text, Encoding.UTF8.GetString(copy.Bytes));
    }
}
