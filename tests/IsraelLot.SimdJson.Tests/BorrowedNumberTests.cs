using System.Buffers;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Xunit;

namespace IsraelLot.SimdJson.Tests;

public class BorrowedNumberTests
{
    [Fact]
    public void NumberKindLeavesOrdinaryTokensAsBorrowedInputSlices()
    {
        byte[] bytes = [0xff, .. "\uFEFF[ -27, 18446744073709551615, 3.5e-2 ]"u8, 0xff];
        using var document = SimdJsonDocument.ParseBorrowed(bytes.AsMemory(1, bytes.Length - 2));
        var items = document.Root.EnumerateArray().ToArray();
        var cases = new[]
        {
            ("-27", TapeKind.BorrowedInt64, SimdJsonNumberKind.Int64),
            ("18446744073709551615", TapeKind.BorrowedUInt64, SimdJsonNumberKind.UInt64),
            ("3.5e-2", TapeKind.BorrowedDouble, SimdJsonNumberKind.Double)
        };
        for (int i = 0; i < cases.Length; i++)
        {
            var (text, tapeKind, numberKind) = cases[i];
            byte[] token = Encoding.ASCII.GetBytes(text);
            int offset = bytes.AsSpan().IndexOf(token);
            var entry = document.Entry(i + 1);
            Assert.Equal(tapeKind, entry.Kind);
            Assert.Equal((long)(offset - 4), entry.Data); // excludes the prefix byte and BOM
            Assert.Equal(token.Length, entry.End);
            Assert.True(Unsafe.AreSame(ref bytes[offset], ref MemoryMarshal.GetReference(document.NumberBytes(entry))));
            Assert.Equal(numberKind, items[i].NumberKind);
            Assert.Equal(numberKind, items[i].NumberKind);
            Assert.Equal(entry, document.Entry(i + 1));
        }
    }

    [Theory]
    [InlineData("-9223372036854775809")]
    [InlineData("18446744073709551616")]
    [InlineData("-1.7976931348623159e308")]
    [InlineData("1e+9999999999999999999999")]
    public void UnreadOutOfRangeNumbersFailAtTheirOriginalByteOffset(string token)
    {
        ReadOnlySpan<byte> prefix = "\uFEFF{\"é\":[true,"u8;
        byte[] data = [0xff, .. prefix, .. Encoding.ASCII.GetBytes(token), .. "]}"u8, 0xff];
        var slice = data.AsMemory(1, data.Length - 2);
        Assert.False(SimdJsonDocument.TryParseBorrowed(slice, out var document, out var error));
        Assert.Null(document);
        Assert.Equal(new SimdJsonError(SimdJsonErrorCode.NumberOutOfRange, prefix.Length), error);
        Assert.False(SimdJsonDocument.TryParse(slice.Span, out _, out var eagerError));
        Assert.Equal(eagerError, error);
    }

    [Fact]
    public void DecimalRoundingBoundaryKeepsItsParseTimeDisposition()
    {
        // The overflow midpoint is half an ulp above the largest finite binary64.
        BigInteger midpoint = (BigInteger.One << 1024) - (BigInteger.One << 970);
        foreach (int sign in new[] { 1, -1 })
        {
            byte[] below = Encoding.ASCII.GetBytes(((midpoint - 1) * sign).ToString(CultureInfo.InvariantCulture) + ".0");
            using var document = SimdJsonDocument.ParseBorrowed(below);
            Assert.Equal(sign * double.MaxValue, document.Root.GetDouble());
            Assert.Equal(SimdJsonNumberKind.Double, document.Root.NumberKind);
            foreach (var magnitude in new[] { midpoint, midpoint + 1 })
            {
                byte[] tooLarge = Encoding.ASCII.GetBytes((magnitude * sign).ToString(CultureInfo.InvariantCulture) + ".0");
                Assert.False(SimdJsonDocument.TryParseBorrowed(tooLarge, out _, out var error));
                Assert.Equal(new SimdJsonError(SimdJsonErrorCode.NumberOutOfRange, 0), error);
            }
        }
    }

    [Fact]
    public void ExtremeExponentsAndLongMantissasMatchOwnedNumberBits()
    {
        foreach (var text in new[]
        {
            "-0", "-0.000", "0E+99999999999999999999", "-1e-99999999999999999999",
            "1E+00000000000000000000000000308", "1.7976931348623158e308", "1e-324", "5e-324",
            "0." + new string('0', 700) + "5e+701", "1" + new string('0', 700) + "e-700"
        })
        {
            byte[] data = [0xff, .. "\uFEFF["u8, .. Encoding.ASCII.GetBytes(text), .. "]"u8, 0xff];
            var input = data.AsMemory(1, data.Length - 2);
            var expected = SimdJsonDocument.Parse(input.Span).Root.EnumerateArray().Single();
            using var actual = SimdJsonDocument.ParseBorrowed(input);
            var value = actual.Root.EnumerateArray().Single();
            Assert.Equal(expected.NumberKind, value.NumberKind);
            Assert.Equal(BitConverter.DoubleToInt64Bits(expected.GetDouble()), BitConverter.DoubleToInt64Bits(value.GetDouble()));
        }
    }

    [Fact]
    public void RepeatedConcurrentReadsAndWritingPreserveNumericKinds()
    {
        byte[] bytes = "[-9223372036854775808,9223372036854775807,9223372036854775808,18446744073709551615,-0,1.00,-0.0,5e-324]"u8.ToArray();
        using var document = SimdJsonDocument.ParseBorrowed(bytes);
        var items = document.Root.EnumerateArray().ToArray();
        Parallel.For(0, 16, _ =>
        {
            Assert.Equal(long.MinValue, items[0].GetInt64());
            Assert.Equal(long.MaxValue, items[1].GetInt64());
            Assert.Equal((ulong)long.MaxValue + 1, items[2].GetUInt64());
            Assert.Equal(ulong.MaxValue, items[3].GetUInt64());
            Assert.Equal(0L, BitConverter.DoubleToInt64Bits(items[4].GetDouble()));
            Assert.Equal(SimdJsonNumberKind.Double, items[5].NumberKind);
            Assert.Equal(long.MinValue, BitConverter.DoubleToInt64Bits(items[6].GetDouble()));
            Assert.Equal(double.Epsilon, items[7].GetDouble());
        });
        Assert.Throws<OverflowException>(() => items[0].GetUInt64());
        Assert.Throws<OverflowException>(() => items[2].GetInt64());
        Assert.Throws<InvalidOperationException>(() => items[5].GetInt64());
        Assert.Equal(Write(SimdJsonDocument.Parse(bytes)), Write(document));
        document.Dispose();
        Assert.Throws<ObjectDisposedException>(() => items[0].GetInt64());
        Assert.Throws<ObjectDisposedException>(() => items[2].GetUInt64());
        Assert.Throws<ObjectDisposedException>(() => items[5].GetDouble());
    }

    private static byte[] Write(SimdJsonDocument document)
    {
        var buffer = new ArrayBufferWriter<byte>();
        using (var writer = new Utf8JsonWriter(buffer)) document.WriteTo(writer);
        return buffer.WrittenSpan.ToArray();
    }
}
