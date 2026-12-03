using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xunit;

namespace JsonSlim.Tests;

public class DeserializationCallbackTests
{
    public struct Item : IJsonOnDeserializing, IJsonOnDeserialized
    {
        public int Value { get; set; }
        void IJsonOnDeserializing.OnDeserializing() => Value = 20;
        void IJsonOnDeserialized.OnDeserialized() => Value++;
    }

    public sealed record Envelope(int Id) : IJsonOnDeserialized
    {
        public Item Item { get; set; }
        public int Sum { get; private set; }
        public void OnDeserialized() => Sum += Id + Item.Value;
    }

    [Fact]
    public void CallbackSeesConstructorArgumentsAndFinalSettersAcrossEntryPoints()
    {
        const string json = """{"Item":{"Value":2},"Id":7,"Item":{"Value":4}}""";
        var bytes = Encoding.UTF8.GetBytes(json);
        using var stream = new MemoryStream(bytes);
        using var array = new MemoryStream(Encoding.UTF8.GetBytes($"[{json},null]"));
        var expected = JsonSerializer.Deserialize<Envelope>(json);
        Assert.Equal(12, expected!.Sum);
        Assert.Equal(expected, JsonSlimParser.Deserialize<Envelope>(bytes));
        Assert.Equal(expected, JsonSlimParser.Deserialize<Envelope>(json));
        Assert.Equal(expected, JsonSlimParser.Deserialize<Envelope>(stream));
        Assert.Collection(JsonSlimParser.EnumerateArray<Envelope>(array),
            first => Assert.Equal(expected, first), Assert.Null);
    }

    [Fact]
    public void ExplicitStructCallbackSetsDefaultsBeforeMembersAreAssigned()
    {
        const string json = """[{},{"Value":0},null]""";
        var expected = JsonSerializer.Deserialize<Item?[]>(json);
        Assert.Equal(21, expected![0]!.Value.Value);
        Assert.Equal(1, expected[1]!.Value.Value);
        Assert.Equal(expected, JsonSlimParser.Deserialize<Item?[]>(json));
    }

    public sealed class ItemList : List<Item>, IJsonOnDeserializing, IJsonOnDeserialized
    {
        public void OnDeserializing() => Add(new Item { Value = -1 });
        public void OnDeserialized() => Add(new Item { Value = Count });
    }

    public sealed class ItemMap : Dictionary<string, ItemList>, IJsonOnDeserializing, IJsonOnDeserialized
    {
        public void OnDeserializing() => Add("items", new ItemList());
        public void OnDeserialized() => Add("copy", this["items"]);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""{"items":[]}""")]
    [InlineData("""{"items":[{"Value":8}]}""")]
    public void NamedCollectionsRunCallbacksAfterReadingEntries(string json)
    {
        var expected = JsonSerializer.Deserialize<ItemMap>(json)!;
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        var result = JsonSlimParser.Deserialize<ItemMap>(stream)!;
        Assert.Same(result["items"], result["copy"]);
        Assert.Equal<Item>(expected["copy"], result["copy"]);
    }

    [ThreadStatic] private static List<string>? events;

    public sealed class Child : IJsonOnDeserializing
    {
        public void OnDeserializing() => events!.Add("child");
    }

    public sealed class Parent(int id) : IJsonOnDeserializing, IJsonOnDeserialized
    {
        public int Id { get; } = id;
        public Child? Child { get; set { events!.Add("set"); field = value; } }
        public void OnDeserializing() => events!.Add($"start {Id}");
        public void OnDeserialized() => events!.Add("end");
    }

    [Fact]
    public void NestedCallbackOrderMatchesEachFrameworkInputPath()
    {
        const string json = """{"Child":{},"Id":7,"Child":{}}""";
        var bytes = Encoding.UTF8.GetBytes(json);
        using var frameworkStream = new MemoryStream(bytes);
        using var stream = new MemoryStream(bytes);
        using var array = new MemoryStream(Encoding.UTF8.GetBytes($"[null,{json}]"));

        var spanOrder = Trace(() => JsonSerializer.Deserialize<Parent>(bytes));
        Assert.Equal(new[] { "start 7", "child", "set", "child", "set", "end" }, spanOrder);
        Assert.Equal(spanOrder, Trace(() => JsonSlimParser.Deserialize<Parent>(bytes)));
        Assert.Equal(spanOrder, Trace(() => JsonSlimParser.Deserialize<Parent>(json)));

        var streamOrder = Trace(() => JsonSerializer.Deserialize<Parent>(frameworkStream));
        Assert.Equal(streamOrder, Trace(() => JsonSlimParser.Deserialize<Parent>(stream)));
        Assert.Equal(streamOrder, Trace(() => JsonSlimParser.EnumerateArray<Parent>(array).ToArray()));
    }

    private static string[] Trace(Action read)
    {
        events = new();
        try
        {
            read();
            return events.ToArray();
        }
        finally { events = null; }
    }

    public sealed class ThrowOnStart : IJsonOnDeserializing
    {
        public void OnDeserializing() => throw new InvalidOperationException("start");
    }

    public sealed record RequiredParent<T>([property: JsonRequired] int Id)
    {
        public List<T>? Children { get; set; }
    }

    [Fact]
    public void MissingConstructorInputAndThrowingNestedCallbacksFollowFrameworkOrder()
    {
        const string json = """{"Children":[{}]}""";
        Assert.Null(JsonSlimParser.Deserialize<ThrowOnStart>("null"));
        Assert.Throws<InvalidOperationException>(() => JsonSlimParser.Deserialize<ThrowOnStart>("{}"));
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<RequiredParent<ThrowOnStart>>(json));
        Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<RequiredParent<ThrowOnStart>>(json));
        using var frameworkStream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        Assert.Throws<InvalidOperationException>(() => JsonSerializer.Deserialize<RequiredParent<ThrowOnStart>>(frameworkStream));
        Assert.Throws<InvalidOperationException>(() => JsonSlimParser.Deserialize<RequiredParent<ThrowOnStart>>(stream));
    }

    [Fact]
    public void MissingConstructorInputPrecedesChildWithOnlyAnAfterCallbackOnSpan()
    {
        var json = """{"Children":[{"Id":1}]}"""u8.ToArray();
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<RequiredParent<RequiredRow>>(json));
        Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<RequiredParent<RequiredRow>>(json));
    }

    public sealed class RequiredRow : IJsonOnDeserialized
    {
        [JsonRequired] public int Id { get; set; }
        public void OnDeserialized() => throw new InvalidOperationException("callback");
    }

    public sealed record RequiredArgument([property: JsonRequired] int Id) : IJsonOnDeserialized
    {
        public void OnDeserialized() => throw new InvalidOperationException("callback");
    }

    [Fact]
    public void RequiredChecksFollowFrameworkConstructionOrder()
    {
        Assert.Null(JsonSlimParser.Deserialize<RequiredRow>("null"u8));
        Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<RequiredRow>("{"u8));
        Assert.Throws<InvalidOperationException>(() => JsonSerializer.Deserialize<RequiredRow>("{}"u8));
        Assert.Throws<InvalidOperationException>(() => JsonSlimParser.Deserialize<RequiredRow>("{}"u8));
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<RequiredArgument>("{}"u8));
        Assert.Throws<JsonException>(() => JsonSlimParser.Deserialize<RequiredArgument>("{}"u8));
    }
}
