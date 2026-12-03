using System.Text;
using System.Text.Json;
using Xunit;
using ParserAlias = JsonSlim.Tests.JsonSlimParser;

namespace JsonSlim.Tests;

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
        var result = JsonSlimParser.Deserialize<MixedModel>(stream)!;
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

    [Theory]
    [InlineData("E228A1")] // Invalid continuation.
    [InlineData("80")]     // Unexpected continuation.
    [InlineData("C0AF")]   // Overlong encoding.
    [InlineData("EDA080")] // Encoded surrogate.
    [InlineData("F4908080")] // Above U+10FFFF.
    [InlineData("F09F92")] // Truncated at EOF.
    public void MalformedUtf8ReportsTheLeadByteAcrossStreamRefills(string hex)
    {
        var invalid = Convert.FromHexString(hex);
        foreach (int chunk in new[] { 1, 2, 3, 8192 })
        {
            // Put the lead byte in the last slot before the normal 8 KiB refill.
            var prefix = Encoding.UTF8.GetBytes("\"" + new string('é', 4095));
            byte[] bytes = [.. prefix, .. invalid];
            var span = Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<string>(bytes));
            Assert.Equal($"Invalid UTF-8 at byte {prefix.Length}.", span.Message);
            using var stream = new ShortStream(bytes, chunk);
            Assert.Equal(span.Message, Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<string>(stream)).Message);
        }
    }

    [Theory]
    [InlineData("{\"skip\":\"", "\"}")]
    [InlineData("{\"", "\":1}")]
    [InlineData("{\"skip\":", "}")]
    [InlineData("{\"skip\":\"\\u00", "1\"}")]
    public void InvalidUtf8InArrayElementsUsesDocumentOffsets(string prefix, string suffix)
    {
        byte[] before = Encoding.UTF8.GetBytes("[{}, " + prefix);
        byte[] bytes = [.. before, 0xe2, 0x28, 0xa1, .. Encoding.UTF8.GetBytes(suffix + "]")];
        var span = Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<StructKey[]>(bytes));
        Assert.Equal($"Invalid UTF-8 at byte {before.Length}.", span.Message);
        using var stream = new ShortStream(bytes, 1);
        Assert.Equal(span.Message, Assert.Throws<JsonException>(() => JsonSlimParser.EnumerateArray<StructKey>(stream).ToArray()).Message);
    }

    [Theory]
    [InlineData("tru")]
    [InlineData("fals")]
    [InlineData("nu")]
    public void InvalidUtf8InLiteralsReportsTheFirstMismatchingByte(string literalPrefix)
    {
        // Keep the corruption before ARM64's prevalidated tail. The literal matcher
        // must report the malformed byte even when the input was not prescanned.
        foreach (string prefix in new[] { "  ", "{\"skip\":" })
        {
            byte[] before = Encoding.UTF8.GetBytes(prefix + literalPrefix);
            byte[] json = [.. before, 0xff, .. Encoding.UTF8.GetBytes(new string(' ', 200))];
            using var stream = new ShortStream(json, 2);
            var expected = $"Invalid UTF-8 at byte {before.Length}.";
            if (prefix == "  ")
            {
                Assert.Equal(expected, Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<bool?>(json)).Message);
                Assert.Equal(expected, Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<bool?>(stream)).Message);
            }
            else
            {
                Assert.Equal(expected, Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<StructKey>(json)).Message);
                Assert.Equal(expected, Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<StructKey>(stream)).Message);
            }
        }
    }

    [Theory]
    [InlineData(@"\q", 1)]
    [InlineData(@"\uG000", 2)]
    [InlineData(@"\u0G00", 3)]
    [InlineData(@"\u00G0", 4)]
    [InlineData(@"\u000G", 5)]
    [InlineData("\\u01\"", 4)]
    [InlineData(@"\uDC00", 3)]
    [InlineData(@"\uD800x", 6)]
    [InlineData(@"\uD800\x", 7)]
    [InlineData(@"\uD800\u0041", 8)]
    [InlineData(@"\uD800\uD800", 9)]
    [InlineData(@"\uD800\uDC0G", 11)]
    [InlineData("\\", 1)]
    [InlineData(@"\u", 2)]
    [InlineData(@"\u12", 4)]
    [InlineData(@"\uD800", 6)]
    [InlineData(@"\uD800\", 7)]
    [InlineData(@"\uD800\uDC0", 11)]
    public void MalformedEscapesReportTheOffendingByteOrEndOfInput(string escape, int errorInEscape)
    {
        // The backslash falls on the last byte of the 8 KiB stream buffer.
        string prefix = "\"" + new string('é', 4095);
        string json = prefix + escape;
        byte[] bytes = Encoding.UTF8.GetBytes(json);
        var expected = $"Unexpected JSON at byte {Encoding.UTF8.GetByteCount(prefix) + errorInEscape}.";
        Assert.Equal(expected, Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<string>(bytes)).Message);
        Assert.Equal($"Unexpected JSON at character {prefix.Length + errorInEscape}.",
            Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<string>(json)).Message);
        foreach (int chunk in new[] { 1, 2, 3, 7, 8192 })
        {
            using var stream = new ShortStream(bytes, chunk);
            Assert.Equal(expected, Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<string>(stream)).Message);
        }
    }

    [Theory]
    [InlineData("{\"")]
    [InlineData("{\"skip\":\"")]
    [InlineData("{\"skip\":[{\"")]
    public void MalformedEscapesInNamesAndIgnoredStringsUseAbsoluteOffsets(string elementPrefix)
    {
        string prefix = "[{}, " + elementPrefix + "🚀";
        var bytes = Encoding.UTF8.GetBytes(prefix + @"\u0G00");
        var expected = $"Unexpected JSON at byte {Encoding.UTF8.GetByteCount(prefix) + 3}.";
        Assert.Equal(expected, Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<StructKey[]>(bytes)).Message);
        using var stream = new ShortStream(bytes, 1);
        Assert.Equal(expected, Assert.Throws<JsonException>(() => JsonSlimParser.EnumerateArray<StructKey>(stream).ToArray()).Message);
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
        JsonSlimParser.Deserialize<StructKey>(Input("{}"));
        long start = GC.GetAllocatedBytesForCurrentThread();
        var key = JsonSlimParser.Deserialize<StructKey>(stream);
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
        var spanError = Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<StructKey>(bytes));
        var streamError = Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<StructKey>(new ShortStream(bytes, chunk)));
        Assert.Contains($"byte {tokenStart}.", spanError.Message);
        Assert.Equal(spanError.Message, streamError.Message);
    }

    [Fact]
    public void StreamConversionErrorsIncludeLeadingWhitespaceAndTheArrayEnvelope()
    {
        const string json = "[ \n  \"bad-date\"]";
        var textError = Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<DateOnly[]>(json));
        var streamError = Assert.Throws<JsonException>(() => JsonSlimParser.EnumerateArray<DateOnly>(Input(json)).ToArray());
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
