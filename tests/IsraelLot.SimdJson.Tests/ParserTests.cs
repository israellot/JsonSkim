using System.Text;
using Xunit;

namespace IsraelLot.SimdJson.Tests;

public class ParserTests
{
    [Theory]
    [InlineData("", SimdJsonErrorCode.InvalidSyntax, 0)]
    [InlineData("42x", SimdJsonErrorCode.InvalidSyntax, 2)]
    [InlineData("tru", SimdJsonErrorCode.InvalidSyntax, 3)]
    [InlineData("[false,]", SimdJsonErrorCode.InvalidSyntax, 7)]
    [InlineData("{\"a\":1,}", SimdJsonErrorCode.InvalidSyntax, 7)]
    [InlineData("01", SimdJsonErrorCode.InvalidSyntax, 1)]
    [InlineData("1e+", SimdJsonErrorCode.InvalidSyntax, 3)]
    [InlineData("18446744073709551616", SimdJsonErrorCode.NumberOutOfRange, 0)]
    [InlineData("-9223372036854775809", SimdJsonErrorCode.NumberOutOfRange, 0)]
    [InlineData("[0,1e400]", SimdJsonErrorCode.NumberOutOfRange, 3)]
    [InlineData("\"a\\q\"", SimdJsonErrorCode.InvalidString, 3)]
    [InlineData("\"\\uDC00\"", SimdJsonErrorCode.InvalidString, 3)]
    [InlineData("\"a\u0001\"", SimdJsonErrorCode.InvalidString, 2)]
    [InlineData("﻿true false", SimdJsonErrorCode.InvalidSyntax, 8)]
    public void ErrorsHaveAbsoluteOffsets(string json, SimdJsonErrorCode code, int offset)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(json);
        Assert.False(SimdJsonDocument.TryParse(bytes, out var document, out var error));
        Assert.Null(document);
        Assert.Equal(new SimdJsonError(code, offset), error);
        Assert.Equal(error, Assert.Throws<SimdJsonException>(() => SimdJsonDocument.Parse(bytes)).Error);
    }

    [Fact]
    public void InvalidUtf8InAnUnreadValueFailsDuringParse()
    {
        byte[] bytes = [.. """{"ok":1,"other":"a"""u8, 0xc3, 0x22, 0x7d];
        Assert.False(SimdJsonDocument.TryParse(bytes, out _, out var error));
        Assert.Equal(SimdJsonErrorCode.InvalidUtf8, error.Code);
        Assert.Equal(Array.IndexOf(bytes, (byte)0xc3), error.ByteOffset);
    }

    [Fact]
    public void ContainerDepthUsesAnExplicitConfigurableLimit()
    {
        byte[] bytes = Encoding.UTF8.GetBytes(new string('[', 1025) + "true" + new string(']', 1025));
        Assert.False(SimdJsonDocument.TryParse(bytes, out _, out var error));
        Assert.Equal(new SimdJsonError(SimdJsonErrorCode.DepthExceeded, 1024), error);
        Assert.True(SimdJsonDocument.TryParse(bytes.AsSpan(1, bytes.Length - 2), out _, out _));
        Assert.True(SimdJsonDocument.TryParse(bytes, out _, out _, 1025));
        Assert.Throws<ArgumentOutOfRangeException>(() => SimdJsonDocument.Parse(bytes, 0));
    }

    [Fact]
    public void AcceptsBomAndUnderflowAndKeepsNegativeZeroBits()
    {
        var document = SimdJsonDocument.Parse("\uFEFF[-0, -0.0, -1e-9999]"u8);
        var items = document.Root.EnumerateArray();
        Assert.True(items.MoveNext());
        Assert.Equal(0L, items.Current.GetInt64());
        for (int i = 0; i < 2; i++)
        {
            Assert.True(items.MoveNext());
            Assert.Equal(long.MinValue, BitConverter.DoubleToInt64Bits(items.Current.GetDouble()));
        }
        Assert.False(items.MoveNext());
    }
}
