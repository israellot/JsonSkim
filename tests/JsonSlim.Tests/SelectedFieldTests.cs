using System.Text;
using System.Text.Json;
using Xunit;

namespace JsonSlim.Tests;

public class SelectedFieldTests
{
    [Fact]
    public void ScalarFormatsMatchFramework()
    {
        byte[] input = """
            {"B":255,"SB":-128,"I16":-32768,"U16":65535,"F32":-0.0,
             "Money":79228162514264337593543950335,"Key":"\u0037d834b7e-985a-406d-9b66-10c0e35f13ae",
             "Time":"2024-02-29\u005412:34:56.1234567Z","WithOffset":"2024-02-29T12:34:56.0000123+05:30",
             "Binary":"AP\u0038B","Bytes":[0,255],"MaybeBytes":[0,null,255],"Values":[null,0.1000000000000000000000000001]}
            """u8.ToArray();
        var expected = JsonSerializer.Deserialize<ScalarFields>(input)!;
        var actual = JsonSlimParser.Deserialize<ScalarFields>(input)!;
        Assert.Equal(expected.B, actual.B);
        Assert.Equal(expected.SB, actual.SB);
        Assert.Equal(expected.I16, actual.I16);
        Assert.Equal(expected.U16, actual.U16);
        Assert.Equal(BitConverter.SingleToInt32Bits(expected.F32), BitConverter.SingleToInt32Bits(actual.F32));
        Assert.Equal(decimal.MaxValue, actual.Money);
        Assert.Equal(expected.Key, actual.Key);
        Assert.Equal(expected.Time.ToBinary(), actual.Time.ToBinary());
        Assert.True(expected.WithOffset.EqualsExact(actual.WithOffset));
        Assert.Equal(new byte[] { 0, 255, 1 }, actual.Binary);
        Assert.Equal(expected.Bytes, actual.Bytes);
        Assert.Equal(expected.MaybeBytes, actual.MaybeBytes);
        Assert.Equal(expected.Values, actual.Values);
    }

    [Fact]
    public void NullBase64StringLeavesTheByteArrayNull() =>
        Assert.Null(JsonSlimParser.Deserialize<ScalarFields>("""{"Binary":null}"""u8)!.Binary);

    [Fact]
    public void SingleOverflowBecomesInfinity() =>
        Assert.True(float.IsPositiveInfinity(JsonSlimParser.Deserialize<ScalarFields>("""{"F32":1e40}"""u8)!.F32));

    [Theory]
    [InlineData("""{"B":256}""")]
    [InlineData("""{"SB":-129}""")]
    [InlineData("""{"I16":32768}""")]
    [InlineData("""{"U16":-1}""")]
    [InlineData("""{"F32":"NaN"}""")]
    [InlineData("""{"Money":79228162514264337593543950336}""")]
    [InlineData("""{"Key":"not-a-guid"}""")]
    [InlineData("""{"Time":"2024-02-30T00:00:00"}""")]
    [InlineData("""{"WithOffset":"2024-02-29T00:00:00+15:00"}""")]
    [InlineData("""{"Binary":"!!!!"}""")]
    [InlineData("""{"Binary":[0,255]}""")]
    public void InvalidScalarIsRejectedByBothReaders(string json)
    {
        var data = Encoding.UTF8.GetBytes(json);
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<ScalarFields>(data));
        Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<ScalarFields>(data));
    }

    [Fact]
    public void SelectedFieldsMatchFrameworkAndSurviveInputReuse()
    {
        byte[] source = """
            {
                "unknown":{"skip":[{"id":true},false,null,18446744073709551616]},
                "Id":0,"\u0049d":-2147483648,"Unsigned":4294967295,"Large":18446744073709551615,
                "points":[{"Value":-0.0,"_note":"a\n🚀","Other":[[]]},null,{}],
                "Numbers":[null,-9223372036854775808,7],"Flag":true,
                "Ignored":"not a number","more":[{"points":false}]
            }
            """u8.ToArray();
        var reference = JsonSerializer.Deserialize<SampleRecord>(source)!;
        var result = JsonSlimParser.Deserialize<SampleRecord>(source)!;
        Array.Clear(source);

        Assert.Equal(reference.Id, result.Id);
        Assert.Equal(uint.MaxValue, result.Unsigned);
        Assert.Equal(ulong.MaxValue, result.Large);
        Assert.True(result.Flag);
        Assert.Equal(reference.Numbers, result.Numbers);
        Assert.Equal("missing", result.Default);
        Assert.Equal(17, result.Ignored);
        Assert.Equal(3, result.Points!.Length);
        Assert.Null(result.Points[1]);
        Assert.Equal("a\n🚀", result.Points[0]!.Note);
        Assert.Equal(long.MinValue, BitConverter.DoubleToInt64Bits(result.Points[0]!.Value));
        Assert.Null(result.Points[2]!.Note);
        Assert.Equal(JsonSerializer.Serialize(reference), JsonSerializer.Serialize(result));
    }

    [Fact]
    public void NullRootReturnsNull()
    {
        Assert.Null(JsonSlimParser.Deserialize<SampleRecord>(" null "u8));
        Assert.Null(JsonSlimParser.Deserialize<SamplePoint>("null"u8));
    }

    [Fact]
    public void DuplicateMembersUseTheLastValue()
    {
        var result = JsonSlimParser.Deserialize<SampleRecord>(
            """{"points":[null],"points":null,"Numbers":[1],"Numbers":[],"Flag":false,"Default":null}"""u8)!;
        Assert.Null(result.Points);
        Assert.Empty(result.Numbers!);
        Assert.False(result.Flag);
        Assert.Null(result.Default);
    }

    [Fact]
    public void EscapedAndLiteralBackslashNamesAreDistinct()
    {
        var result = JsonSlimParser.Deserialize<SampleRecord>(
            """{"a\n":1,"a\\n":2,"a\u000a":3,"a\u005cn":4,"s\u00e9":5}"""u8)!;
        Assert.Equal(3, result.Newline);
        Assert.Equal(4, result.BackslashN);
        Assert.Equal(5, result.Accent);
    }

    [Theory]
    [InlineData("""{"Id":"3"}""")]
    [InlineData("""{"Large":18446744073709551616}""")]
    [InlineData("""{"points":[{"Value":true}]}""")]
    [InlineData("""{"Id":0,"unknown":{"skip":[true,,null]}}""")]
    [InlineData("""{"unknown":[{"x":[false,]}],"Id":0}""")]
    [InlineData("""{"unknown":{"x":"\uD800"}}""")]
    [InlineData("""{"unknown":0e+}""")]
    [InlineData("""{"Id":1} null""")]
    [InlineData("""{"Id":1,}""")]
    public void RejectsMalformedInputAndWrongMemberTypes(string json)
    {
        Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<SampleRecord>(Encoding.UTF8.GetBytes(json)));
    }

    [Theory]
    [InlineData("""{"points":[{}]}""")]
    [InlineData("""{"other":[{}]}""")]
    public void EnforcesConfiguredDepthInSelectedAndSkippedSubtrees(string json)
    {
        byte[] data = Encoding.UTF8.GetBytes(json);
        Assert.NotNull(JsonSlimParser.Deserialize<SampleRecord>(data, 3));
        Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<SampleRecord>(data, 2));
    }

    [Fact]
    public void InvalidUtf8InASkippedStringIsRejected()
    {
        byte[] invalidUtf8 = [.. """{"other":"a"""u8, 0xff, 0x22, 0x7d];
        Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<SampleRecord>(invalidUtf8));
    }

    [Fact]
    public void MaxDepthMustBePositive() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => JsonSlimParser.Deserialize<SampleRecord>("{}"u8, 0));
}
