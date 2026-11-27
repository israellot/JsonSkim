using System.Diagnostics;
using JsonSkim.Generator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

const int warmups = 4;
const int samples = 16;
var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
    .Append(typeof(JsonSkim.JsonSkimSerializableAttribute).Assembly.Location).Distinct()
    .Select(path => MetadataReference.CreateFromFile(path)).ToArray();
foreach (string workload in new[] { "Unrelated body", "Unrelated body (calls)", "One root", "Shared model" })
{
    bool useCalls = workload == "Unrelated body (calls)";
    string marker = useCalls ? "" : "[JsonSkimSerializable]";
    var models = CSharpSyntaxTree.ParseText("using JsonSkim;\n" + string.Join("\n",
        Enumerable.Range(1, 127).Select(i => $"{marker} internal record Row{i}(int Id, Detail Value);")) +
        (useCalls ? " class Consumer {" + string.Join("\n", Enumerable.Range(0, 128).Select(i =>
            $"static Row{i} Read{i}(string json) => JsonSkimParser.Deserialize<Row{i}>(json);")) + "}" : ""));
    SyntaxTree Edit(int i) => CSharpSyntaxTree.ParseText($$"""
        using JsonSkim;
        {{marker}} internal record Row0(int Id{{(workload == "One root" ? i : 0)}}, Detail Value);
        internal record Detail(string Name{{(workload == "Shared model" ? i : 0)}});
        class Logic { int Value() => {{i}}; }
        """, path: "Edit.cs");
    var edited = Edit(0);
    var compilation = CSharpCompilation.Create("Consumer", [models, edited], references,
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    int bindings = 0;
    GeneratorDriver driver = CSharpGeneratorDriver.Create([new ProjectionGenerator(_ => bindings++).AsSourceGenerator()],
        driverOptions: new GeneratorDriverOptions(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true));
    driver = driver.RunGenerators(compilation);
    var elapsed = new List<double>();
    var allocations = new List<long>();
    int emissions = 0;
    for (int i = 1; i <= warmups + samples; i++)
    {
        var next = Edit(i);
        compilation = compilation.ReplaceSyntaxTree(edited, next);
        edited = next;
        if (i == warmups + 1) bindings = 0;
        long bytes = GC.GetAllocatedBytesForCurrentThread();
        long start = Stopwatch.GetTimestamp();
        driver = driver.RunGenerators(compilation);
        var duration = Stopwatch.GetElapsedTime(start);
        bytes = GC.GetAllocatedBytesForCurrentThread() - bytes;
        var result = driver.GetRunResult().Results.Single();
        if (!result.Diagnostics.IsEmpty || result.GeneratedSources.Length != 1)
            throw new InvalidOperationException("The probe expected one valid parser.");
        if (i <= warmups) continue;
        var reason = result.TrackedSteps["EmitParser"].Single().Outputs.Single().Reason;
        if (reason != IncrementalStepRunReason.Cached) emissions++;
        elapsed.Add(duration.TotalMilliseconds);
        allocations.Add(bytes);
    }
    elapsed.Sort();
    allocations.Sort();
    Console.WriteLine($"{workload}: {bindings} reader binds, {emissions}/{samples} emissions, " +
        $"{(elapsed[samples / 2 - 1] + elapsed[samples / 2]) / 2:F2} ms median, {(allocations[samples / 2 - 1] + allocations[samples / 2]) / (2 * 1048576.0):F2} MiB median.");
}
