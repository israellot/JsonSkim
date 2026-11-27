global using ProjectionBenchmarks.Models;
using System.Buffers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class JsonLibraryProjectionBenchmarks
{
    // Each case warms and verifies only the library being timed. Known incompatible
    // library/input pairs are excluded here and recorded in the comparison report.
    [ParamsSource(nameof(Cases))]
    public string Case { get; set; } = null!;
    private byte[] input = null!;
    private Func<byte[], object> read = null!;

    public static IEnumerable<string> Cases => EnumerateCases(includeUnverified: false);

    internal static IEnumerable<string> CandidateCases => EnumerateCases(includeUnverified: true);

    private static IEnumerable<string> EnumerateCases(bool includeUnverified)
    {
        // A runner can verify each candidate in a separate process, then time exactly
        // the pairs that produced a correct graph on its CPU, runtime, and stack size.
        var selected = Environment.GetEnvironmentVariable("SIMDJSON_VERIFIED_PROJECTION_CASES")?
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToHashSet(StringComparer.Ordinal);
        string[] datasets = ["twitter", "twitter_compact", "twitter_compact_distinct", "citm_catalog", "citm_catalog_compact", "canada", "request_batch"];
#if LEGACY_UTF8JSON
        // A port control in this run keeps the comparison paired despite the
        // original library and its fork shipping the same assembly identity.
        string[] libraries = ["Port", "Utf8Json"];
#else
        string[] libraries = ["Port", "SystemTextJson", "SpanJson", "ZCS.Utf8Json", "Swifter.Json", "SwifterFast", "NetJSON", "GenJson", "GenJsonMinify", "JsonSrcGen", "NoJsonSchema"];
#endif
        foreach (var dataset in datasets)
        foreach (var library in libraries)
        {
            if (library == "GenJsonMinify" && dataset is not ("twitter" or "citm_catalog" or "canada")) continue;
            string key = dataset + "/" + library;
            if (includeUnverified || selected is not null)
            {
                if (includeUnverified || selected!.Contains(key)) yield return key;
                continue;
            }
            // Original Arm64 comparison defaults for runs without an explicit preflight.
            if (library == "GenJson" && dataset is "twitter" or "citm_catalog" or "canada") continue;
            if (library == "JsonSrcGen" && dataset is "citm_catalog" or "citm_catalog_compact" or "request_batch") continue;
#if LEGACY_UTF8JSON
            if (dataset == "canada") continue;
#endif
            yield return key;
        }
    }

    [GlobalSetup]
    public void SetUp()
    {
        var parts = Case.Split('/');
        string dataset = parts[0], library = parts[1];
        if (library is "Utf8Json" or "ZCS.Utf8Json")
            Console.WriteLine($"{library} module: {typeof(global::Utf8Json.JsonSerializer).Module.ModuleVersionId}");
        if (library == "SwifterFast")
            library = dataset.Contains("_compact", StringComparison.Ordinal) || dataset == "request_batch" ? "SwifterCompact" : "SwifterStandard";
        if (dataset == "request_batch")
        {
            // Some libraries require an exact byte[]. All libraries receive this same
            // complete array; fixture construction and copying occur before timing.
            input = LargeBatchProjectionBenchmarks.CreateBatch().ToArray();
            read = Bind<RequestBatch>(library, b => BatchFastContext.DeserializeRequestBatch(b)!, BatchFrameworkContext.Default.RequestBatch);
            var nativeRoot = Deserialize();
            if (library == "NoJsonSchema")
            {
                var nextNativeRoot = Deserialize();
                LargeBatchProjectionBenchmarks.Verify((RequestBatch)NoJsonSchemaCompetitor.ToBenchmarkModel(nativeRoot));
                LargeBatchProjectionBenchmarks.Verify((RequestBatch)NoJsonSchemaCompetitor.ToBenchmarkModel(nextNativeRoot));
                NoJsonSchemaCompetitor.VerifyFresh(nativeRoot, nextNativeRoot);
                return;
            }
            var first = (RequestBatch)nativeRoot;
            var second = (RequestBatch)Deserialize();
            LargeBatchProjectionBenchmarks.Verify(first);
            LargeBatchProjectionBenchmarks.Verify(second);
            RequireFresh(first, second, first.Requests, second.Requests, first.Requests[0], second.Requests[0]);
            return;
        }
        input = PocoProjectionBenchmarks.LoadInput(dataset, out string model, out byte[] original);
        read = model switch
        {
            "twitter" => Bind<TwitterFeed>(library, b => PocoFastContext.DeserializeTwitterFeed(b)!, PocoFrameworkContext.Default.TwitterFeed),
            "citm_catalog" => Bind<ConcertCatalog>(library, b => PocoFastContext.DeserializeConcertCatalog(b)!, PocoFrameworkContext.Default.ConcertCatalog),
            "canada" => Bind<FeatureCollection>(library, b => PocoFastContext.DeserializeFeatureCollection(b)!, PocoFrameworkContext.Default.FeatureCollection),
            _ => throw new InvalidOperationException(model)
        };
        using var reference = JsonDocument.Parse(original);
        var result = Deserialize();
        var next = Deserialize();
        if (library == "NoJsonSchema")
        {
            PocoProjectionBenchmarks.Verify(reference.RootElement, NoJsonSchemaCompetitor.ToBenchmarkModel(result));
            PocoProjectionBenchmarks.Verify(reference.RootElement, NoJsonSchemaCompetitor.ToBenchmarkModel(next));
            NoJsonSchemaCompetitor.VerifyFresh(result, next);
            return;
        }
        PocoProjectionBenchmarks.Verify(reference.RootElement, result);
        PocoProjectionBenchmarks.Verify(reference.RootElement, next);
        switch (result, next)
        {
            case (TwitterFeed a, TwitterFeed b):
                RequireFresh(a, b, a.Statuses, b.Statuses, a.Statuses[0].User, b.Statuses[0].User);
                break;
            case (ConcertCatalog a, ConcertCatalog b):
                RequireFresh(a, b, a.Performances, b.Performances, a.Performances[0], b.Performances[0]);
                break;
            case (FeatureCollection a, FeatureCollection b):
                RequireFresh(a, b, a.Features, b.Features, a.Features[0].Geometry, b.Features[0].Geometry);
                break;
        }
    }

    private static void RequireFresh(object root, object nextRoot, Array values, Array nextValues, object item, object nextItem)
    {
        if (ReferenceEquals(root, nextRoot) || ReferenceEquals(values, nextValues) || ReferenceEquals(item, nextItem))
            throw new InvalidOperationException("Deserializations must return independent POCO graphs.");
    }

    private static Func<byte[], object> Bind<T>(string library, Func<byte[], T> port, JsonTypeInfo<T> metadata) where T : class =>
        library switch
        {
            "Port" => port,
            "SystemTextJson" => b => JsonSerializer.Deserialize(b, metadata)!,
            "SpanJson" => Utf8Competitors.ReadSpanJson<T>,
            "Utf8Json" or "ZCS.Utf8Json" => Utf8Competitors.ReadUtf8Json<T>,
#pragma warning disable CA2252 // Swifter.Json marks its net7 assembly as preview.
            "Swifter.Json" => b => Swifter.Json.JsonFormatter.DeserializeObject<T>(b.AsSpan(), Encoding.UTF8)!,
            "SwifterCompact" => b => Swifter.Json.JsonFormatter.DeserializeObject<T>(b.AsSpan(), Encoding.UTF8,
                Swifter.Json.JsonFormatterOptions.Default | Swifter.Json.JsonFormatterOptions.DeflateDeserialize)!,
            "SwifterStandard" => b => Swifter.Json.JsonFormatter.DeserializeObject<T>(b.AsSpan(), Encoding.UTF8,
                Swifter.Json.JsonFormatterOptions.Default | Swifter.Json.JsonFormatterOptions.StandardDeserialize)!,
#pragma warning restore CA2252
            "NetJSON" => b => NetJsonCompetitor.Read<T>(b),
            "GenJson" => b => GenJsonCompetitor.Read<T>(b),
            "GenJsonMinify" => ReadMinified<T>,
            "JsonSrcGen" => b => JsonSrcGenCompetitor.Read<T>(b),
            "NoJsonSchema" => NoJsonSchemaCompetitor.Bind<T>(),
            _ => throw new ArgumentOutOfRangeException(nameof(library))
        };

    // GenJson documents compact input as a precondition. For this separate pipeline
    // measure the whitespace pass, pool rental, parsing and pool return together.
    private static T ReadMinified<T>(byte[] input) where T : class
    {
        byte[] buffer = ArrayPool<byte>.Shared.Rent(input.Length);
        try
        {
            int written = PocoProjectionBenchmarks.CopyWithoutWhitespace(input, buffer);
            return GenJsonCompetitor.Read<T>(buffer.AsSpan(0, written));
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    [Benchmark]
    public object Deserialize() => read(input);
}
