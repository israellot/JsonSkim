using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace JsonSkim.Tests;

public partial class GeneratorDiagnosticTests
{
    [Theory]
    [InlineData("[DataContract(IsReference = true)] class Row {}", "JSONSKIM020")]
    [InlineData("[KnownType(typeof(int))] class Row {}", "JSONSKIM020")]
    [InlineData("[CollectionDataContract] class Row : System.Collections.Generic.List<int> {}", "JSONSKIM020")]
    [InlineData("class Row : System.Collections.Generic.List<int> { [DataMember] int label; }", "JSONSKIM020")]
    [InlineData("[DataContract] class Parent : System.Collections.Generic.List<int> {} class Row : Parent {}", "JSONSKIM020")]
    [InlineData("class Row : System.Collections.Generic.List<int> { [OnDeserialized] void Done(StreamingContext c) {} }", "JSONSKIM021")]
    [InlineData("class Row : IExtensibleDataObject { public ExtensionDataObject ExtensionData {get;set;} }", "JSONSKIM020")]
    [InlineData("class Row { [OnDeserialized] private void Done(StreamingContext c) {} }", "JSONSKIM021")]
    [InlineData("class Row { [DataMember] readonly int x; public int Other {get;set;} }", "JSONSKIM027")]
    [InlineData("class Row { [DataMember] static int x; }", "JSONSKIM027")]
    [InlineData("class Row { [DataMember] public int this[int i] => i; }", "JSONSKIM027")]
    [InlineData("class Row { [DataMember(IsRequired = true), IgnoreDataMember] int x; }", "JSONSKIM017")]
    [InlineData("class Row { [DataMember, JsonRequired, JsonIgnore] int x; }", "JSONSKIM017")]
    [InlineData("class Row { [IgnoreDataMember, JsonRequired] private int x; }", "JSONSKIM017")]
    [InlineData("[DataContract] class Row { public required int X {get;set;} }", "JSONSKIM013")]
    [InlineData("class Row { [DataMember(Name = null)] int x; }", "JSONSKIM015")]
    [InlineData("class Row { [DataMember(Name = \"x\")] int a; [JsonPropertyName(\"x\")] public int B {get;set;} }", "JSONSKIM018")]
    public void InvalidDataContractsReportAtTheirRoot(string model, string rule)
    {
        var (output, errors) = Generate($$"""
            using System.Runtime.Serialization;
            using System.Text.Json.Serialization;
            [assembly: JsonSkim.JsonSkimSerializable(typeof(Row))]
            {{model}}
            """);
        Assert.Equal(rule, Assert.Single(errors).Id);
        Assert.DoesNotContain(output.GetDiagnostics(), d => d.Severity == DiagnosticSeverity.Error);
    }

    [Fact]
    public void EquivalentPublicContractsEmitIdenticalCode()
    {
        string GenerateParser(string attrs, string member)
        {
            var tree = CSharpSyntaxTree.ParseText($$"""
                using System.Runtime.Serialization;
                using System.Text.Json.Serialization;
                [JsonSkim.JsonSkimSerializable] {{attrs}} public class Row
                {
                    {{member}} public int Id {get;set;}
                }
                """);
            var result = TrackingDriver().RunGenerators(ConsumerCompilation(tree)).GetRunResult();
            Assert.Empty(result.Diagnostics);
            return Assert.Single(result.GeneratedTrees).GetText().ToString();
        }

        Assert.Equal(GenerateParser("", """[JsonPropertyName("id"), JsonRequired]"""),
            GenerateParser("[DataContract]", """[DataMember(Name = "id", IsRequired = true)]"""));
    }

    [Fact]
    public void PrivateMembersAreImportedFromAssemblyMetadata()
    {
        var external = CSharpCompilation.Create("ExternalContract", [CSharpSyntaxTree.ParseText("""
            using System.Runtime.Serialization;
            [DataContract] public class Row { [DataMember] private long number; }
            """)], References, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        using var image = new MemoryStream();
        Assert.True(external.Emit(image).Success);
        var input = ConsumerCompilation(CSharpSyntaxTree.ParseText("[assembly: JsonSkim.JsonSkimSerializable(typeof(Row))]"))
            .AddReferences(MetadataReference.CreateFromImage(image.ToArray()));
        var driver = TrackingDriver().RunGeneratorsAndUpdateCompilation(input, out var output, out var diagnostics);
        Assert.Empty(diagnostics);
        Assert.DoesNotContain(output.GetDiagnostics(), d => d.Severity == DiagnosticSeverity.Error);
        Assert.Contains("UnsafeAccessorKind.Field, Name = \"number\"", Assert.Single(driver.GetRunResult().GeneratedTrees).GetText().ToString());
    }

    [Fact]
    public void SourceDefinedLookalikeAttributesDoNotAlterBinding()
    {
        var consumer = CompileConsumer("""
            using System.Runtime.Serialization;
            namespace System.Runtime.Serialization
            {
                class DataContractAttribute : System.Attribute { }
                class DataMemberAttribute : System.Attribute { public string Name {get;set;} }
                class IgnoreDataMemberAttribute : System.Attribute { }
            }
            [DataContract] public class Row { [IgnoreDataMember, DataMember(Name="other")] public int Id {get;set;} }
            public class Consumer { public static int Read() => JsonSkimParser.Deserialize<Row>("{\"Id\":3,\"other\":5}").Id; }
            """);
        Assert.Equal(3, consumer.GetMethod("Read")!.Invoke(null, null));
    }

    [Fact]
    public void ConstantEditsAndNewCallbacksInvalidateTheBoundContract()
    {
        const string model = """
            using System.Runtime.Serialization;
            [JsonSkim.JsonSkimSerializable, DataContract] class Row
            {
                [DataMember(Name = Keys.Id)] public int Id {get;set;}
                void Done(StreamingContext c) {}
            }
            """;
        var row = CSharpSyntaxTree.ParseText(model);
        SyntaxTree Keys(string key) => CSharpSyntaxTree.ParseText($"class Keys {{ public const string Id = \"{key}\"; }}");
        var old = Keys("old");
        var input = ConsumerCompilation(row, old);
        var driver = TrackingDriver().RunGenerators(input);
        input = input.ReplaceSyntaxTree(old, Keys("new"));
        driver = driver.RunGenerators(input);
        Assert.Contains("\"new\"u8", Assert.Single(driver.GetRunResult().GeneratedTrees).GetText().ToString());
        input = input.ReplaceSyntaxTree(row, CSharpSyntaxTree.ParseText(model.Replace("void Done", "[OnDeserializing] void Done")));
        Assert.Equal("JSONSKIM021", Assert.Single(driver.RunGenerators(input).GetRunResult().Diagnostics).Id);
    }
}
