using System.Reflection;
using JsonSkim.Generator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace JsonSkim.Tests;

public partial class GeneratorDiagnosticTests
{
    [Fact]
    public void AssemblyRegistrationFollowsItsAliasWhenTheAttributeTextIsUnchanged()
    {
        SyntaxTree Registration(string type) => CSharpSyntaxTree.ParseText(
            $"using Selected = {type}; [assembly: JsonSkim.JsonSkimSerializable(typeof(Selected))]");
        var models = CSharpSyntaxTree.ParseText("public record A(int Value); public record B(string Name);");
        var registration = Registration("A");
        var input = ConsumerCompilation(models, registration);
        var driver = TrackingDriver().RunGenerators(input);
        driver = driver.RunGenerators(input.ReplaceSyntaxTree(registration, Registration("B")));
        var source = Assert.Single(driver.GetRunResult().GeneratedTrees).GetText().ToString();
        Assert.Contains("typeof(global::B)", source);
        Assert.DoesNotContain("typeof(global::A)", source);
    }

    [Fact]
    public async Task ForkedDriversRecheckReceiverShadowingWithoutSharingStaleRoots()
    {
        const string source = """
            public record Row(int Id);
            class Local { public T Deserialize<T>(string input) => default; }
            class App { public Row Read() { return JsonSkimParser.Deserialize<Row>("{}"); } }
            """;
        var original = CSharpSyntaxTree.ParseText(source);
        var input = ConsumerCompilation(original);
        var baseline = TrackingDriver().RunGenerators(input);

        await Task.WhenAll(Enumerable.Range(0, 8).Select(i => Task.Run(() =>
        {
            bool shadowed = i % 2 == 0;
            string replacement = shadowed ? "var JsonSkimParser = new Local(); return" : "/* same receiver */ return";
            var tree = CSharpSyntaxTree.ParseText(source.Replace("return JsonSkimParser", replacement + " JsonSkimParser"));
            var branch = baseline.RunGeneratorsAndUpdateCompilation(input.ReplaceSyntaxTree(original, tree), out var output, out var diagnostics);
            Assert.Empty(diagnostics);
            Assert.DoesNotContain(output.GetDiagnostics(), d => d.Severity == DiagnosticSeverity.Error);
            var text = Assert.Single(branch.GetRunResult().GeneratedTrees).GetText().ToString();
            Assert.Equal(!shadowed, text.Contains("typeof(global::Row)"));
        })));
    }

    [Fact]
    public void NewSourceTypeCanShadowAnImportedChild()
    {
        const string models = """
            using JsonSkim;
            using External;
            namespace External { public record Child(int Id); }
            namespace App { [JsonSkimSerializable] public record Root(Child Item); }
            """;
        var input = ConsumerCompilation(CSharpSyntaxTree.ParseText(models));
        var driver = TrackingDriver().RunGenerators(input);
        input = input.AddSyntaxTrees(CSharpSyntaxTree.ParseText("namespace App { public record Child(string Name); }"));
        driver = driver.RunGeneratorsAndUpdateCompilation(input, out var output, out var diagnostics);
        Assert.Empty(diagnostics);
        Assert.DoesNotContain(output.GetDiagnostics(), d => d.Severity == DiagnosticSeverity.Error);
        var source = Assert.Single(driver.GetRunResult().GeneratedTrees).GetText().ToString();
        Assert.DoesNotContain("global::External.Child", source);
        Assert.Contains("global::App.Child", source);
    }

    [Fact]
    public void EnumDefaultsRespectImportsAndRefreshAfterMemberRemoval()
    {
        var common = CSharpSyntaxTree.ParseText("""
            global using static Config.Mode;
            using JsonSkim;
            [JsonSkimSerializable] public record Root(Config.Mode Value = Active);
            """);
        SyntaxTree Config(string members) => CSharpSyntaxTree.ParseText(
            $"#define DEBUG_MODEL\n#undef OLD_MODEL\nnamespace Config.Options {{ public delegate int Read(); }} namespace Config {{ public enum Mode {{ {members} }} }}");
        var original = Config("Previous, Active");
        var input = ConsumerCompilation(common, original);
        var driver = TrackingDriver().RunGenerators(input);
        input = input.ReplaceSyntaxTree(original, Config("Active"));
        driver = driver.RunGeneratorsAndUpdateCompilation(input, out var output, out var diagnostics);
        Assert.Empty(diagnostics);
        Assert.DoesNotContain(output.GetDiagnostics(), d => d.Severity == DiagnosticSeverity.Error);
        var clean = TrackingDriver().RunGenerators(input).GetRunResult();
        Assert.Equal(Assert.Single(clean.GeneratedTrees).GetText().ToString(),
            Assert.Single(driver.GetRunResult().GeneratedTrees).GetText().ToString());
    }

    [Fact]
    public void InheritedFieldAndNullableEdgesExecuteAfterHelperIdsShift()
    {
        const string source = """
            using JsonSkim;
            using System.Collections.Generic;
            using System.Text.Json.Serialization;
            public record struct Value(int Id);
            public class Base { [JsonInclude] public Dictionary<string, Value?[]> Rows = new(); }
            [JsonSkimSerializable] public class Owner : Base { public int Quantity { get; init; } = 4; }
            public static class Consumer
            {
                public static int Read() {
                    var item = JsonSkimParser.Deserialize<Owner>("{\"Rows\":{\"key\":[null,{\"Id\":42}]},\"Quantity\":10}");
                    return item.Rows["key"][1].Value.Id + item.Quantity;
                }
            }
            """;
        var tree = CSharpSyntaxTree.ParseText(source);
        var input = ConsumerCompilation(tree);
        var driver = TrackingDriver().RunGenerators(input);
        input = input.AddSyntaxTrees(CSharpSyntaxTree.ParseText("[JsonSkim.JsonSkimSerializable] public record A { public int Other {get;init;} }"));
        driver = driver.RunGeneratorsAndUpdateCompilation(input, out var output, out var diagnostics);
        Assert.Empty(diagnostics);
        using var image = new MemoryStream();
        var result = output.Emit(image);
        Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
        Assert.Equal(52, Assembly.Load(image.ToArray()).GetType("Consumer")!.GetMethod("Read")!.Invoke(null, null));
    }

    [Fact]
    public void ReplacingAMetadataReferenceRefreshesExternalContracts()
    {
        PortableExecutableReference Library(string type)
        {
            var model = CSharpSyntaxTree.ParseText($"public class Item {{ public {type} Id {{ get; set; }} }}");
            using var image = new MemoryStream();
            var result = CSharpCompilation.Create("External", [model], References,
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)).Emit(image);
            Assert.True(result.Success);
            return MetadataReference.CreateFromImage(image.ToArray());
        }

        var library = Library("int");
        var input = ConsumerCompilation(CSharpSyntaxTree.ParseText("[assembly: JsonSkim.JsonSkimSerializable(typeof(Item))]"))
            .AddReferences(library);
        var driver = TrackingDriver().RunGenerators(input);
        driver = driver.RunGenerators(input.ReplaceReference(library, Library("long")));
        Assert.Contains("ReadInt64", Assert.Single(driver.GetRunResult().GeneratedTrees).GetText().ToString());
    }

    [Fact]
    public void GenericCollectionEdgesSurviveANewRootAndDiagnoseANewExpansion()
    {
        const string source = """
            using JsonSkim;
            using System.Collections.Generic;
            [assembly: JsonSkimSerializable(typeof(Node<string,bool>))]
            internal record Node<T,U>(T Value, List<Node<U,int>[]>? Children);
            """;
        var tree = CSharpSyntaxTree.ParseText(source);
        var input = ConsumerCompilation(tree);
        var driver = TrackingDriver().RunGenerators(input);
        Assert.Empty(driver.GetRunResult().Diagnostics);
        input = input.AddSyntaxTrees(CSharpSyntaxTree.ParseText("[JsonSkim.JsonSkimSerializable] internal record Aardvark(int Id);"));
        driver = driver.RunGeneratorsAndUpdateCompilation(input, out var output, out var diagnostics);
        Assert.Empty(diagnostics);
        Assert.DoesNotContain(output.GetDiagnostics(), d => d.Severity == DiagnosticSeverity.Error);
        driver = driver.RunGenerators(input.ReplaceSyntaxTree(tree, CSharpSyntaxTree.ParseText(source.Replace("Node<U,int>[]", "Node<List<T>,U>[]"))));
        Assert.Contains(driver.GetRunResult().Diagnostics, d => d.GetMessage().Contains("Recursive generic model"));
    }
}
