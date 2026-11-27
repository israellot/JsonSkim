using System.Reflection;
using JsonSkim.Generator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Xunit;

namespace JsonSkim.Tests;

public partial class GeneratorDiagnosticTests
{
    // Use the test host's reference set so the generator sees real framework and JsonSkim symbols.
    private static readonly MetadataReference[] References =
        ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
        .Append(typeof(JsonSkimSerializableAttribute).Assembly.Location)
        .Distinct().Select(path => MetadataReference.CreateFromFile(path)).ToArray();

    [Fact]
    public void InvalidRootsReportAtDiscoverySitesWhileValidRootsStillRun()
    {
        const string source = """
            using System;
            using JsonSkim;
            [assembly: JsonSkimSerializable(typeof(Version))]
            public class MissingField { public required string Id; }
            public record Envelope(MissingField Customer);
            internal class InternalModel { internal required string Token { get; set; } }
            public static class Consumer
            {
                public static int Valid() => JsonSkimParser.Deserialize<int>("42");
                public static Uri BadUri() => JsonSkimParser.Deserialize<Uri>("{}");
                public static Version BadVersion() => JsonSkimParser.Deserialize<Version>("{}");
                internal static InternalModel BadProperty() => JsonSkimParser.Deserialize<InternalModel>("{}");
                public static Envelope BadModel() => JsonSkimParser.Deserialize<Envelope>("{}");
            }
            """;
        var (compilation, errors) = Generate(source);
        Assert.Equal(4, errors.Length);
        Assert.All(errors, d => Assert.Equal("JSONSKIM001", d.Id));
        Assert.Contains(errors, d => SourceAt(d.Location) == "Uri");
        var version = Assert.Single(errors, d => SourceAt(d.Location).Contains("typeof(Version)"));
        Assert.Contains(version.AdditionalLocations, location => SourceAt(location) == "Version");
        var property = Assert.Single(errors, d => SourceAt(d.Location) == "InternalModel");
        Assert.Contains(property.AdditionalLocations, location => SourceAt(location) == "Token");
        var model = Assert.Single(errors, d => SourceAt(d.Location) == "Envelope");
        Assert.Contains("JsonInclude", model.GetMessage());
        Assert.Contains(model.AdditionalLocations, location => SourceAt(location) == "Id");
        using var image = new MemoryStream();
        var result = compilation.Emit(image);
        Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
        var consumer = Assembly.Load(image.ToArray()).GetType("Consumer")!;
        Assert.Equal(42, consumer.GetMethod("Valid")!.Invoke(null, null));
    }

    [Fact]
    public void InvalidRegistrationsLeaveAnEmptyFacadeAndLocateEveryError()
    {
        const string source = """
            using JsonSkim;
            using System.Collections.Generic;
            [assembly: JsonSkimSerializable(typeof(List<>))]
            [JsonSkimSerializable(typeof(int))]
            public sealed class WrongRegistration { }
            public static class Consumer
            {
                public static T Read<T>() => JsonSkimParser.Deserialize<T>("{}");
            }
            """;
        var (compilation, errors) = Generate(source);
        Assert.Equal(2, errors.Length);
        Assert.All(errors, d => { Assert.Equal("JSONSKIM001", d.Id); Assert.True(d.Location.IsInSource); });
        Assert.DoesNotContain(compilation.GetDiagnostics(), d => d.Severity == DiagnosticSeverity.Error);
    }

    [Fact]
    public void CollectionEntriesCannotSatisfyARequiredField()
    {
        const string source = """
            using System.Collections.Generic;
            public class NamedList : List<int> { public required string Label; }
            public class Consumer
            {
                public NamedList Read() => JsonSkimParser.Deserialize<NamedList>("[]");
            }
            """;
        var (compilation, errors) = Generate(source);
        var error = Assert.Single(errors);
        Assert.Equal("JSONSKIM001", error.Id);
        Assert.Equal("NamedList", SourceAt(error.Location));
        Assert.Contains("SetsRequiredMembers", error.GetMessage());
        Assert.DoesNotContain(compilation.GetDiagnostics(), d => d.Severity == DiagnosticSeverity.Error);
    }

    [Theory]
    [InlineData("Unsupported")]
    [InlineData("Decode0")]
    [InlineData("Read0")]
    [InlineData("ApplySetter")]
    [InlineData("__JsonSkimAccess0")]
    public void CustomParserNameMayMatchAPrivateHelper(string parserName)
    {
        string source = $$"""
            using System;
            using System.IO;
            using System.Linq;
            using System.Text;
            using JsonSkim;
            [assembly: JsonSkimParserName("{{parserName}}")]
            public sealed record Item(int Id) { public int Count { get; init; } }
            public static class Consumer
            {
                static T Read<T>() => {{parserName}}.Deserialize<T>("{}");
                public static bool Check()
                {
                    const string json = "{\"Id\":3,\"Count\":7}";
                    var bytes = Encoding.UTF8.GetBytes(json);
                    var expected = new Item(3) { Count = 7 };
                    using var stream = new MemoryStream(bytes);
                    using var array = new MemoryStream(Encoding.UTF8.GetBytes("[" + json + "]"));
                    if ({{parserName}}.Deserialize<Item>(bytes) != expected ||
                        {{parserName}}.Deserialize<Item>(json) != expected ||
                        {{parserName}}.Deserialize<Item>(stream) != expected ||
                        {{parserName}}.EnumerateArray<Item>(array).Single() != expected)
                        return false;
                    try { Read<Version>(); return false; }
                    catch (NotSupportedException) { return true; }
                }
            }
            """;
        var (compilation, errors) = Generate(source);
        Assert.Empty(errors);
        using var image = new MemoryStream();
        var result = compilation.Emit(image);
        Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
        var consumer = Assembly.Load(image.ToArray()).GetType("Consumer")!;
        Assert.True((bool)consumer.GetMethod("Check")!.Invoke(null, null)!);
    }

    [Theory]
    [InlineData("my-app", "my_app")]
    [InlineData("3dViewer.Core", "_3dViewer.Core")]
    [InlineData("App.event", "App.@event")]
    public void RootNamespaceTakenFromAProjectNameBecomesAValidNamespace(string rootNamespace, string expected)
    {
        var (compilation, errors) = Generate($$"""
            namespace {{expected}};
            public static class Consumer
            {
                public static int Read() => JsonSkimParser.Deserialize<int>("42");
            }
            """, rootNamespace);
        Assert.Empty(errors);
        using var image = new MemoryStream();
        var result = compilation.Emit(image);
        Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
        var consumer = Assembly.Load(image.ToArray()).GetType(expected.Replace("@", "") + ".Consumer")!;
        Assert.Equal(42, consumer.GetMethod("Read")!.Invoke(null, null));
    }

    [Fact]
    public void RootNamespaceThatCannotNameANamespaceReportsAContractDiagnostic()
    {
        var (_, errors) = Generate("", "App..Core");
        var error = Assert.Single(errors);
        Assert.Equal("JSONSKIM001", error.Id);
        Assert.Contains("RootNamespace 'App..Core'", error.GetMessage());
    }

    private sealed class BuildProperties(string rootNamespace) : AnalyzerConfigOptionsProvider
    {
        private sealed class Options(string? rootNamespace) : AnalyzerConfigOptions
        {
            public override bool TryGetValue(string key, out string value)
            {
                value = rootNamespace!;
                return rootNamespace != null && key == "build_property.RootNamespace";
            }
        }

        public override AnalyzerConfigOptions GlobalOptions { get; } = new Options(rootNamespace);
        public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) => new Options(null);
        public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => new Options(null);
    }

    private static (Compilation Compilation, Diagnostic[] Errors) Generate(string source, string? rootNamespace = null)
    {
        var tree = CSharpSyntaxTree.ParseText(source, path: "Consumer.cs");
        var input = CSharpCompilation.Create("DiagnosticsConsumer", [tree], References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        GeneratorDriver driver = rootNamespace == null
            ? CSharpGeneratorDriver.Create(new ProjectionGenerator())
            : CSharpGeneratorDriver.Create([new ProjectionGenerator().AsSourceGenerator()],
                optionsProvider: new BuildProperties(rootNamespace));
        driver.RunGeneratorsAndUpdateCompilation(input, out var output, out var diagnostics);
        return (output, diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).ToArray());
    }

    private static string SourceAt(Location location) => location.SourceTree!.GetText().ToString(location.SourceSpan);
}
