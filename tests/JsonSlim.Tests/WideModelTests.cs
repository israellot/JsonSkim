using Xunit;

namespace JsonSlim.Tests;

public class WideModelTests
{
    [Fact]
    public void WideStrictReaderVerifiesWholeKeysAndDecodesEquivalentNames()
    {
        var model = JsonSlimParser.Deserialize<ManyFields>("""{"":5,"m\u00e9tricA":23,"métricX":42,"Field62":1,"FielX62":17,"field62":18,"Field\u00362":9,"Field00":4}"""u8)!;
        Assert.Equal(5, model.Field64);
        Assert.Equal(23, model.Field63);
        Assert.Equal(9, model.Field62);
        Assert.Equal(-1, model.Field0);
        Assert.Equal(-1, model.Field60);
    }
}
