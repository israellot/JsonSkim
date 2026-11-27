using System.Text;
using Xunit;

namespace IsraelLot.SimdJson.Tests;

public class ScannerTests
{
    [Fact]
    public void IndexesIgnorePunctuationInsideStrings()
    {
        var indexes = Scan("""[ "a:[]",true , -32]"""u8);
        Assert.Equal(new[] { 0, 2, 8, 9, 14, 16, 19 }, indexes);
    }

    [Fact]
    public void DispatchMatchesScalarAcrossOffsetsBlockBoundariesAndTails()
    {
        const string alphabet = "\t\r\n abc123[]{}:,\"";
        var random = new Random(0x79F4);
        for (int length = 0; length <= 260; length++)
        {
            // Exercise dense punctuation and arbitrary bytes as well as sparse escape runs.
            for (int variant = 0; variant < 5; variant++)
            {
                int alignment = random.Next(64);
                var data = new byte[alignment + length + 1];
                random.NextBytes(data);
                var slice = data.AsSpan(alignment, length);
                if (variant != 0)
                {
                    for (int i = 0; i < slice.Length; i++)
                        slice[i] = (byte)alphabet[random.Next(alphabet.Length)];
                    if (variant == 2 && length > 64) slice[63] = (byte)'\\';
                    if (variant == 3 && length > 128) slice.Slice(62, 66).Fill((byte)'\\');
                    if (variant == 4 && length > 63) slice[..63].Fill((byte)'z');
                }
                Assert.Equal(Scan(slice, ScannerBackend.Scalar), Scan(slice));
            }
        }
    }

    [Fact]
    public void EveryByteHasTheSameClassificationAsScalar()
    {
        var bytes = new byte[192];
        for (int value = 0; value < 256; value++)
        {
            for (int position = 0; position < 64; position++)
            {
                Array.Fill(bytes, (byte)'a');
                bytes[64 + position] = (byte)value;
                Assert.Equal(Scan(bytes, ScannerBackend.Scalar), Scan(bytes));
            }
        }
    }

    [Fact]
    public void QuotesAndEscapedUnicodeAcrossEveryLane()
    {
        for (int offset = 0; offset < 128; offset++)
        {
            string text = new string('x', offset);
            byte[] bytes = Encoding.UTF8.GetBytes("[\"" + text + "\\\":,[]\\\\\\uD83D\\uDE80\",42]");
            var items = SimdJsonDocument.Parse(bytes).Root.EnumerateArray();
            Assert.True(items.MoveNext());
            Assert.Equal(text + "\":,[]\\🚀", items.Current.GetString());
            Assert.True(items.MoveNext());
            Assert.Equal(42L, items.Current.GetInt64());
            Assert.False(items.MoveNext());
        }
    }

    [Fact]
    public void AllOffsetsSurviveRepeatedBufferGrowth()
    {
        var bytes = new byte[2051];
        Array.Fill(bytes, (byte)',');
        var expected = Enumerable.Range(0, bytes.Length).ToArray();
        Assert.Equal(expected, Scan(bytes, ScannerBackend.Scalar));
        Assert.Equal(expected, Scan(bytes));
    }

    [Fact]
    public void BackslashRunsCarryAcrossBlocksInsideAndOutsideStrings()
    {
        for (int lane = 0; lane < 64; lane++)
        {
            foreach (int run in new[] { 1, 2, 3, 63, 64, 65, 127, 128, 129 })
            {
                string slashes = new string('\\', run);
                foreach (string opening in new[] { "[\"", "[" })
                {
                    // Outside a string a backslash never escapes the following quote.
                    string sample = opening + new string('x', lane) + slashes + "\"{},[]\"" + new string('y', 64) + "\"]";
                    byte[] data = Encoding.UTF8.GetBytes(sample);
                    Assert.Equal(Scan(data, ScannerBackend.Scalar), Scan(data));
                }
            }
        }
    }

    private static int[] Scan(ReadOnlySpan<byte> bytes, ScannerBackend? backend = null)
    {
        Span<int> initial = stackalloc int[StructuralIndex.StackCapacity];
        var offsets = new ScratchBuffer<int>(initial);
        try
        {
            StructuralIndex.Build(bytes, ref offsets, backend ?? StructuralIndex.ActiveBackend);
            return offsets.WrittenSpan.ToArray();
        }
        finally
        {
            offsets.Dispose();
        }
    }
}
