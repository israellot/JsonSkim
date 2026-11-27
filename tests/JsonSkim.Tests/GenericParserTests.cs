using System.Text;
using System.Text.Json;
using JsonSkim;
using Xunit;
using ParserAlias = JsonSkim.Tests.JsonSkimParser;

[assembly: JsonSkimSerializable(typeof(List<DateOnly>))]

namespace JsonSkim.Tests;

[JsonSkimSerializable]
internal sealed record RegisteredModel(int Value);

public class GenericParserTests
{
    private static T? Read<T>(Stream stream) => ParserAlias.Deserialize<T>(stream);
    private static ShortStream Input(string json, int chunk = 1) => new(Encoding.UTF8.GetBytes(json), chunk);

    [Fact]
    public void RegistrationSupportsOpenHelpersAndRejectsUnknownRootsBeforeReading()
    {
        Assert.Equal(17, Read<RegisteredModel>(Input("""{"Value":17}"""))!.Value);
        Assert.Equal(new DateOnly(2024, 2, 29), Assert.Single(Read<List<DateOnly>>(Input("""["2024-02-29"]"""))!));
        using var unknown = Input("{}");
        Assert.Throws<NotSupportedException>(() => Read<Version>(unknown));
        Assert.Equal(0, unknown.Consumed);
    }

    [Fact]
    public void Utf16SlicesAndLargeStringsValidateIgnoredText()
    {
        var text = """--{"Label":"🚀é","Code":42}--""";
        Assert.Equal("🚀é", ParserAlias.Deserialize<Initialized>(text.AsSpan(2, text.Length - 4))!.Label);
        string large = new('é', 9000);
        Assert.Equal(large, ParserAlias.Deserialize<string>("\"" + large + "\""));
        Assert.Throws<JsonException>(() => ParserAlias.Deserialize<Initialized>("{\"Code\":0,\"skip\":\"\uD800\"}"));
        Assert.Throws<JsonException>(() => ParserAlias.Deserialize<int>("1 2"));
    }

    [Fact]
    public void StreamHandlesSplitEscapesAndUtf8AndPreservesSetterOrder()
    {
        var suffix = new string('x', 25_000);
        using var stream = Input($$$"""{"Next":1,"\u006bey":4,"Note":"é🚀","Next":3,"unknown":{"huge":"{{{suffix}}}"}}""");
        var result = JsonSkimParser.Deserialize<MixedModel>(stream)!;
        Assert.Equal(4, result.Id);
        Assert.Equal("é🚀", result.Note);
        Assert.Equal(13, result.Next);
        Assert.True(stream.CanRead);
        Assert.Equal(stream.LengthOfInput, stream.Consumed);
    }

    [Fact]
    public void EnumerationReadsOnDemandAndValidatesTheSuffixWhenResumed()
    {
        using var stream = Input("[null,{\"Code\":2}] extra");
        var sequence = ParserAlias.EnumerateArray<Initialized>(stream);
        Assert.Equal(0, stream.Consumed);
        using var items = sequence.GetEnumerator();
        Assert.True(items.MoveNext());
        Assert.Null(items.Current);
        Assert.True(stream.Consumed < stream.LengthOfInput);
        Assert.True(items.MoveNext());
        Assert.Equal(2, items.Current!.Code);
        Assert.Throws<JsonException>(() => items.MoveNext());
        Assert.True(stream.CanRead);
        Assert.Empty(ParserAlias.EnumerateArray<int>(Input("[]")));
        Assert.Throws<JsonException>(() => ParserAlias.EnumerateArray<int>(Input("null")).ToArray());
        Assert.Throws<JsonException>(() => ParserAlias.EnumerateArray<int>(Input("[1,]")).ToArray());
    }

    [Fact]
    public void StoppingEnumerationLeavesTheUnreadSuffixAndStreamOpen()
    {
        using var stream = Input("[1,?");
        Assert.Equal(1, ParserAlias.EnumerateArray<int>(stream).First());
        Assert.True(stream.CanRead);
        Assert.Equal(3, stream.Consumed);
    }

    [Theory]
    [InlineData("""{"Code":1,"skip":"\uD800"}""")]
    [InlineData("""{"Code":1,"skip":{"a":01}}""")]
    [InlineData("""{"Code":1,"skip":[1e+,2]}""")]
    [InlineData("""{"Code":1,"skip":[1,]}""")]
    [InlineData("""{"Code":1}x""")]
    [InlineData("""{"Code":1,"skip":"unfinished""")]
    public void StreamRejectsMalformedInput(string json) =>
        Assert.Throws<JsonException>(() => ParserAlias.Deserialize<Initialized>(Input(json)));

    [Fact]
    public void StreamValidatesUtf8InIgnoredNamesAndValues()
    {
        foreach (var (prefix, suffix) in new[] { ("{\"Code\":1,\"", "\":0}"), ("{\"Code\":1,\"skip\":\"", "\"}") })
        {
            byte[] invalid = [.. Encoding.UTF8.GetBytes(prefix), 0xed, 0xa0, 0x80, .. Encoding.UTF8.GetBytes(suffix)];
            Assert.Throws<JsonException>(() => ParserAlias.Deserialize<Initialized>(new ShortStream(invalid, 1)));
        }
    }

    [Fact]
    public void ArrayDepthIncludesEnvelopeAndSkippedContainers()
    {
        const string json = """[{"unknown":[[]]}]""";
        Assert.Throws<JsonException>(() => ParserAlias.EnumerateArray<StructKey>(Input(json), 3).ToArray());
        Assert.Equal(201, Assert.Single(ParserAlias.EnumerateArray<StructKey>(Input(json), 4)).Status);
    }

    [Fact]
    public void LargeIgnoredNamesStringsAndNumbersUseBoundedStorage()
    {
        string text = new('x', 1_000_000);
        string digits = new('9', 1_000_000);
        var stream = Input($$$"""{"{{{text}}}":{"number":{{{digits}}},"text":"{{{text}}}"},"Status":503}""", 4096);
        JsonSkimParser.Deserialize<StructKey>(Input("{}"));
        long start = GC.GetAllocatedBytesForCurrentThread();
        var key = JsonSkimParser.Deserialize<StructKey>(stream);
        long allocated = GC.GetAllocatedBytesForCurrentThread() - start;
        Assert.Equal(503, key.Status);
        Assert.InRange(allocated, 0, 64 * 1024);
    }

    [Fact]
    public void SkippedDepthCanExceedTheInlineStack()
    {
        string nested = new string('[', 500) + "null" + new string(']', 500);
        string json = "{\"ignore\":" + nested + "}";
        Assert.Equal(201, ParserAlias.Deserialize<StructKey>(Input(json), 501).Status);
        Assert.Throws<JsonException>(() => ParserAlias.Deserialize<StructKey>(Input(json), 500));
    }

    [Fact]
    public void EscapedKeysAndOwnedCollectionsSurviveChunkReuse()
    {
        const string json = """{"\uD83D\uDE80":{"k":["é",null,"\u00e9"]},"🚀":{"k":["last"]}}""";
        var map = ParserAlias.Deserialize<Dictionary<string, Dictionary<string, List<string?>>>>(Input(json))!;
        Assert.Equal("last", Assert.Single(map["🚀"]["k"]));
        Assert.Equal(new int?[] { null, -12, 34 }, ParserAlias.EnumerateArray<int?>(Input("[null,-12,34]")));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(8192)]
    public void StreamScalarErrorsUseAbsoluteUtf8OffsetsAcrossRefills(int chunk)
    {
        // The multibyte prefix crosses the reader's 8 KiB buffer. The newline and spaces
        // before the selected token count toward its byte offset as well.
        string prefix = "{\"skip\":\"" + new string('é', 4200) + "\",\"Status\":\n   ";
        byte[] bytes = Encoding.UTF8.GetBytes(prefix + "\"bad\"}");
        int tokenStart = Encoding.UTF8.GetByteCount(prefix);
        var spanError = Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<StructKey>(bytes));
        var streamError = Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<StructKey>(new ShortStream(bytes, chunk)));
        Assert.Contains($"byte {tokenStart}.", spanError.Message);
        Assert.Equal(spanError.Message, streamError.Message);
    }

    [Fact]
    public void StreamConversionErrorsIncludeLeadingWhitespaceAndTheArrayEnvelope()
    {
        const string json = "[ \n  \"bad-date\"]";
        var textError = Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<DateOnly[]>(json));
        var streamError = Assert.Throws<JsonException>(() => JsonSkimParser.EnumerateArray<DateOnly>(Input(json)).ToArray());
        Assert.Equal("Invalid DateOnly at character 5.", textError.Message);
        Assert.Equal("Invalid DateOnly at byte 5.", streamError.Message);
    }

    private sealed class ShortStream(byte[] bytes, int chunk) : Stream
    {
        public int Consumed { get; private set; }
        public int LengthOfInput => bytes.Length;
        private bool disposed;
        public override bool CanRead => !disposed;
        protected override void Dispose(bool disposing) => disposed = true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override int Read(byte[] buffer, int offset, int count)
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            int size = Math.Min(Math.Min(chunk, count), bytes.Length - Consumed);
            bytes.AsSpan(Consumed, size).CopyTo(buffer.AsSpan(offset));
            Consumed += size;
            return size;
        }
        public override void Flush() { }
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }
}
