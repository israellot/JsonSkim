using System.Text;
using Xunit;

namespace IsraelLot.SimdJson.Tests;

public class AllocationOwnershipTests
{
    [Fact]
    public void RetainedSubtreesSurviveConcurrentReuseOfParseBuffers()
    {
        var retained = new SimdJsonElement[32];
        var labels = Enumerable.Range(0, retained.Length)
            .Select(i => new string((char)('A' + i % 26), 1500 + i))
            .ToArray();

        Parallel.For(0, retained.Length, new ParallelOptions { MaxDegreeOfParallelism = 4 }, i =>
        {
            string values = string.Join(',', Enumerable.Range(i, 150 + i));
            string json = $$$"""{"item":{"label":"{{{labels[i]}}}\u0000\uD83D\uDE80","values":[{{{values}}}]}}""";
            byte[] utf8 = Encoding.UTF8.GetBytes(json);
            retained[i] = SimdJsonDocument.Parse(utf8).Root.GetProperty("item"u8);
            Array.Clear(utf8);
        });

        for (int i = 0; i < retained.Length; i++)
        {
            Assert.Equal(labels[i] + "\0🚀", retained[i].GetProperty("label"u8).GetString());
            Assert.Equal(Enumerable.Range(i, 150 + i).Select(number => (long)number),
                retained[i].GetProperty("values"u8).EnumerateArray().Select(item => item.GetInt64()));
        }
    }

    [Fact]
    public void DeepPartialDocumentsFailCleanlyBeforeSuccessfulReuse()
    {
        const int depth = 513;
        string open = new('[', depth);
        string text = new('x', 8193);
        byte[] truncated = Encoding.UTF8.GetBytes(open + "\"" + text + "\\uD800");
        Assert.False(SimdJsonDocument.TryParse(truncated, out var document, out var error));
        Assert.Null(document);
        Assert.Equal(new SimdJsonError(SimdJsonErrorCode.InvalidString, truncated.Length), error);

        byte[] valid = Encoding.UTF8.GetBytes(open + "\"" + text + "\"" + new string(']', depth));
        var element = SimdJsonDocument.Parse(valid).Root;
        for (int i = 0; i < depth; i++)
            element = Assert.Single(element.EnumerateArray());
        Assert.Equal(text, element.GetString());
    }
}
