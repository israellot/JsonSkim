using System.Reflection;
using JsonSkim.Generator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace JsonSkim.Tests;

public partial class GeneratorDiagnosticTests
{
    [Fact]
    public void UnrelatedDeclarationsAndModelMethodBodiesSkipEmission()
    {
        const string source = """
            using JsonSkim;
            [JsonSkimSerializable] internal record Row(int Id)
            {
                public int Calculate() => Id;
            }
            """;
        var tree = CSharpSyntaxTree.ParseText(source);
        var input = ConsumerCompilation(tree);
        var driver = TrackingDriver().RunGenerators(input);
        Assert.Equal(IncrementalStepRunReason.New, EmissionReason(driver));

        input = input.AddSyntaxTrees(CSharpSyntaxTree.ParseText("class Unused { public string Text { get; set; } }"));
        driver = driver.RunGenerators(input);
        Assert.Equal(IncrementalStepRunReason.Cached, EmissionReason(driver));

        input = input.ReplaceSyntaxTree(tree, CSharpSyntaxTree.ParseText(source.Replace("=> Id;", "=> Id + 1;")));
        driver = driver.RunGenerators(input);
        Assert.Equal(IncrementalStepRunReason.Cached, EmissionReason(driver));
        Assert.Empty(driver.GetRunResult().Diagnostics);
    }

    [Fact]
    public void NestedMemberBindingChangesReemitAndExecuteTheUpdatedParser()
    {
        const string model = """
            using System.Text.Json.Serialization;
            internal record Root(Detail Item);
            internal class Detail { [JsonPropertyName(Names.Wire)] public int Value { get; set; } }
            public static class Consumer
            {
                public static int Read(string json) => JsonSkimParser.Deserialize<Root>(json).Item.Value;
            }
            """;
        SyntaxTree Names(string name) =>
            CSharpSyntaxTree.ParseText($"class Names {{ public const string Wire = \"{name}\"; }}");
        var names = Names("old");
        var input = ConsumerCompilation(CSharpSyntaxTree.ParseText(model), names);
        var driver = TrackingDriver().RunGenerators(input);

        // Only the referenced constant changes. The root, model and call syntax trees are unchanged.
        input = input.ReplaceSyntaxTree(names, Names("new"));
        driver = driver.RunGeneratorsAndUpdateCompilation(input, out var output, out var diagnostics);
        Assert.Empty(diagnostics);
        Assert.Equal(IncrementalStepRunReason.Modified, EmissionReason(driver));
        using var image = new MemoryStream();
        var result = output.Emit(image);
        Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
        var consumer = Assembly.Load(image.ToArray()).GetType("Consumer")!;
        var read = consumer.GetMethod("Read")!.CreateDelegate<Func<string, int>>();
        Assert.Equal(17, read("""{"Item":{"new":17,"old":5}}"""));
    }

    [Theory]
    [InlineData("public int Count { get; set; }", "public long Count { get; set; }", "ReadInt64()")]
    [InlineData("public int Count { get; set; }", "public int Count { get; init; }", "UnsafeAccessor")]
    [InlineData("public int Count { get; set; }", "public required int Count { get; set; }", "ThrowMissingProperty")]
    public void ExistingNestedModelEditsInvalidateThePlan(string before, string after, string expectedCode)
    {
        SyntaxTree Child(string member) => CSharpSyntaxTree.ParseText($"internal class Child {{ {member} }}");
        var root = CSharpSyntaxTree.ParseText("using JsonSkim; [JsonSkimSerializable] internal record Root(Child Item);");
        var original = Child(before);
        var input = ConsumerCompilation(root, original);
        var driver = TrackingDriver().RunGenerators(input);
        string oldSource = Assert.Single(driver.GetRunResult().GeneratedTrees).GetText().ToString();
        Assert.DoesNotContain(expectedCode, oldSource);

        driver = driver.RunGeneratorsAndUpdateCompilation(input.ReplaceSyntaxTree(original, Child(after)),
            out var output, out var diagnostics);
        Assert.Empty(diagnostics);
        Assert.Equal(IncrementalStepRunReason.Modified, EmissionReason(driver));
        Assert.Contains(expectedCode, Assert.Single(driver.GetRunResult().GeneratedTrees).GetText().ToString());
        Assert.DoesNotContain(output.GetDiagnostics(), d => d.Severity == DiagnosticSeverity.Error);
    }

    [Fact]
    public void MovingAnInvalidRootRefreshesDiagnosticsWithoutEmittingTheValidParser()
    {
        const string source = """
            class Consumer
            {
                static int Good() => JsonSkimParser.Deserialize<int>("1");
                static System.Uri Bad() => JsonSkimParser.Deserialize<System.Uri>("{}");
            }
            """;
        var original = CSharpSyntaxTree.ParseText(source, path: "Consumer.cs");
        var input = ConsumerCompilation(original);
        var driver = TrackingDriver().RunGenerators(input);
        var first = Assert.Single(driver.GetRunResult().Diagnostics);
        var moved = CSharpSyntaxTree.ParseText("\n" + source, path: "Consumer.cs");
        driver = driver.RunGenerators(input.ReplaceSyntaxTree(original, moved));
        var diagnostic = Assert.Single(driver.GetRunResult().Diagnostics);
        Assert.Equal("JSONSKIM001", diagnostic.Id);
        Assert.Same(moved, diagnostic.Location.SourceTree);
        Assert.Equal(first.Location.SourceSpan.Start + 1, diagnostic.Location.SourceSpan.Start);
        Assert.Equal(IncrementalStepRunReason.Cached, EmissionReason(driver));
    }

    [Fact]
    public void ChangingAConcreteCallChangesTheRootSet()
    {
        SyntaxTree Call(string type) => CSharpSyntaxTree.ParseText(
            $"class Consumer {{ static object Read() => JsonSkimParser.Deserialize<{type}>(\"1\"); }}");
        var call = Call("int");
        var input = ConsumerCompilation(call);
        var driver = TrackingDriver().RunGenerators(input);
        driver = driver.RunGenerators(input.ReplaceSyntaxTree(call, Call("long")));
        Assert.Equal(IncrementalStepRunReason.Modified, EmissionReason(driver));
        string text = Assert.Single(driver.GetRunResult().GeneratedTrees).GetText().ToString();
        Assert.Contains("typeof(long)", text);
        Assert.DoesNotContain("typeof(int)", text);
    }

    private static CSharpCompilation ConsumerCompilation(params SyntaxTree[] trees) =>
        CSharpCompilation.Create("IncrementalConsumer", trees, References, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

    private static GeneratorDriver TrackingDriver() =>
        CSharpGeneratorDriver.Create([new ProjectionGenerator().AsSourceGenerator()],
            driverOptions: new GeneratorDriverOptions(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true));

    private static IncrementalStepRunReason EmissionReason(GeneratorDriver driver) =>
        Assert.Single(Assert.Single(driver.GetRunResult().Results.Single().TrackedSteps["EmitParser"]).Outputs).Reason;
}
