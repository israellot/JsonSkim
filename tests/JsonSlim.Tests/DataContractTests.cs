using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xunit;

namespace JsonSlim.Tests;

public class DataContractTests
{
    [DataContract(Name = "ignored", Namespace = "example")]
    public class Entity<T>
    {
        [DataMember(Name = "clé", Order = 2)] private T? stored = default;
        public T? Stored => stored;
        [DataMember] public virtual int Hidden { get; set; } = -1;
        public int Omitted { get; set; } = 5;
    }

    [DataContract]
    public sealed class Row : Entity<int>
    {
        [DataMember(Name = "old"), JsonPropertyName("id")] public int Id { get; private set; }
        [DataMember(IsRequired = true)] public string? Name { get; private init; }
        [IgnoreDataMember] public override int Hidden { get; set; } = -2;
        [JsonInclude] internal int Extra { get; set; }
        [DataMember, JsonIgnore(Condition = JsonIgnoreCondition.WhenReading)] public int Skip;
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void InputsHonorTheSameContract(int mode)
    {
        Row Read(string json)
        {
            var bytes = Encoding.UTF8.GetBytes(json);
            using var stream = new MemoryStream(mode == 3 ? Encoding.UTF8.GetBytes("[" + json + "]") : bytes);
            return mode switch
            {
                0 => JsonSlimParser.Deserialize<Row>(json)!,
                1 => JsonSlimParser.Deserialize<Row>(bytes)!,
                2 => JsonSlimParser.Deserialize<Row>(stream)!,
                _ => JsonSlimParser.EnumerateArray<Row>(stream).Single()!
            };
        }

        var row = Read("""{"Extra":9,"id":1,"Name":null,"cl\u00e9":3,"Omitted":0,"Hidden":0,"Skip":4,"id":2,"old":7}""");
        Assert.Equal((2, 3, 5, -2, 9, 0), (row.Id, row.Stored, row.Omitted, row.Hidden, row.Extra, row.Skip));
        Assert.Null(row.Name);
        Assert.Contains("Name", Assert.Throws<JsonException>(() => Read("""{"name":null}""")).Message);
        Assert.Throws<JsonException>(() => Read("""{"Name":"","Omitted":[1,]}"""));
    }

    public sealed class PlainChild : Entity<long>
    {
        [DataMember(Name = "n", IsRequired = true, EmitDefaultValue = false)] private int Number { get; set; }
        public int Value => Number;
        public int Regular { get; set; }
        [IgnoreDataMember] public int Ignored { get; set; }
    }

    [Fact]
    public void StandaloneMemberPreservesPublicPropertyBinding()
    {
        var model = JsonSlimParser.Deserialize<PlainChild>("""{"n":0,"Regular":2,"Ignored":3,"Omitted":0,"clé":8}""")!;
        Assert.Equal((0, 2, 0, 5, 8L), (model.Value, model.Regular, model.Ignored, model.Omitted, model.Stored));
        Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<PlainChild>("{}"));
    }

    [DataContract]
    public record Entry([property: DataMember(Name = "id")] int Id = 42);

    [DataContract]
    public struct Packet<T>
    {
        [DataMember(Name = "rows")] private readonly T rows;
        [DataMember] public int Count { get; private set; }
        [DataMember(Name = "code")] private int code;
        [JsonConstructor] public Packet(T rows) { this.rows = rows; code = -1; }
        public readonly (T, int) Values => (rows, code);
    }

    [Fact]
    public void DeferredStructAccessorsAndReadonlyConstructorFieldUseTheOriginalInstance()
    {
        var packet = JsonSlimParser.Deserialize<Packet<Dictionary<string, Entry[]>>>(
            """{"Count":2,"code":4,"rows":{"a":[{},{"id":7}]},"code":5}""");
        var (rows, code) = packet.Values;
        Assert.Equal([42, 7], rows["a"].Select(entry => entry.Id));
        Assert.Equal((2, 5), (packet.Count, code));
    }

    [DataContract]
    public class Defaults
    {
        [SetsRequiredMembers] public Defaults() => Value = 17;
        [DataMember(IsRequired = true)] public required int Value { get; init; }
    }

    [Fact]
    public void SetsRequiredMembersOnlySatisfiesTheKeyword()
    {
        Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<Defaults>("{}"));
        Assert.Equal(0, JsonSlimParser.Deserialize<Defaults>("""{"Value":0}""")!.Value);
    }

    [DataContract]
    public sealed class HidingChild : Entity<int>
    {
        [IgnoreDataMember] public new int Hidden { get; set; } = 11;
    }

    [Fact]
    public void IgnoringANewPropertyLeavesTheBaseDataMemberAvailable()
    {
        var child = JsonSlimParser.Deserialize<HidingChild>("""{"Hidden":9}""")!;
        Assert.Equal(11, child.Hidden);
        Assert.Equal(9, ((Entity<int>)child).Hidden);
    }
}
