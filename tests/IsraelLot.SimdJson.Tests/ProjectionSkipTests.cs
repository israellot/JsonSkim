using System.Text;
using System.Text.Json;
using Xunit;

namespace IsraelLot.SimdJson.Tests;

public class ProjectionSkipTests
{
    [Theory]
    [InlineData("-0.125e+3,[]", true)]
    [InlineData("[],[[],[-2E-03]],7", true)]
    [InlineData("1, \"x\",{\"n\":[false,null]}", true)]
    [InlineData("1,]", false)]
    [InlineData("[0,]", false)]
    [InlineData("1 2", false)]
    [InlineData("-01", false)]
    [InlineData("1.0.0", false)]
    [InlineData("1e+", false)]
    [InlineData("1,{1:null}", false)]
    public void NumericArrayValidationAndMixedValueFallback(string suffix, bool valid)
    {
        var json = Encoding.UTF8.GetBytes("[[1.23456789012345,-9.87654321098765]," + suffix + "]");
        Assert.Equal(valid, Accepts(json));
    }

    [Fact]
    public void SkippingNumbersChecksEveryByteOfLongDigitRuns()
    {
        byte[] bytes = "[[-10.1234567890123456789012345,2],3]"u8.ToArray();
        Assert.True(Accepts(bytes));
        for (int i = 6; i < 26; i++)
        {
            byte digit = bytes[i];
            bytes[i] = (byte)'x';
            Assert.False(Accepts(bytes));
            bytes[i] = digit;
        }
    }

    [Fact]
    public void TruncatedUnpaddedNumbersStopAtTheSpanBoundary()
    {
        ReadOnlySpan<byte> number = "-12345678901234567.123456789012345678e-123456789012345678"u8;
        byte[] storage = new byte[number.Length + 32];
        for (int offset = 0; offset < 16; offset++)
        {
            number.CopyTo(storage.AsSpan(offset));
            for (int length = 0; length <= number.Length; length++)
            {
                // Each prefix ending in a digit is a complete number. The rest of
                // the backing array is outside the input even if it contains digits.
                bool valid = length != 0 && number[length - 1] is >= (byte)'0' and <= (byte)'9';
                Assert.Equal(valid, Accepts(storage.AsSpan(offset, length)));
            }
        }
    }

    [Fact]
    public void CompactArrayDepthIncludesTheProjectedParent()
    {
        byte[] input = """{"skip":[[[[[[123456789012345678901234567890]]]]]],"next":5}"""u8.ToArray();
        ReadSibling(input, maxDepth: 7);
        Assert.Throws<JsonException>(() => ReadSibling(input, maxDepth: 6));
    }

    [Fact]
    public void StringEventsAcrossEveryVectorLaneValidateAndReachTheNextMember()
    {
        for (int offset = 0; offset < 64; offset++)
        {
            // A quote, an escaped quote, a Unicode escape and another property name
            // move across the scanner's 64-byte boundaries as the first string grows.
            string json = "{\"skip\":[\"" + new string('a', 64 + offset)
                + """\",\u0041","b"],"next":5}""";
            byte[] bytes = Encoding.UTF8.GetBytes(json);
            ReadSibling(bytes, maxDepth: 2);
            bytes[bytes.AsSpan().IndexOf("\\u0041"u8)] = 0x1f;
            Assert.False(Accepts(bytes));
        }
    }

    [Fact]
    public void DeepMixedContainersPreserveTheirClosingKindsAcrossStackSpills()
    {
        const int levels = 113;
        var text = new StringBuilder();
        for (int i = 0; i < levels; i++)
            text.Append(i % 2 == 0 ? "{\"k\":" : "[");
        text.Append("true");
        int endOfLeaf = text.Length;
        for (int i = levels - 1; i >= 0; i--)
            text.Append(i % 2 == 0 ? '}' : ']');

        byte[] bytes = Encoding.UTF8.GetBytes(text.ToString());
        Assert.True(Accepts(bytes, levels));
        Assert.False(Accepts(bytes, levels - 1));
        for (int i = endOfLeaf; i < bytes.Length; i++)
        {
            bytes[i] ^= 0x20; // interchange ] and }
            Assert.False(Accepts(bytes, levels));
            bytes[i] ^= 0x20;
        }
    }

    private static void ReadSibling(byte[] input, int maxDepth)
    {
        var reader = new ProjectionReader(input, maxDepth);
        reader.BeginObject();
        Assert.True(reader.HasMembers((byte)'}'));
        var name = reader.ReadPropertyName(out _);
        Assert.True(name.SequenceEqual("skip"u8));
        reader.SkipValue();
        Assert.True(reader.MoreMembers((byte)'}'));
        name = reader.ReadPropertyName(out _);
        Assert.True(name.SequenceEqual("next"u8));
        Assert.Equal(5, reader.ReadInt32());
        Assert.False(reader.MoreMembers((byte)'}'));
        reader.Complete();
    }

    private static bool Accepts(ReadOnlySpan<byte> input, int maxDepth = 64)
    {
        try
        {
            var reader = new ProjectionReader(input, maxDepth);
            reader.SkipValue();
            reader.Complete();
            return true;
        }
        catch (JsonException) { return false; }
    }
}
