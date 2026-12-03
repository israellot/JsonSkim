using System.Text.Json.Serialization;
using Xunit;

namespace JsonSlim.Tests;

public class PropertyNameTests
{
    [Fact]
    public void WideMatcherRequiresExactDecodedKeyEvenAfterACandidateHasBeenSelected()
    {
        var input = """{"":1,"métricA":4,"métricZ":33,"métricX":99,"Metric0":2,"Metric1":3,"MétricA":44,"MetriX0":17,"literal\\n":5,"literal\n":6,"m\u00e9tricA":7,"Metric2":8}"""u8;
        var model = JsonSlimParser.Deserialize<WideNames>(input)!;
        Assert.Equal((1,7,0,33,2,3,8,5,6), (model.Empty,model.A,model.B,model.Z,model.Metric0,model.Metric1,model.Metric2,model.Backslash,model.Newline));
    }
}

internal sealed class WideNames
{
    [JsonPropertyName("")] public int Empty { get; set; }
    [JsonPropertyName("métricA")] public int A { get; set; }
    [JsonPropertyName("métricB")] public int B { get; set; }
    [JsonPropertyName("métricZ")] public int Z { get; set; }
    public int Metric0 { get; set; }
    public int Metric1 { get; set; }
    public int Metric2 { get; set; }
    [JsonPropertyName("literal\\n")] public int Backslash { get; set; }
    [JsonPropertyName("literal\n")] public int Newline { get; set; }
}
