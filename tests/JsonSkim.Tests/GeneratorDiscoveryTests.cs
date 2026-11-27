using System.Reflection;
using JsonSkim.Generator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace JsonSkim.Tests;

public partial class GeneratorDiagnosticTests
{
    [Fact]
    public void SourceTypeNamedSystemGuidGetsItsOwnObjectReader()
    {
        const string source = """"
            namespace System { public record Guid(int Value); }
            public static class Example
            {
                public static int Read() => JsonSkimParser.Deserialize<System.Guid>("""{"Value":42}""").Value;
            }
            """";
        var (compilation, diagnostics) = Generate(source);
        Assert.Empty(diagnostics);
        using var image = new MemoryStream();
        var result = compilation.Emit(image);
        Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
        var read = Assembly.Load(image.ToArray()).GetType("Example")!.GetMethod("Read")!.CreateDelegate<Func<int>>();
        Assert.Equal(42, read());
    }

    [Fact]
    public void NestedRegistrationInAKeywordNamespaceWorksWithoutACall()
    {
        var (compilation, diagnostics) = Generate("""
            namespace @event;
            public class Outer { [JsonSkim.JsonSkimSerializable] public sealed record Item(int Value); }
            """);
        Assert.Empty(diagnostics);
        Assert.DoesNotContain(compilation.GetDiagnostics(), d => d.Severity == DiagnosticSeverity.Error);
        Assert.Contains("typeof(global::@event.Outer.Item)", compilation.SyntaxTrees.Last().GetText().ToString());
    }

    [Fact]
    public void FileLocalRegistrationReportsItsAttribute()
    {
        var (_, diagnostics) = Generate("[JsonSkim.JsonSkimSerializable] file record Local(int Value);");
        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal("JSONSKIM008", diagnostic.Id);
        Assert.Contains("JsonSkimSerializable", SourceAt(diagnostic.Location));
    }

    [Fact]
    public void MovingAConcreteCallKeepsTheCachedContract()
    {
        const string source = """
            record Row(int Id);
            class Consumer { int Read() => JsonSkimParser.Deserialize<Row>("{}").Id; }
            """;
        var tree = CSharpSyntaxTree.ParseText(source);
        var input = ConsumerCompilation(tree);
        var bound = new List<string>();
        GeneratorDriver driver = CSharpGeneratorDriver.Create([new ProjectionGenerator(t => bound.Add(t.Name)).AsSourceGenerator()],
            driverOptions: new GeneratorDriverOptions(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true));
        driver = driver.RunGenerators(input);
        Assert.Equal(["Row"], bound);
        bound.Clear();
        driver = driver.RunGenerators(input.ReplaceSyntaxTree(tree, CSharpSyntaxTree.ParseText("\n" + source)));
        Assert.Empty(driver.GetRunResult().Diagnostics);
        Assert.Empty(bound);
        Assert.Equal(IncrementalStepRunReason.Cached, EmissionReason(driver));
    }

    [Fact]
    public void RemovingTheLastConcreteCallRemovesItsDecoder()
    {
        var declaration = CSharpSyntaxTree.ParseText("public record Customer(int Id);");
        var call = CSharpSyntaxTree.ParseText("class App { object Run() => JsonSkimParser.Deserialize<Customer>(\"{}\"); }");
        var input = ConsumerCompilation(declaration, call);
        var driver = TrackingDriver().RunGenerators(input).RunGenerators(input.RemoveSyntaxTrees(call));
        Assert.Empty(driver.GetRunResult().Diagnostics);
        Assert.DoesNotContain("typeof(global::Customer)", Assert.Single(driver.GetRunResult().GeneratedTrees).GetText().ToString());
    }

    [Fact]
    public void CachedInheritedFieldResolvesNullableDictionaryValueAfterAnotherRootIsAdded()
    {
        var tree = CSharpSyntaxTree.ParseText("""
            using JsonSkim;
            using System.Collections.Generic;
            using System.Text.Json.Serialization;
            namespace App;
            public record struct Item(int Value);
            public class Parent { [JsonInclude] public Dictionary<string, Item?> Field = new(); }
            [JsonSkimSerializable] public class Row : Parent { }
            """);
        var input = ConsumerCompilation(tree);
        var driver = TrackingDriver().RunGenerators(input);
        input = input.AddSyntaxTrees(CSharpSyntaxTree.ParseText("[JsonSkim.JsonSkimSerializable] record Additional(int Id);"));
        driver = driver.RunGeneratorsAndUpdateCompilation(input, out var output, out var diagnostics);
        Assert.Empty(diagnostics);
        Assert.DoesNotContain(output.GetDiagnostics(), d => d.Severity == DiagnosticSeverity.Error);
        Assert.Contains("typeof(global::App.Row)", Assert.Single(driver.GetRunResult().GeneratedTrees).GetText().ToString());
    }
}
