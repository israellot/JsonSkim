using System.Reflection;
using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace JsonSlim.Tests;

public partial class GeneratorDiagnosticTests
{
    private static Type CompileConsumer(string source)
    {
        var (compilation, diagnostics) = Generate(source);
        Assert.Empty(diagnostics);
        using var image = new MemoryStream();
        var result = compilation.Emit(image);
        Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
        return Assembly.Load(image.ToArray()).GetType("Consumer", throwOnError: true)!;
    }

    [Fact]
    public void RecursiveContractsInvokeInheritedCallbacksWithACustomParserName()
    {
        var consumer = CompileConsumer("""
            using System.Collections.Generic;
            using System.Text.Json.Serialization;
            [assembly: JsonSlim.JsonSlimParserName("InvokeOnDeserializing")]

            public class BaseNode : IJsonOnDeserializing
            {
                public int Total { get; protected set; }
                void IJsonOnDeserializing.OnDeserializing() => Total = 1;
            }
            public class Node(int value) : BaseNode, IJsonOnDeserialized
            {
                public int Value { get; } = value;
                public Dictionary<string, List<Node>> Children { get; set; } = new();
                public void OnDeserialized()
                {
                    Total += Value;
                    foreach (var group in Children.Values)
                        foreach (var child in group) Total += child.Total;
                }
            }
            public static class Consumer
            {
                public static int Read(string json) => InvokeOnDeserializing.Deserialize<Node>(json).Total;
            }
            """);
        var read = consumer.GetMethod("Read")!.CreateDelegate<Func<string, int>>();
        Assert.Equal(9, read("""{"Children":{"a":[{"Value":2},{"Value":3}]},"Value":1}"""));
    }

    [Fact]
    public void RegisteredScalarsDispatchToTheCorrectDecoderAcrossGroups()
    {
        (Type Type, string Json)[] values =
        [
            (typeof(bool), "false"), (typeof(char), """ "é" """), (typeof(string), """ "\u20ac" """),
            (typeof(byte), "255"), (typeof(sbyte), "-128"), (typeof(short), "-32768"),
            (typeof(ushort), "65535"), (typeof(int), "-2147483648"), (typeof(uint), "4294967295"),
            (typeof(long), "-9223372036854775808"), (typeof(ulong), "18446744073709551615"),
            (typeof(float), "-1.25e+10"), (typeof(double), "1e-110"), (typeof(decimal), "10.0123456789"),
            (typeof(Half), "0.125"), (typeof(Int128), "-170141183460469231731687303715884105728"), (typeof(UInt128), "340282366920938463463374607431768211455"),
            (typeof(DateOnly), """ "2024-02-29" """), (typeof(TimeOnly), """ "02:03:04" """),
            (typeof(TimeSpan), """ "2.03:04:05" """), (typeof(DateTime), """ "2024-02-29T05:06:07Z" """),
            (typeof(DateTimeOffset), """ "2024-02-29T05:06:07-03:00" """),
            (typeof(Guid), """ "1df159c1-5ee7-4fba-a331-55576270ba73" """), (typeof(byte[]), """ "AP8=" """),
            (typeof(DayOfWeek), "5")
        ];
        string registrations = string.Join("\n", values.Select(v => $"[assembly: JsonSlimSerializable(typeof(global::{v.Type.FullName}))]"));
        var consumer = CompileConsumer($$"""
            using System.IO;
            using System.Text;
            using JsonSlim;
            {{registrations}}
            public static class Consumer
            {
                public static object Read<T>(string json, bool streamed) =>
                    streamed ? JsonSlimParser.Deserialize<T>(new MemoryStream(Encoding.UTF8.GetBytes(json))) :
                               JsonSlimParser.Deserialize<T>(json);
            }
            """);
        foreach (var (type, json) in values)
        {
            var read = consumer.GetMethod("Read")!.MakeGenericMethod(type).CreateDelegate<Func<string, bool, object>>();
            var expected = JsonSerializer.Deserialize(json, type);
            Assert.Equal(expected, read(json, false));
            Assert.Equal(expected, read(json, true));
        }
    }

    [Fact]
    public void WideContractsDispatchEveryMemberAndRejectNearMisses()
    {
        string[] names = Enumerable.Range(0, 48).Select(i => $"Key{i:D2}").ToArray();
        string properties = string.Join("\n", names.Select(name => $"public int {name} {{ get; set; }}"));
        var consumer = CompileConsumer($$"""
            public class Wide { {{properties}} }
            public static class Consumer
            {
                public static object Read(string json) => JsonSlimParser.Deserialize<Wide>(json);
            }
            """);
        var read = consumer.GetMethod("Read")!.CreateDelegate<Func<string, object>>();
        var members = names.Reverse().Select((name, i) => $"\"{name.Replace("K", "\\u004b")}\":{i + 1}");
        var model = read("{" + string.Join(",", members) + ",\"Kex00\":999,\"Key4z\":999,\"Key000\":999}");
        foreach (var (name, i) in names.Reverse().Select((name, i) => (name, i)))
            Assert.Equal(i + 1, model.GetType().GetProperty(name)!.GetValue(model));
    }

    [Fact]
    public void CollectionsAndRecursiveModelsRetainTheirStructureAndOwnership()
    {
        var consumer = CompileConsumer("""
            using System.Collections.Generic;
            using System.Text.Json.Serialization;
            using JsonSlim;
            public class Box<T> { public T Value { get; init; } }
            public class Tree { public int? Id { get; set; } public Tree[] Children { get; set; } }
            public class Counts : Dictionary<string, List<int?>> { }
            [JsonSlimSerializable] public record Payload(Box<Box<int>> Pair, Counts Rows, Tree Root);
            public static class Consumer
            {
                public static string Read(string json)
                {
                    var value = JsonSlimParser.Deserialize<Payload>(json);
                    return $"{value.Pair.Value.Value}/{value.Rows.GetType().Name}/{value.Rows["k"][1]}/{value.Root.Children[0].Id}";
                }
            }
            """);
        var read = consumer.GetMethod("Read")!.CreateDelegate<Func<string, string>>();
        Assert.Equal("7/Counts/9/2", read("""{"Rows":{"k":[null,9]},"Root":{"Children":[{"Id":2}]},"Pair":{"Value":{"Value":7}}}"""));
    }

    [Fact]
    public void FiniteRecursionCanPassThroughAnInheritedFieldAndNestedCollections()
    {
        var consumer = CompileConsumer("""
            using System.Collections.Generic;
            using System.IO;
            using System.Text;
            using System.Text.Json.Serialization;
            public abstract class Edges<U> { [JsonInclude] public List<Step<U>[]> Steps; }
            public class Stage<T,U> : Edges<U> { public T Value { get; set; } }
            public record Step<T>(Stage<List<T>,int> Next);
            public static class Consumer
            {
                public static bool Read(string json, bool streamed)
                {
                    using var input = new MemoryStream(Encoding.UTF8.GetBytes(json));
                    var root = streamed ? JsonSlimParser.Deserialize<Stage<string,bool>>(input)
                                        : JsonSlimParser.Deserialize<Stage<string,bool>>(json);
                    var second = root.Steps[0][0].Next;
                    return root.Value == "root" && second.Value[0] && second.Steps[0][0].Next.Value[0] == 42;
                }
            }
            """);
        var read = consumer.GetMethod("Read")!.CreateDelegate<Func<string, bool, bool>>();
        const string json = """{"Value":"root","Steps":[[{"Next":{"Value":[true],"Steps":[[{"Next":{"Value":[42]}}]]}}]]}""";
        Assert.True(read(json, false));
        Assert.True(read(json, true));
    }

    [Theory]
    [InlineData("public Choice(U value) => Value = default;")]
    [InlineData("[System.Runtime.CompilerServices.OverloadResolutionPriority(1)] public Choice(object value) => Value = default;")]
    [InlineData("[System.Runtime.CompilerServices.OverloadResolutionPriority(1)] public Choice(object value, int extra = 0) => Value = default;")]
    [InlineData("[System.Runtime.CompilerServices.OverloadResolutionPriority(1)] public Choice(object value, params int[] rest) => Value = default;")]
    public void ClosedGenericConstructorCallsPreserveTheSelectedSymbol(string competingOverload)
    {
        var consumer = CompileConsumer($$""""
            using System.Text.Json.Serialization;
            public class Choice<T,U>
            {
                public T Value { get; }
                [JsonConstructor] public Choice(T value) => Value = value;
                {{competingOverload}}
            }
            public static class Consumer
            {
                public static int Read() => JsonSlimParser.Deserialize<Choice<int,int>>("""{"Value":42}""").Value;
            }
            """");
        Assert.Equal(42, consumer.GetMethod("Read")!.CreateDelegate<Func<int>>()());
    }

    [Fact]
    public void ConstructorPriorityCannotOverrideJsonConstructorOnANonGenericModel()
    {
        var consumer = CompileConsumer(""""
            using System.Runtime.CompilerServices;
            using System.Text.Json.Serialization;
            public class Choice
            {
                public int Value { get; }
                [JsonConstructor] public Choice(int value) => Value = value;
                [OverloadResolutionPriority(1)] public Choice(object value) => Value = -1;
            }
            public static class Consumer
            {
                public static int Read() => JsonSlimParser.Deserialize<Choice>("""{"Value":42}""").Value;
            }
            """");
        Assert.Equal(42, consumer.GetMethod("Read")!.CreateDelegate<Func<int>>()());
    }

    [Fact]
    public void OptionalConstructorConstantsSurviveOmittedMembers()
    {
        var consumer = CompileConsumer("""
            public record Settings(decimal A = 1.25m, float B = float.NaN, float C = float.NegativeInfinity,
                float D = float.PositiveInfinity, float E = 1.5f, double F = double.NaN,
                double G = double.PositiveInfinity, double H = double.NegativeInfinity, double I = 0.5,
                uint J = uint.MaxValue, long K = long.MinValue, ulong L = ulong.MaxValue, string Name = "default");
            public static class Consumer
            {
                public static bool Check() => JsonSlimParser.Deserialize<Settings>("{}") == new Settings() &&
                    JsonSlimParser.Deserialize<Settings>("{\"Name\":\"override\"}") == new Settings(Name: "override");
            }
            """);
        Assert.True(consumer.GetMethod("Check")!.CreateDelegate<Func<bool>>()());
    }

    [Fact]
    public void GenericInitAccessorsHonorConstraintsOnNestedDeclaringTypes()
    {
        var consumer = CompileConsumer("""
            using System;
            using System.Collections.Generic;
            public class Outer<T> where T : unmanaged
            {
                public record Model<U,V,W,X> where U : struct where V : class, new()
                    where W : notnull where X : class, IComparable<X>
                {
                    public T A { get; init; }
                    public U B { get; init; }
                    public V C { get; init; }
                    public W D { get; init; }
                    public X E { get; init; }
                }
            }
            public class Ref { public int Id { get; set; } }
            public static class Consumer
            {
                public static string Read(string json)
                {
                    var m = JsonSlimParser.Deserialize<Outer<int>.Model<long,Ref,decimal,string>>(json);
                    return $"{m.A}/{m.B}/{m.C.Id}/{m.D}/{m.E}";
                }
            }
            """);
        var read = consumer.GetMethod("Read")!.CreateDelegate<Func<string, string>>();
        Assert.Equal("3/4/5/6/seven", read("""{"A":3,"B":4,"C":{"Id":5},"D":6,"E":"seven"}"""));
    }

    [Fact]
    public void RequiredMembersAndIgnoredOverridesAreHonoredInBothInputModes()
    {
        var consumer = CompileConsumer("""
            using JsonSlim;
            using System.IO;
            using System.Text;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using System.Diagnostics.CodeAnalysis;
            public class Parent
            {
                [JsonPropertyName("legacy")] public virtual int Hidden { get; set; }
                [JsonPropertyName("base")] public virtual int Score { get; set; }
            }
            [JsonSlimSerializable]
            public class Child : Parent
            {
                [JsonIgnore] public override int Hidden { get; set; }
                [JsonPropertyName("score")] public override int Score { get; set; }
                [JsonInclude] public required string Name;
                [JsonInclude] public int Quantity { get; internal set; }
                [JsonIgnore(Condition = JsonIgnoreCondition.WhenReading)] public int Ignored { get; set; }
                [JsonIgnore(Condition = JsonIgnoreCondition.Never)] public bool Enabled { get; set; }
            }
            [JsonSlimSerializable] public struct Item { public required int Id { get; init; } }
            [JsonSlimSerializable] public record Defaults
            {
                [SetsRequiredMembers] public Defaults() { Name = "fallback"; }
                public required string Name { get; init; }
            }
            public static class Consumer
            {
                static T Read<T>(string text, bool stream) => stream
                    ? JsonSlimParser.Deserialize<T>(new MemoryStream(Encoding.UTF8.GetBytes(text)))
                    : JsonSlimParser.Deserialize<T>(text);
                public static bool Check(bool stream)
                {
                    var child = Read<Child>("{\"Name\":\"Ada\",\"base\":4,\"score\":8,\"legacy\":9,\"Ignored\":9,\"Quantity\":5,\"Enabled\":true}", stream);
                    if (child.Name != "Ada" || child.Score != 8 || child.Hidden != 0 ||
                        child.Ignored != 0 || child.Quantity != 5 || !child.Enabled) return false;
                    if (Read<Item>("{\"Id\":3}", stream).Id != 3 || Read<Defaults>("{}", stream).Name != "fallback") return false;
                    try { Read<Item>("{}", stream); return false; }
                    catch (JsonException e) { return e.Message.Contains("Id"); }
                }
            }
            """);
        var check = consumer.GetMethod("Check")!.CreateDelegate<Func<bool, bool>>();
        Assert.True(check(false));
        Assert.True(check(true));
    }

    [Fact]
    public void ExplicitRegistrationWorksWithoutConcreteCallsAndPreservesMetadata()
    {
        var consumer = CompileConsumer("""
            using JsonSlim;
            [assembly: JsonSlimParserName("Payments")]
            [assembly: JsonSlimSerializable(typeof(int))]
            [JsonSlimSerializable] public sealed class Receipt { }
            public static class Consumer
            {
                public static object Read<T>(string json) => Payments.Deserialize<T>(json);
            }
            """);
        var assembly = consumer.Assembly;
        Assert.Equal("Payments", assembly.GetCustomAttribute<JsonSlimParserNameAttribute>()!.Name);
        Assert.Equal(typeof(int), assembly.GetCustomAttribute<JsonSlimSerializableAttribute>()!.Type);
        var receipt = assembly.GetType("Receipt")!;
        Assert.Null(receipt.GetCustomAttribute<JsonSlimSerializableAttribute>()!.Type);
        var method = consumer.GetMethod("Read")!;
        Assert.Equal(42, method.MakeGenericMethod(typeof(int)).Invoke(null, ["42"]));
        Assert.IsType(receipt, method.MakeGenericMethod(receipt).Invoke(null, ["""{"ignored":true}"""]));
    }

    [Fact]
    public void UnrelatedDeserializeCallsDoNotRegisterTheirTypes()
    {
        var consumer = CompileConsumer("""
            using System;
            using System.Text.Json;
            public static class Consumer
            {
                static T Read<T>(string json) => JsonSlimParser.Deserialize<T>(json);
                public static bool Check()
                {
                    var uri = JsonSerializer.Deserialize<Uri>("\"https://example.org/\"");
                    try { Read<Uri>("null"); return false; }
                    catch (NotSupportedException) { return uri.Host == "example.org"; }
                }
            }
            """);
        Assert.True(consumer.GetMethod("Check")!.CreateDelegate<Func<bool>>()());
    }

    [Theory]
    [InlineData("")]
    [InlineData("namespace JsonSlim { public class JsonSlimSerializableAttribute : System.Attribute { } }")]
    public void AnalyzerWithoutAReferencedRuntimeDoesNotEmitAFacade(string source)
    {
        var runtime = typeof(JsonSlimSerializableAttribute).Assembly.Location;
        var references = References.Where(reference => reference.Display != runtime);
        var input = CSharpCompilation.Create("Standalone",
            [CSharpSyntaxTree.ParseText(source)], references);
        var generator = new JsonSlim.Generator.JsonSlimGenerator();
        GeneratorDriver driver = CSharpGeneratorDriver.Create(generator);
        var result = driver.RunGenerators(input).GetRunResult();
        Assert.Empty(result.Diagnostics);
        Assert.Empty(result.GeneratedTrees);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("bad-name")]
    [InlineData("class")]
    [InlineData("Deserialize")]
    [InlineData("EnumerateArray")]
    [InlineData("@parser")]
    public void InvalidParserNamesReportAContractDiagnostic(string? name)
    {
        var (_, diagnostics) = Generate($"[assembly: JsonSlim.JsonSlimParserName({JsonSerializer.Serialize(name)})]");
        var error = Assert.Single(diagnostics);
        Assert.Equal("JSONSLIM002", error.Id);
        Assert.Contains("Invalid JsonSlim parser name", error.GetMessage());
    }

    [Fact]
    public void ExistingFacadeAndMissingAssemblyRootHaveSpecificDiagnostics()
    {
        var (_, conflict) = Generate("public class JsonSlimParser { }");
        Assert.Contains("already declared", Assert.Single(conflict).GetMessage());
        var (_, missing) = Generate("[assembly: JsonSlim.JsonSlimSerializable]");
        Assert.Contains("closed root type", Assert.Single(missing).GetMessage());
    }

    [Theory]
    [InlineData("abstract class Bad { }", "concrete", "JSONSLIM009")]
    [InlineData("class Bad { public Bad(int x) { } public Bad(string y) { } }", "constructor", "JSONSLIM010")]
    [InlineData("class Bad { [JsonConstructor] private Bad() { } }", "accessible", "JSONSLIM010")]
    [InlineData("class Bad { [JsonConstructor] public Bad() { } [JsonConstructor] public Bad(int id) { } public int Id {get;} }", "constructor", "JSONSLIM010")]
    [InlineData("class Bad { public Outer<int>.Inner<long> Property {get;set;} } class Outer<T> { public class Inner<T> { public T Value {get;init;} } }", "reuses a generic parameter name", "JSONSLIM023")]
    [InlineData("file class Bad { }", "accessible", "JSONSLIM008")]
    [InlineData("[Custom] class Bad { } class CustomAttribute : JsonConverterAttribute { }", "custom JSON conversion", "JSONSLIM020")]
    [InlineData("class Bad { public Bad(ref int id) { } public int Id {get;} }", "constructor", "JSONSLIM010")]
    [InlineData("class Bad { public Bad(string id) { } public int Id {get;} }", "parameter", "JSONSLIM016")]
    [InlineData("class Bad { [JsonInclude] private string Secret; }", "inaccessible", "JSONSLIM014")]
    [InlineData("class Bad { [JsonInclude] public int Id {get; private set;} }", "inaccessible", "JSONSLIM014")]
    [InlineData("class Bad { [JsonRequired] public int Id => 1; }", "Required", "JSONSLIM017")]
    [InlineData("class Bad { [JsonRequired, JsonIgnore] public int Id { get; set; } }", "Required", "JSONSLIM017")]
    [InlineData("class Bad { [JsonPropertyName(null)] public int Id { get; set; } }", "null JSON property name", "JSONSLIM015")]
    [InlineData("class Bad { [JsonPropertyName(\"x\")] public int A {get;set;} [JsonPropertyName(\"x\")] public int B {get;set;} }", "Duplicate JSON", "JSONSLIM018")]
    [InlineData("class Bad : List<int> { public Bad(int capacity) : base(capacity) { } }", "parameterless", "JSONSLIM011")]
    [InlineData("abstract class Bad : List<int> { }", "parameterless", "JSONSLIM011")]
    [InlineData("class Bad { public int[,] Matrix {get;set;} }", "unsupported", "JSONSLIM001")]
    [InlineData("class Bad { public (int, int) Tuple {get;set;} }", "unsupported", "JSONSLIM001")]
    [InlineData("class Bad { public Dictionary<int,int> Map {get;set;} }", "unsupported", "JSONSLIM001")]
    [InlineData("class Bad { public JsonDocument Document {get;set;} }", "unsupported", "JSONSLIM001")]
    [InlineData("class Bad { public JsonElement Element {get;set;} }", "unsupported", "JSONSLIM001")]
    [InlineData("class Bad { public Node<int> First {get;set;} } class Node<T> { public Node<List<T>> Next {get;set;} }", "Recursive generic model", "JSONSLIM022")]
    [InlineData("[JsonConverter(typeof(JsonStringEnumConverter))] class Bad { }", "JsonConverter", "JSONSLIM020")]
    [InlineData("[JsonPolymorphic] class Bad { }", "JsonPolymorphic", "JSONSLIM020")]
    [InlineData("[JsonDerivedType(typeof(Child))] class Bad { } class Child : Bad { }", "JsonDerivedType", "JSONSLIM020")]
    [InlineData("[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)] class Bad { }", "JsonUnmappedMemberHandling", "JSONSLIM020")]
    [InlineData("class Bad { [JsonExtensionData] public Dictionary<string,object> Rest {get;set;} }", "JsonExtensionData", "JSONSLIM020")]
    [InlineData("class Bad { [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] public int Id {get;set;} }", "JsonNumberHandling", "JSONSLIM020")]
    [InlineData("class Bad { [JsonObjectCreationHandling(JsonObjectCreationHandling.Populate)] public List<int> Items {get;set;} }", "JsonObjectCreationHandling", "JSONSLIM020")]
    public void UnsupportedContractsReportAnActionableErrorAtTheCall(string declaration, string expected, string diagnosticId)
    {
        var (output, diagnostics) = Generate($$"""
            using System.Collections.Generic;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            {{declaration}}
            class Consumer { object Read() => JsonSlimParser.Deserialize<Bad>("{}"); }
            """);
        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal(diagnosticId, diagnostic.Id);
        Assert.Equal("Bad", SourceAt(diagnostic.Location));
        Assert.Contains(expected, diagnostic.GetMessage(), StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(output.GetDiagnostics(), d => d.Severity == DiagnosticSeverity.Error);
    }
}
