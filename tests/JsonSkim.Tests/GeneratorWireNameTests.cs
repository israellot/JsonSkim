using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace JsonSkim.Tests;

public partial class GeneratorDiagnosticTests
{
    [Theory]
    [InlineData(@"\uD800")]
    [InlineData(@"\uDFFF")]
    [InlineData(@"left\uD800x")]
    [InlineData(@"x\uDC00right")]
    [InlineData(@"\uD800\uD800\uDC00")]
    public void UnpairedSurrogateReportsOneErrorAtTheSharedMember(string wireName)
    {
        string source = $$"""
            using System.Text.Json.Serialization;
            using JsonSkim;
            [assembly: JsonSkimSerializable(typeof(Bad<int>))]
            public class Bad<T> { [JsonPropertyName("{{wireName}}")] public int Broken { get; set; } }
            public record Envelope(Bad<string> Child);
            public class Consumer
            {
                public static Bad<int> Direct() => JsonSkimParser.Deserialize<Bad<int>>("{}");
                public static Envelope Nested() => JsonSkimParser.Deserialize<Envelope>("{}");
                public static int Valid() => JsonSkimParser.Deserialize<int>("42");
            }
            """;
        var (output, diagnostics) = Generate(source);
        var error = Assert.Single(diagnostics);
        Assert.Equal("JSONSKIM026", error.Id);
        Assert.Equal("Consumer.cs", error.Location.SourceTree!.FilePath);
        Assert.Equal("Broken", SourceAt(error.Location));
        Assert.Contains("unpaired UTF-16 surrogate", error.GetMessage());
        using var image = new MemoryStream();
        var emit = output.Emit(image);
        Assert.True(emit.Success, string.Join(Environment.NewLine, emit.Diagnostics));
        Assert.Equal(42, Assembly.Load(image.ToArray()).GetType("Consumer")!.GetMethod("Valid")!.Invoke(null, null));
    }

    [Fact]
    public void EachMalformedWireNameGetsItsOwnMemberDiagnostic()
    {
        var (output, diagnostics) = Generate("""
            using System.Text.Json.Serialization;
            using JsonSkim;
            [JsonSkimSerializable] public class Bad
            {
                [JsonPropertyName("\uD800")] public int First { get; init; }
                [JsonInclude, JsonPropertyName("\uD800")] public int Second;
            }
            """);
        Assert.Equal(new[] { "First", "Second" }, diagnostics.Select(d => SourceAt(d.Location)).Order());
        Assert.All(diagnostics, d => Assert.Equal("JSONSKIM026", d.Id));
        Assert.DoesNotContain(output.GetDiagnostics(), d => d.Severity == DiagnosticSeverity.Error);
    }

    [Fact]
    public void InvalidNameInACompilationReferenceReportsAtTheConsumerRoot()
    {
        var external = CSharpCompilation.Create("ExternalModels", [CSharpSyntaxTree.ParseText("""
            using System.Text.Json.Serialization;
            namespace External;
            public class Item { [JsonPropertyName("\uD800")] public int Value { get; set; } }
            """, path: "External.cs")], References, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        var consumer = CSharpSyntaxTree.ParseText("""
            [assembly: JsonSkim.JsonSkimSerializable(typeof(int))]
            [assembly: JsonSkim.JsonSkimSerializable(typeof(External.Item))]
            [assembly: JsonSkim.JsonSkimSerializable(typeof(External.Item[]))]
            """, path: "Consumer.cs");
        var input = ConsumerCompilation(consumer).AddReferences(external.ToMetadataReference());
        TrackingDriver().RunGeneratorsAndUpdateCompilation(input, out var output, out var diagnostics);
        var error = Assert.Single(diagnostics);
        Assert.Equal("JSONSKIM026", error.Id);
        Assert.Same(consumer, error.Location.SourceTree);
        Assert.Contains("typeof(External.Item", SourceAt(error.Location));
        Assert.Contains("External.Item.Value", error.GetMessage());
        Assert.DoesNotContain(output.GetDiagnostics(), d => d.Severity == DiagnosticSeverity.Error);
    }

    [Fact]
    public void OtherReferencedContractErrorsKeepForeignTreesOutOfRelatedLocations()
    {
        var external = CSharpCompilation.Create("ExternalModels", [CSharpSyntaxTree.ParseText(
            "namespace External; public class Item { public required int Id; }", path: "External.cs")],
            References, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        var consumer = CSharpSyntaxTree.ParseText("""
            public class Consumer
            {
                static External.Item Bad() => JsonSkimParser.Deserialize<External.Item>("{}");
                static int Good() => JsonSkimParser.Deserialize<int>("42");
            }
            """, path: "Consumer.cs");
        var input = ConsumerCompilation(consumer).AddReferences(external.ToMetadataReference());
        TrackingDriver().RunGeneratorsAndUpdateCompilation(input, out var output, out var diagnostics);
        var error = Assert.Single(diagnostics);
        Assert.Equal("JSONSKIM013", error.Id);
        Assert.Same(consumer, error.Location.SourceTree);
        Assert.Empty(error.AdditionalLocations);
        Assert.DoesNotContain(output.GetDiagnostics(), d => d.Severity == DiagnosticSeverity.Error);
    }

    [Fact]
    public void EditingANameRediagnosesTheCurrentMemberAndRestoresItsDecoder()
    {
        const string model = """
            using System.Text.Json.Serialization;
            [JsonSkim.JsonSkimSerializable] public record Item([property: JsonPropertyName(Names.Key)] int Id);
            """;
        SyntaxTree Names(string key) => CSharpSyntaxTree.ParseText(
            $"internal static class Names {{ public const string Key = \"{key}\"; }}", path: "Names.cs");
        var declaration = CSharpSyntaxTree.ParseText(model, path: "Item.cs");
        var names = Names("original");
        var input = ConsumerCompilation(declaration, names);
        var driver = TrackingDriver().RunGenerators(input);
        Assert.Empty(driver.GetRunResult().Diagnostics);

        var broken = Names(@"\uDC00");
        input = input.ReplaceSyntaxTree(names, broken);
        driver = driver.RunGenerators(input);
        var error = Assert.Single(driver.GetRunResult().Diagnostics);
        Assert.Equal("JSONSKIM026", error.Id);
        Assert.Equal("Id", SourceAt(error.Location));

        var moved = CSharpSyntaxTree.ParseText("\n" + model, path: "Item.cs");
        input = input.ReplaceSyntaxTree(declaration, moved);
        driver = driver.RunGenerators(input);
        error = Assert.Single(driver.GetRunResult().Diagnostics);
        Assert.Same(moved, error.Location.SourceTree);

        driver = driver.RunGeneratorsAndUpdateCompilation(input.ReplaceSyntaxTree(broken, Names("repaired")),
            out var output, out var diagnostics);
        Assert.Empty(diagnostics);
        Assert.Contains("\"repaired\"u8", Assert.Single(driver.GetRunResult().GeneratedTrees).GetText().ToString());
        Assert.DoesNotContain(output.GetDiagnostics(), d => d.Severity == DiagnosticSeverity.Error);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(32)]
    public void ValidSurrogatePairsMatchLiteralAndEscapedJsonOnBothReaders(int extraMembers)
    {
        string padding = string.Join("\n", Enumerable.Range(0, extraMembers).Select(i => $"public int P{i} {{ get; set; }}"));
        var consumer = CompileConsumer($$"""
            using System.IO;
            using System.Text;
            using System.Text.Json.Serialization;
            public class Item
            {
                [JsonPropertyName("key\uD83D\uDE80")] public int Id { get; set; }
                {{padding}}
            }
            public static class Consumer
            {
                public static int Read(string json, bool stream)
                {
                    var bytes = Encoding.UTF8.GetBytes(json);
                    using var input = new MemoryStream(bytes);
                    return (stream ? JsonSkimParser.Deserialize<Item>(input) : JsonSkimParser.Deserialize<Item>(bytes)).Id;
                }
            }
            """);
        var read = consumer.GetMethod("Read")!.CreateDelegate<Func<string, bool, int>>();
        foreach (bool stream in new[] { false, true })
        {
            Assert.Equal(17, read("""{"key🚀":17}""", stream));
            Assert.Equal(23, read("""{"key\uD83D\uDE80":23}""", stream));
        }
    }
}
