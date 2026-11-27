using System.Buffers;
using System.Text;
using System.Text.Json;
using Xunit;

namespace IsraelLot.SimdJson.Tests;

public class DomApiTests
{
    [Fact]
    public void ElementsOwnTheirStringsAndEnumerateDuplicatesInSourceOrder()
    {
        byte[] input = """{"\u00e9":[{},{"x":1}],"é":"second","empty":[]}"""u8.ToArray();
        var root = SimdJsonDocument.Parse(input).Root;
        Array.Fill(input, (byte)0);

        var properties = root.EnumerateObject().ToArray();
        Assert.Equal(new[] { "é", "é", "empty" }, properties.Select(property => property.Name));
        Assert.True(properties[0].NameUtf8.SequenceEqual("é"u8));
        var entries = root.GetProperty("é").EnumerateArray().ToArray();
        Assert.Empty(entries[0].EnumerateObject());
        Assert.Equal(1L, entries[1].GetProperty("x"u8).GetInt64());
        Assert.Equal(JsonValueKind.Array, root.GetProperty("é"u8).ValueKind);
        Assert.Equal("second", properties[1].Value.GetString());
        Assert.Empty(root.GetProperty("empty"u8).EnumerateArray());
        Assert.False(root.TryGetProperty("missing", out var missing));
        Assert.Equal(JsonValueKind.Undefined, missing.ValueKind);
        Assert.Throws<KeyNotFoundException>(() => root.GetProperty("missing"));
    }

    [Fact]
    public void PropertyLookupRequiresAnExactUnicodeMatch()
    {
        var name = new string('a', 300) + "🌳";
        var root = SimdJsonDocument.Parse(Encoding.UTF8.GetBytes($$"""{"{{name}}":true,"�":null,"":1}""")).Root;
        Assert.True(root.GetProperty(name).GetBoolean());
        Assert.False(root.TryGetProperty("\ud800", out _));
        Assert.False(root.TryGetProperty(new byte[] { 0xFF }, out _));
        Assert.Equal(JsonValueKind.Null, root.GetProperty("�"u8).ValueKind);
        Assert.Equal(1L, root.GetProperty("").GetInt64());
    }

    [Fact]
    public void NumericKindsAndOutOfRangeReadsAreDistinct()
    {
        var root = SimdJsonDocument.Parse("[-1,1,18446744073709551615,2.0]"u8).Root;
        var numbers = root.EnumerateArray().ToArray();
        Assert.Equal(SimdJsonNumberKind.Int64, numbers[0].NumberKind);
        Assert.Equal(1UL, numbers[1].GetUInt64());
        Assert.Equal(SimdJsonNumberKind.UInt64, numbers[2].NumberKind);
        Assert.Equal(ulong.MaxValue, numbers[2].GetUInt64());
        Assert.Equal((double)ulong.MaxValue, numbers[2].GetDouble());
        Assert.Equal(SimdJsonNumberKind.Double, numbers[3].NumberKind);
        Assert.Throws<OverflowException>(() => numbers[0].GetUInt64());
        Assert.Throws<OverflowException>(() => numbers[2].GetInt64());
        Assert.Throws<InvalidOperationException>(() => numbers[3].GetInt64());
        Assert.Throws<InvalidOperationException>(() => root.GetString());
    }

    [Fact]
    public void WriterHandlesDeepSubtreesAndPreservesDoubleKindsAndBits()
    {
        const int depth = 1100;
        var contents = new string('[', depth) + """{"k":-0.0,"k":2.0,"k":5e-324,"k":"\n"}""" + new string(']', depth);
        var document = SimdJsonDocument.Parse(Encoding.UTF8.GetBytes(contents), maxDepth: depth + 1);
        var output = new ArrayBufferWriter<byte>();
        using (var writer = new Utf8JsonWriter(output, new JsonWriterOptions { MaxDepth = depth + 1 }))
            document.WriteTo(writer);

        var item = SimdJsonDocument.Parse(output.WrittenSpan, maxDepth: depth + 1).Root;
        for (int i = 0; i < depth; i++)
            item = Assert.Single(item.EnumerateArray());
        var properties = item.EnumerateObject().ToArray();
        Assert.All(properties, property => Assert.Equal("k", property.Name));
        Assert.All(properties[..3], property => Assert.Equal(SimdJsonNumberKind.Double, property.Value.NumberKind));
        Assert.Equal(long.MinValue, BitConverter.DoubleToInt64Bits(properties[0].Value.GetDouble()));
        Assert.Equal(2.0, properties[1].Value.GetDouble());
        Assert.Equal(double.Epsilon, properties[2].Value.GetDouble());
        Assert.Equal("\n", properties[3].Value.GetString());

        var subtree = new ArrayBufferWriter<byte>();
        using (var writer = new Utf8JsonWriter(subtree))
            properties[1].Value.WriteTo(writer);
        Assert.Equal("2.0", Encoding.UTF8.GetString(subtree.WrittenSpan));
    }

    [Fact]
    public void ThrowingAndTryParseShareDiagnostics()
    {
        byte[] invalid = "[1,]"u8.ToArray();
        Assert.False(SimdJsonDocument.TryParse(invalid, out var document, out var error));
        Assert.Null(document);
        Assert.Equal(new SimdJsonError(SimdJsonErrorCode.InvalidSyntax, 3), error);
        Assert.Equal(error, Assert.Throws<SimdJsonException>(() => SimdJsonDocument.Parse(invalid)).Error);
        Assert.Throws<ArgumentOutOfRangeException>(() => SimdJsonDocument.Parse("1"u8, maxDepth: 0));
    }
}
