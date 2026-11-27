using System.Globalization;
using System.Text;
using System.Text.Json;
using Xunit;

namespace JsonSkim.Tests;

public class NumberGrammarTests
{
    internal sealed record Numbers(double Value, int After);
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

    [Theory]
    [InlineData("0")]
    [InlineData("-0")]
    [InlineData("7")]
    [InlineData("-1234567890123456789")]
    [InlineData("0.000001")]
    [InlineData("123456789.987654321")]
    [InlineData("2E0")]
    [InlineData("-1.5e+12")]
    [InlineData("1E-09")]
    public void NumberEndsAtTheNextDelimiter(string token)
    {
        // Exercise selected conversion and the validating skip with the same token.
        var bytes = Encoding.UTF8.GetBytes(
            $"{{\"Value\":{token},\"ignore\":{token} ,\"array\":[12345678901234567890,7,8,{token}],\"After\":42}}");
        var expected = new Numbers(double.Parse(token, CultureInfo.InvariantCulture), 42);
        Assert.Equal(expected, JsonSkimParser.Deserialize<Numbers>(bytes));
        using var stream = new OneByteStream(bytes);
        Assert.Equal(expected, JsonSkimParser.Deserialize<Numbers>(stream));
    }

    [Theory]
    [InlineData("-", 1)]
    [InlineData("+1", 0)]
    [InlineData(".1", 0)]
    [InlineData("--1", 1)]
    [InlineData("00", 1)]
    [InlineData("-01", 2)]
    [InlineData("1.", 2)]
    [InlineData("1.e2", 2)]
    [InlineData("1.2.3", 3)]
    [InlineData("1e2e3", 3)]
    [InlineData("12x", 2)]
    [InlineData("1e", 2)]
    [InlineData("1E+", 3)]
    [InlineData("1e-", 3)]
    [InlineData("1e+-2", 3)]
    [InlineData("12345678901234567890e.", 21)]
    public void InvalidNumberReportsItsFirstSyntaxError(string token, int relativeOffset)
    {
        var contexts = new (string Prefix, string Suffix)[]
        {
            ("", ""),
            ("{\"Value\":", ",\"After\":42}"),
            ("{\"ignore\":", ",\"After\":42}"),
            ("{\"ignore\":[12345678901234567890,7,8,", "],\"After\":42}")
        };
        foreach (var (prefix, suffix) in contexts)
        {
            string json = prefix + token + suffix;
            byte[] bytes = Encoding.UTF8.GetBytes(json);
            var expected = $"Unexpected JSON at byte {prefix.Length + relativeOffset}.";
            using var stream = new OneByteStream(bytes);
            if (prefix.Length == 0)
            {
                Assert.Equal(expected, Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<double>(bytes)).Message);
                Assert.Equal(expected, Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<double>(stream)).Message);
            }
            else
            {
                Assert.Equal(expected, Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<Numbers>(bytes)).Message);
                Assert.Equal(expected, Assert.Throws<JsonException>(() => JsonSkimParser.Deserialize<Numbers>(stream)).Message);
            }
        }
    }

    private sealed class OneByteStream(byte[] input) : MemoryStream(input)
    {
        public override int Read(byte[] buffer, int offset, int count) =>
            base.Read(buffer, offset, Math.Min(count, 1));
    }
}
