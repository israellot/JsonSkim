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
        Assert.Equal(["JSONSKIM001", "JSONSKIM001", "JSONSKIM013", "JSONSKIM013"],
            errors.Select(error => error.Id).Order());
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
    public void ReadOnlyFrameworkTypesWithoutBoundMembersReportAtTheCall()
    {
        const string source = """
            using System;
            using System.Collections.Generic;
            class Consumer
            {
                object Pair() => JsonSkimParser.Deserialize<KeyValuePair<string, int>>("{}");
                Index Index() => JsonSkimParser.Deserialize<Index>("{}");
            }
            """;
        var (_, errors) = Generate(source);
        Assert.Equal(2, errors.Length);
        Assert.All(errors, error =>
        {
            Assert.Equal("JSONSKIM019", error.Id);
            Assert.Contains("no bindable JSON members", error.GetMessage());
        });
        Assert.Contains(errors, error => SourceAt(error.Location) == "KeyValuePair<string, int>");
        Assert.Contains(errors, error => SourceAt(error.Location) == "Index");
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
        Assert.Equal(["JSONSKIM006", "JSONSKIM007"], errors.Select(error => error.Id).Order());
        Assert.All(errors, error => Assert.True(error.Location.IsInSource));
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
        Assert.Equal("JSONSKIM012", error.Id);
        Assert.Equal("NamedList", SourceAt(error.Location));
        Assert.Contains("SetsRequiredMembers", error.GetMessage());
        Assert.DoesNotContain(compilation.GetDiagnostics(), d => d.Severity == DiagnosticSeverity.Error);
    }

    [Fact]
    public void ExpandingGenericRecursionReportsADiagnosticAndKeepsOtherRoots()
    {
        const string source = """
            using System.Collections.Generic;
            public record Node<T>(Node<List<T>>? Child);
            public static class Consumer
            {
                public static int Valid() => JsonSkimParser.Deserialize<int>("42");
                public static Node<int> Read() => JsonSkimParser.Deserialize<Node<int>>("{}");
            }
            """;
        var (compilation, errors) = Generate(source);
        var error = Assert.Single(errors);
        Assert.Equal("JSONSKIM022", error.Id);
        Assert.Contains("Recursive generic model", error.GetMessage());
        Assert.DoesNotContain(compilation.GetDiagnostics(), d => d.Severity == DiagnosticSeverity.Error);
    }

    [Theory]
    [InlineData("public Node<U,List<T>>? Next { get; set; }")]
    [InlineData("public Node<List<U>,int>? First { get; set; } public Node<int,T>? Second { get; set; }")]
    public void ExpandingCyclesAcrossArgumentSlotsOrMemberPathsAreRejected(string members)
    {
        string source = $$"""
            using System.Collections.Generic;
            public class Node<T,U> { {{members}} }
            public class Consumer
            {
                public Node<string,bool> Read() => JsonSkimParser.Deserialize<Node<string,bool>>("{}");
            }
            """;
        var (compilation, errors) = Generate(source);
        var error = Assert.Single(errors);
        Assert.Equal("JSONSKIM022", error.Id);
        Assert.Contains("Recursive generic model", error.GetMessage());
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
    [InlineData("3d-viewer.Core", "_3d_viewer.Core")]
    [InlineData("Acme.event", "Acme.@event")]
    [InlineData("Acme.@event", "Acme.@event")]
    [InlineData(@"Acme.@\u0065vent", "Acme.@event")]
    [InlineData("my-app\u200CCore", "my_appCore")]
    [InlineData("Acme.ev\u200Cent", "Acme.@event")]
    [InlineData("Acme.\u200C3D", "Acme._3D")]
    [InlineData("Café.Δοκιμή", "Café.Δοκιμή")]
    [InlineData("a-\U000E0001b", "a_b")]
    public void RootNamespaceBindsTheParserUnderItsCanonicalName(string rootNamespace, string sourceNamespace)
    {
        var (compilation, errors) = Generate($$"""
            namespace {{sourceNamespace}};
            internal static class Consumer
            {
                public static int Read() => JsonSkimParser.Deserialize<int>("42");
            }
            """, rootNamespace);
        Assert.Empty(errors);
        string metadataNamespace = sourceNamespace.Replace("@", "");
        var parser = compilation.GetTypeByMetadataName(metadataNamespace + ".JsonSkimParser");
        Assert.Equal(Accessibility.Internal, parser?.DeclaredAccessibility);
        using var image = new MemoryStream();
        var result = compilation.Emit(image);
        Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
        var consumer = Assembly.Load(image.ToArray()).GetType(metadataNamespace + ".Consumer")!;
        Assert.Equal(42, consumer.GetMethod("Read")!.CreateDelegate<Func<int>>()());
    }

    [Theory]
    [InlineData("App..Core")]
    [InlineData("App.@")]
    [InlineData("App.\u200C")]
    public void EmptyNamespaceSegmentReportsAContractDiagnostic(string rootNamespace)
    {
        var (_, errors) = Generate("public class Model { }", rootNamespace);
        var error = Assert.Single(errors);
        Assert.Equal("JSONSKIM003", error.Id);
        Assert.Contains(rootNamespace, error.GetMessage());
    }

    private sealed class BuildOptions(string rootNamespace) : AnalyzerConfigOptionsProvider
    {
        public override AnalyzerConfigOptions GlobalOptions { get; } = new Options(rootNamespace);
        public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) => GlobalOptions;
        public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => GlobalOptions;

        private sealed class Options(string rootNamespace) : AnalyzerConfigOptions
        {
            public override bool TryGetValue(string key, out string value)
            {
                value = rootNamespace;
                return key == "build_property.RootNamespace";
            }
        }
    }

    private static (Compilation Compilation, Diagnostic[] Errors) Generate(string source, string? rootNamespace = null)
    {
        var tree = CSharpSyntaxTree.ParseText(source, path: "Consumer.cs");
        var input = CSharpCompilation.Create("DiagnosticsConsumer", [tree], References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            [new ProjectionGenerator().AsSourceGenerator()], optionsProvider: rootNamespace == null ? null : new BuildOptions(rootNamespace));
        driver.RunGeneratorsAndUpdateCompilation(input, out var output, out var diagnostics);
        return (output, diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).ToArray());
    }

    private static string SourceAt(Location location) => location.SourceTree!.GetText().ToString(location.SourceSpan);
}
