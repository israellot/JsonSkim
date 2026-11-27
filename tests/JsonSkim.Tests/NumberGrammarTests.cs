using System.Text;
using System.Text.Json;
using Xunit;

namespace JsonSkim.Tests;

public class NumberGrammarTests
{
    internal sealed record Widths(byte? B, int I, uint U, decimal D, Int128 Wide, UInt128 UnsignedWide, DayOfWeek Day);

    [Theory]
    [InlineData("B", "256", "Byte")]
    [InlineData("I", "-2147483649", "Int32")]
    [InlineData("U", "-1", "UInt32")]
    [InlineData("D", "7.9228162514264337593543950336e28", "Decimal")]
    [InlineData("Wide", "-170141183460469231731687303715884105729", "Int128")]
    [InlineData("UnsignedWide", "340282366920938463463374607431768211456", "UInt128")]
    [InlineData("Day", "2147483648", "DayOfWeek")]
    public void OverflowNamesTheTargetAtTheStartOfTheToken(string member, string token, string target)
    {
        string prefix = $"[{{\"é€🚀\":true,\n\"{member}\":  ";
        string json = prefix + token + "}]";
        byte[] bytes = Encoding.UTF8.GetBytes(json);
        string textError = $"Number out of range for {target} at character {prefix.Length}.";
        string byteError = $"Number out of range for {target} at byte {Encoding.UTF8.GetByteCount(prefix)}.";
        Assert.Equal(textError, Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<Widths[]>(json)).Message);
        Assert.Equal(byteError, Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<Widths[]>(bytes)).Message);
        using var stream = new OneByteStream(bytes);
        Assert.Equal(byteError, Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<Widths[]>(stream)).Message);
        stream.Position = 0;
        Assert.Equal(byteError, Assert.Throws<JsonException>(() => JsonSkimParser.EnumerateArray<Widths>(stream).ToArray()).Message);
    }

    [Fact]
    public void FractionalIntegerAndMalformedExponentHaveDistinctDiagnostics()
    {
        Assert.Equal("Expected an integer for Int32 at character 1.",
            Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<int>(" 1.5")).Message);
        Assert.Equal("Unexpected JSON at character 4.",
            Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<int>(" 1e+")).Message);
    }

    private sealed class OneByteStream(byte[] input) : MemoryStream(input)
    {
        public override int Read(byte[] buffer, int offset, int count) =>
            base.Read(buffer, offset, Math.Min(count, 1));
    }
}
