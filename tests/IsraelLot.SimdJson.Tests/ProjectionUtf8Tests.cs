using System.Text;
using System.Text.Json;
using System.Text.Unicode;
using Xunit;

namespace IsraelLot.SimdJson.Tests;

public class ProjectionUtf8Tests
{
    [Fact]
    public void SelectedAndSkippedStringsRejectInvalidUtf8AtVectorAndTailBoundaries()
    {
        // Each layout is syntactically valid when the inserted bytes are valid UTF-8.
        // Both property-name scanners, quoted escapes, selected strings and skipped
        // nested values must validate the same bytes, including an unaligned slice.
        (string Prefix, string Suffix)[] layouts =
        [
            ("{\"Default\":\"", "\"}"), ("{\"unknown\":\"", "\"}"), ("{\"s", "\":5}"),
            ("{\"Default\":\"\\u0041", "\\n\"}"), ("{\"unknown\":[{\"x", "\\t\":0}]}"),
            ("{\"unknown\":[\"\\n", "\\u0041\"]}")
        ];
        byte[][] sequences =
        [
            [0x7F], [0xC2, 0x80], [0xDF, 0xBF], [0xE0, 0xA0, 0x80],
            [0xED, 0x9F, 0xBF], [0xF0, 0x90, 0x80, 0x80], [0xF4, 0x8F, 0xBF, 0xBF],
            [0x80], [0xBF], [0xC0, 0xAF], [0xC1, 0xBF], [0xC2], [0xC2, 0x41],
            [0xE0, 0x9F, 0xBF], [0xED, 0xA0, 0x80], [0xEF, 0xBF],
            [0xF0, 0x8F, 0xBF, 0xBF], [0xF4, 0x90, 0x80, 0x80], [0xF5, 0x80, 0x80, 0x80],
            [0xF1, 0x80, 0x80], [0xFF]
        ];
        foreach (var layout in layouts)
        {
            byte[] prefix = Encoding.UTF8.GetBytes(layout.Prefix);
            byte[] suffix = Encoding.UTF8.GetBytes(layout.Suffix);
            foreach (int offset in new[] { 0, 13, 14, 15, 16, 17, 59, 60, 61, 62, 63, 64, 65, 66, 125, 126, 127, 128 })
            foreach (int pad in new[] { 0, 15, 64 })
            foreach (byte[] sequence in sequences)
            {
                byte[] bytes = new byte[3 + prefix.Length + offset + sequence.Length + suffix.Length + pad + 1];
                Array.Fill(bytes, (byte)' ');
                bytes[2] = bytes[^1] = 0xff;
                var json = bytes.AsSpan(3, bytes.Length - 4);
                prefix.CopyTo(json);
                json.Slice(prefix.Length, offset).Fill((byte)'x');
                sequence.CopyTo(json[(prefix.Length + offset)..]);
                suffix.CopyTo(json[(prefix.Length + offset + sequence.Length)..]);
                Assert.Equal(Utf8.IsValid(sequence), ReadsProjection(json));
            }
        }
    }

    [Fact]
    public void MappedUnicodeNamesAndValuesWorkAcrossEveryLane()
    {
        for (int pad = 0; pad < 128; pad++)
        {
            string prefix = new('a', pad);
            var document = Encoding.UTF8.GetBytes($$"""{"filler":"{{prefix}}","sé":5,"Default":"a🌲𐍈z","ignored":"日"}""");
            var projected = ProjectionTestContext.DeserializeProjectionRecord(document)!;
            Assert.Equal(5, projected.Accent);
            Assert.Equal("a🌲𐍈z", projected.Default);
            int name = document.AsSpan().IndexOf("sé"u8);
            document[name + 1] = 0xf5;
            Assert.False(ReadsProjection(document));
        }
    }

    [Fact]
    public void MixedStringsAndTruncatedUnicodeMatchTheRuntime()
    {
        var random = new Random(917);
        var content = new byte[384];
        byte[][] runes = ["A"u8.ToArray(), [0x7F], "ß"u8.ToArray(), "日"u8.ToArray(), "🌳"u8.ToArray(), [0xF4, 0x8F, 0xBF, 0xBF]];
        for (int iteration = 0; iteration < 2000; iteration++)
        {
            int length = 0;
            while (length < content.Length - 4)
            {
                byte[] rune = runes[random.Next(runes.Length)];
                rune.CopyTo(content, length);
                length += rune.Length;
            }
            Assert.True(ReadsString(content.AsSpan(0, length)));
            content[random.Next(length)] = (byte)random.Next(128, 256);
            int start = random.Next(32), end = random.Next(length - 32, length + 1);
            var sample = content.AsSpan(start, end - start);
            Assert.Equal(Utf8.IsValid(sample), ReadsString(sample));
        }

        static bool ReadsString(ReadOnlySpan<byte> content)
        {
            byte[] json = [(byte)'"', .. content, (byte)'"'];
            try
            {
                var reader = new ProjectionReader(json);
                _ = reader.ReadString();
                reader.Complete();
                return true;
            }
            catch (JsonException) { return false; }
        }
    }

    [Fact]
    public void AValidatedRepeatedContainerCannotAuthorizeUnrelatedInvalidBytes()
    {
        string skipped = $$"""{"v":"{{new string('a', 170)}}日🌲","a":[1,2,3]}""";
        var data = Encoding.UTF8.GetBytes($$"""{"first":{{skipped}},"reused":{{skipped}},"changed":{{skipped}},"Default":"last🌲"}""");
        Assert.True(ReadsProjection(data));
        int invalid = data.AsSpan().LastIndexOf("日"u8);
        data[invalid] = 0xff;
        Assert.False(ReadsProjection(data));
        data[invalid] = "日"u8[0];
        data[data.AsSpan().LastIndexOf("🌲"u8) + 1] = 0xff;
        Assert.False(ReadsProjection(data));
    }

    [Fact]
    public void NonAsciiOutsideStringsAndTruncationAtEofAreRejected()
    {
        byte[] pad = Encoding.ASCII.GetBytes(new string(' ', 80));
        byte[][] inputs =
        [
            [.. pad, 0xFF, .. "{}"u8, .. pad],
            [.. pad, .. "{\"Id\":12"u8, 0x80, (byte)'}', .. pad],
            [.. pad, .. "{\"skip\":[[12,3"u8, 0x80, .. "]]}"u8, .. pad],
            [.. pad, .. "{\"skip\":tr"u8, 0x80, .. "e}"u8, .. pad],
            [.. pad, .. "{\"skip\":\"\\u00"u8, 0xc2, 0x80, .. "\"}"u8, .. pad],
            [.. "{}"u8, .. pad, 0xE2, 0x82],
            [.. pad, .. "{\"Default\":\""u8, 0xF0, 0x9F, 0x92]
        ];
        foreach (var input in inputs) Assert.False(ReadsProjection(input));
    }

    private static bool ReadsProjection(ReadOnlySpan<byte> utf8)
    {
        try { _ = ProjectionTestContext.DeserializeProjectionRecord(utf8); return true; }
        catch (JsonException) { return false; }
    }
}
