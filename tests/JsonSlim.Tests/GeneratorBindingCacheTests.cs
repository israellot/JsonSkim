using System.Reflection;
using JsonSlim.Generator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace JsonSlim.Tests;

public partial class GeneratorDiagnosticTests
{
    [Fact]
    public void BindsOnlyChangedClosedReadersAndSharesNestedContracts()
    {
        var bound = new List<string>();
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new JsonSlimGenerator(type => bound.Add(type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat))));
        const string source = """
            using JsonSlim;
            [JsonSlimSerializable] internal record First(Child Item);
            [JsonSlimSerializable] internal record Second(Child Item);
            [JsonSlimSerializable] internal record Independent(int Code);
            internal record Child(int Value);
            internal class Logic { int Calculate() => 0; }
            """;
        var tree = CSharpSyntaxTree.ParseText(source);
        var input = ConsumerCompilation(tree);
        driver = driver.RunGenerators(input);
        Assert.Equal(new[] { "global::Child", "global::First", "global::Independent", "global::Second" }, bound.Order());

        string edited = source.Replace("=> 0", "=> 1");
        Replace(edited);
        Assert.Empty(bound);
        Replace(edited = edited.Replace("record Second(Child Item);", "record Second(Child Item) { public int Calculate() => 7; }"));
        Assert.Empty(bound);
        Replace(edited += "\nclass Unrelated { public long Count { get; set; } }");
        Assert.Empty(bound);
        Replace(edited = edited.Replace("int Value", "long Amount"));
        Assert.Equal(new[] { "global::Child" }, bound);
        Assert.Contains("ReadInt64", Assert.Single(driver.GetRunResult().GeneratedTrees).GetText().ToString());

        // A new root sorts before the old ones. Cached edges must link to their new helper positions.
        Replace(edited += "\n[JsonSlimSerializable] internal record Aardvark(string Name);");
        Assert.Equal(new[] { "global::Aardvark" }, bound);
        Replace(edited.Replace("Independent(int Code)", "Independent(string Text)"));
        Assert.Equal(new[] { "global::Independent" }, bound);

        void Replace(string text)
        {
            var next = CSharpSyntaxTree.ParseText(text);
            input = input.ReplaceSyntaxTree(tree, next);
            tree = next;
            bound.Clear();
            driver = driver.RunGeneratorsAndUpdateCompilation(input, out var output, out var diagnostics);
            Assert.Empty(diagnostics);
            Assert.DoesNotContain(output.GetDiagnostics(), d => d.Severity == DiagnosticSeverity.Error);
        }
    }

    [Fact]
    public void ConstantAndBaseEditsInvalidateTheirConsumersOnly()
    {
        const string models = """
            using System.Text.Json.Serialization;
            using JsonSlim;
            public class Parent { public int BaseId { get; set; } }
            [JsonSlimSerializable] public class Row : Parent { [JsonPropertyName(Keys.Name)] public int Id { get; set; } }
            [JsonSlimSerializable] public record Unrelated(string Text);
            public static class Consumer { public static int Read(string json) => JsonSlimParser.Deserialize<Row>(json).Id; }
            """;
        SyntaxTree Keys(string name) => CSharpSyntaxTree.ParseText($"public class Keys {{ public const string Name = \"{name}\"; }}");
        var tree = CSharpSyntaxTree.ParseText(models);
        var keys = Keys("old");
        var input = ConsumerCompilation(tree, keys);
        var bound = new List<string>();
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new JsonSlimGenerator(type => bound.Add(type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat))));
        driver = driver.RunGenerators(input);
        bound.Clear();
        input = input.ReplaceSyntaxTree(keys, Keys("new"));
        driver = driver.RunGeneratorsAndUpdateCompilation(input, out var output, out var diagnostics);
        Assert.Empty(diagnostics);
        Assert.Equal(new[] { "global::Row" }, bound);
        using var image = new MemoryStream();
        var result = output.Emit(image);
        Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
        var read = Assembly.Load(image.ToArray()).GetType("Consumer")!.GetMethod("Read")!.CreateDelegate<Func<string, int>>();
        Assert.Equal(7, read("""{"new":7,"old":3}"""));
        bound.Clear();
        driver.RunGenerators(input.ReplaceSyntaxTree(tree, CSharpSyntaxTree.ParseText(models.Replace("int BaseId", "long BaseId"))));
        Assert.Equal(new[] { "global::Row" }, bound);
    }

    [Fact]
    public void AssemblyRegistrationRebindsItsAliasWhenTheAttributeTextIsUnchanged()
    {
        SyntaxTree Registration(string type) => CSharpSyntaxTree.ParseText(
            $"using Selected = {type}; [assembly: JsonSlim.JsonSlimSerializable(typeof(Selected))]");
        var models = CSharpSyntaxTree.ParseText("public record A(int Value); public record B(string Name);");
        var registration = Registration("A");
        var input = ConsumerCompilation(models, registration);
        var bound = new List<string>();
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new JsonSlimGenerator(type => bound.Add(type.Name)));
        driver = driver.RunGenerators(input);
        bound.Clear();
        driver = driver.RunGenerators(input.ReplaceSyntaxTree(registration, Registration("B")));
        Assert.Equal(new[] { "B" }, bound);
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
            class App { public Row Read() { return JsonSlimParser.Deserialize<Row>("{}"); } }
            """;
        var original = CSharpSyntaxTree.ParseText(source);
        var input = ConsumerCompilation(original);
        var baseline = TrackingDriver().RunGenerators(input);

        await Task.WhenAll(Enumerable.Range(0, 8).Select(i => Task.Run(() =>
        {
            bool shadowed = i % 2 == 0;
            string replacement = shadowed ? "var JsonSlimParser = new Local(); return" : "/* same receiver */ return";
            var tree = CSharpSyntaxTree.ParseText(source.Replace("return JsonSlimParser", replacement + " JsonSlimParser"));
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
            using JsonSlim;
            using External;
            namespace External { public record Child(int Id); }
            namespace App { [JsonSlimSerializable] public record Root(Child Item); }
            """;
        var input = ConsumerCompilation(CSharpSyntaxTree.ParseText(models));
        var bound = new List<string>();
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new JsonSlimGenerator(type => bound.Add(type.ToDisplayString())));
        driver = driver.RunGenerators(input);
        bound.Clear();
        input = input.AddSyntaxTrees(CSharpSyntaxTree.ParseText("namespace App { public record Child(string Name); }"));
        driver = driver.RunGeneratorsAndUpdateCompilation(input, out var output, out var diagnostics);
        Assert.Empty(diagnostics);
        Assert.Equal(new[] { "App.Root", "App.Child" }, bound);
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
            using JsonSlim;
            [JsonSlimSerializable] public record Root(Config.Mode Value = Active);
            """);
        SyntaxTree Config(string members) => CSharpSyntaxTree.ParseText(
            $"#define DEBUG_MODEL\n#undef OLD_MODEL\nnamespace Config.Options {{ public delegate int Read(); }} namespace Config {{ public enum Mode {{ {members} }} }}");
        var original = Config("Previous, Active");
        var input = ConsumerCompilation(common, original);
        var bound = new List<string>();
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new JsonSlimGenerator(type => bound.Add(type.Name)));
        driver = driver.RunGenerators(input);
        bound.Clear();
        input = input.ReplaceSyntaxTree(original, Config("Active"));
        driver = driver.RunGeneratorsAndUpdateCompilation(input, out var output, out var diagnostics);
        Assert.Empty(diagnostics);
        Assert.Equal(new[] { "Root" }, bound);
        Assert.DoesNotContain(output.GetDiagnostics(), d => d.Severity == DiagnosticSeverity.Error);
        var clean = TrackingDriver().RunGenerators(input).GetRunResult();
        Assert.Equal(Assert.Single(clean.GeneratedTrees).GetText().ToString(),
            Assert.Single(driver.GetRunResult().GeneratedTrees).GetText().ToString());
    }

    [Fact]
    public void ReusedInheritedFieldAndNullableEdgesExecuteAfterHelperIdsShift()
    {
        const string source = """
            using JsonSlim;
            using System.Collections.Generic;
            using System.Text.Json.Serialization;
            public record struct Value(int Id);
            public class Base { [JsonInclude] public Dictionary<string, Value?[]> Rows = new(); }
            [JsonSlimSerializable] public class Owner : Base { public int Quantity { get; init; } = 4; }
            public static class Consumer
            {
                public static int Read() {
                    var item = JsonSlimParser.Deserialize<Owner>("{\"Rows\":{\"key\":[null,{\"Id\":42}]},\"Quantity\":10}");
                    return item.Rows["key"][1].Value.Id + item.Quantity;
                }
            }
            """;
        var tree = CSharpSyntaxTree.ParseText(source);
        var input = ConsumerCompilation(tree);
        var bound = new List<string>();
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new JsonSlimGenerator(type => bound.Add(type.Name)));
        driver = driver.RunGenerators(input);
        bound.Clear();
        input = input.AddSyntaxTrees(CSharpSyntaxTree.ParseText("[JsonSlim.JsonSlimSerializable] public record A { public int Other {get;init;} }"));
        driver = driver.RunGeneratorsAndUpdateCompilation(input, out var output, out var diagnostics);
        Assert.Empty(diagnostics);
        Assert.Equal(new[] { "A" }, bound);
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
        var input = ConsumerCompilation(CSharpSyntaxTree.ParseText("[assembly: JsonSlim.JsonSlimSerializable(typeof(Item))]"))
            .AddReferences(library);
        var bound = new List<string>();
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new JsonSlimGenerator(type => bound.Add(type.Name)));
        driver = driver.RunGenerators(input);
        bound.Clear();
        driver = driver.RunGenerators(input.ReplaceReference(library, Library("long")));
        Assert.Equal(new[] { "Item" }, bound);
        Assert.Contains("ReadInt64", Assert.Single(driver.GetRunResult().GeneratedTrees).GetText().ToString());
    }

    [Fact]
    public void CachedGenericCollectionEdgesSurviveReorderingAndDiagnoseANewExpansion()
    {
        const string source = """
            using JsonSlim;
            using System.Collections.Generic;
            [assembly: JsonSlimSerializable(typeof(Node<string,bool>))]
            internal record Node<T,U>(T Value, List<Node<U,int>[]>? Children);
            """;
        var tree = CSharpSyntaxTree.ParseText(source);
        var input = ConsumerCompilation(tree);
        var bound = new List<string>();
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new JsonSlimGenerator(type => bound.Add(type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat))));
        driver = driver.RunGenerators(input);
        Assert.Empty(driver.GetRunResult().Diagnostics);
        bound.Clear();
        input = input.AddSyntaxTrees(CSharpSyntaxTree.ParseText("[JsonSlim.JsonSlimSerializable] internal record Aardvark(int Id);"));
        driver = driver.RunGeneratorsAndUpdateCompilation(input, out var output, out var diagnostics);
        Assert.Empty(diagnostics);
        Assert.Equal(new[] { "global::Aardvark" }, bound);
        Assert.DoesNotContain(output.GetDiagnostics(), d => d.Severity == DiagnosticSeverity.Error);
        driver = driver.RunGenerators(input.ReplaceSyntaxTree(tree, CSharpSyntaxTree.ParseText(source.Replace("Node<U,int>[]", "Node<List<T>,U>[]"))));
        Assert.Contains(driver.GetRunResult().Diagnostics, d => d.GetMessage().Contains("Recursive generic model"));
    }
}
