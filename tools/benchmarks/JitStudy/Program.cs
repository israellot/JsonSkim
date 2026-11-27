using System.Diagnostics;
using System.Reflection;
using System.Runtime.Loader;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

if (args is ["--check-mask", var parserAssembly])
{
    var reader = Assembly.LoadFrom(parserAssembly).GetType("IsraelLot.SimdJson.ProjectionReader", throwOnError: true)!;
    reader.GetMethod("VerifyStudyMask")!.CreateDelegate<Action>()();
    return;
}

if (args is ["--dump", var variant, var dataset])
{
    var bench = new JitProjectionBenchmarks { Variant = variant, Dataset = dataset };
    bench.SetUp();
    var timer = Stopwatch.StartNew();
    int count = 0;
    do
    {
        GC.KeepAlive(bench.Parse());
        count++;
    }
    while (count < 128 || timer.Elapsed < TimeSpan.FromSeconds(3));
    Console.Error.WriteLine($"Warmed {variant}/{dataset} for {count} parses in {timer.Elapsed.TotalSeconds:F1}s.");
    return;
}

BenchmarkSwitcher.FromAssembly(typeof(JitProjectionBenchmarks).Assembly).Run(args);

[MemoryDiagnoser]
public class JitProjectionBenchmarks
{
    [ParamsSource(nameof(Variants))]
    public string Variant { get; set; } = null!;

    [ParamsSource(nameof(Datasets))]
    public string Dataset { get; set; } = null!;

    public static IEnumerable<string> Variants => Values("JSON_JIT_VARIANTS", "baseline");
    public static IEnumerable<string> Datasets => Values("JSON_JIT_DATASETS", "twitter_compact,twitter_compact_distinct,canada,request_batch");

    private Func<object> parse = null!;
    private static string[] Values(string variable, string defaults) =>
        (Environment.GetEnvironmentVariable(variable) ?? defaults)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    [GlobalSetup]
    public void SetUp()
    {
        string builds = Environment.GetEnvironmentVariable("JSON_JIT_BUILDS")
            ?? throw new InvalidOperationException("Set JSON_JIT_BUILDS to the absolute directory containing the built variants.");
        if (!Path.IsPathFullyQualified(builds))
            throw new ArgumentException("JSON_JIT_BUILDS must be absolute so BenchmarkDotNet child processes see the same builds.");
        if (Variant is "." or ".." || Path.GetFileName(Variant) != Variant)
            throw new ArgumentException($"Invalid variant directory name: {Variant}");

        const string project = "IsraelLot.SimdJson.Benchmarks";
        string path = Path.Combine(builds, Variant, "benchmarks", project, "bin", "Release", "net10.0", project + ".dll");
        var loader = new VariantLoadContext(path);
        var assembly = loader.LoadFromAssemblyPath(path);
        var runtime = loader.LoadFromAssemblyName(new AssemblyName("IsraelLot.SimdJson"));
        if (AssemblyLoadContext.GetLoadContext(runtime) != loader ||
            Path.GetDirectoryName(runtime.Location) != Path.GetDirectoryName(path))
            throw new InvalidOperationException($"The runtime was loaded outside the {Variant} benchmark directory.");
        Console.WriteLine($"Variant {Variant}: runtime module {runtime.ManifestModule.ModuleVersionId}.");
        bool batch = Dataset == "request_batch";
        string benchmark = batch ? "LargeBatchProjectionBenchmarks" :
            Dataset.StartsWith("names_", StringComparison.Ordinal) ? "PropertyDispatchBenchmarks" : "PocoProjectionBenchmarks";
        var type = assembly.GetType(benchmark, throwOnError: true)!;
        var instance = Activator.CreateInstance(type)!;
        if (!batch) type.GetProperty("Dataset")!.SetValue(instance, Dataset);

        // The existing setup independently checks projection counts, order and selected values.
        type.GetMethod("SetUp")!.CreateDelegate<Action>(instance)();
        parse = type.GetMethod("SimdJsonSourceGenerated")!.CreateDelegate<Func<object>>(instance);
    }

    [Benchmark]
    public object Parse() => parse();

    // The variants share assembly names. Resolve each variant's parser, generated model
    // and dependencies from its own build. Framework assemblies fall back to the runtime.
    private sealed class VariantLoadContext(string path) : AssemblyLoadContext
    {
        private readonly AssemblyDependencyResolver resolver = new(path);

        protected override Assembly? Load(AssemblyName name)
        {
            string? assemblyPath = resolver.ResolveAssemblyToPath(name);
            return assemblyPath is null ? null : LoadFromAssemblyPath(assemblyPath);
        }

        protected override nint LoadUnmanagedDll(string name)
        {
            string? libraryPath = resolver.ResolveUnmanagedDllToPath(name);
            return libraryPath is null ? 0 : LoadUnmanagedDllFromPath(libraryPath);
        }
    }
}
