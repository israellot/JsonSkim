using BenchmarkDotNet.Attributes;
using System.Buffers.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using IsraelLot.SimdJson;

[MemoryDiagnoser]
public class PocoProjectionBenchmarks
{
    [Params("twitter", "twitter_compact", "twitter_compact_distinct", "citm_catalog", "citm_catalog_compact", "canada")]
    public string Dataset { get; set; } = null!;
    private byte[] _utf8 = null!;
    private string _model = null!;

    [GlobalSetup]
    public void SetUp()
    {
        _utf8 = LoadInput(Dataset, out _model, out byte[] original);
        using var source = JsonDocument.Parse(original);
        Verify(source.RootElement, SystemTextJsonSourceGenerated());
        Verify(source.RootElement, SystemTextJsonReflection());
        Verify(source.RootElement, SimdJsonSourceGenerated());
    }

    internal static byte[] LoadInput(string dataset, out string model, out byte[] original)
    {
        const string suffix = "_compact";
        bool distinct = dataset == "twitter_compact_distinct";
        bool compact = distinct || dataset.EndsWith(suffix, StringComparison.Ordinal);
        model = distinct ? "twitter" : compact ? dataset[..^suffix.Length] : dataset;
        original = Datasets.Load(model);
        byte[] bytes = compact ? RemoveWhitespace(original) : original;
        return distinct ? AddDistinctObjectOrdinals(bytes) : bytes;
    }

    [Benchmark(Baseline = true)]
    public object SystemTextJsonSourceGenerated() => _model switch
    {
        "twitter" => JsonSerializer.Deserialize(_utf8, PocoFrameworkContext.Default.TwitterFeed)!,
        "citm_catalog" => JsonSerializer.Deserialize(_utf8, PocoFrameworkContext.Default.ConcertCatalog)!,
        "canada" => JsonSerializer.Deserialize(_utf8, PocoFrameworkContext.Default.FeatureCollection)!,
        _ => throw new InvalidOperationException()
    };

    [Benchmark]
    public object SystemTextJsonReflection() => _model switch
    {
        "twitter" => JsonSerializer.Deserialize<TwitterFeed>(_utf8)!,
        "citm_catalog" => JsonSerializer.Deserialize<ConcertCatalog>(_utf8)!,
        "canada" => JsonSerializer.Deserialize<FeatureCollection>(_utf8)!,
        _ => throw new InvalidOperationException()
    };

    [Benchmark]
    public object SimdJsonSourceGenerated() => _model switch
    {
        "twitter" => PocoFastContext.DeserializeTwitterFeed(_utf8)!,
        "citm_catalog" => PocoFastContext.DeserializeConcertCatalog(_utf8)!,
        "canada" => PocoFastContext.DeserializeFeatureCollection(_utf8)!,
        _ => throw new InvalidOperationException()
    };

    // Input was validated above. Copy every original byte except insignificant
    // whitespace, preserving string escapes and numeric spellings exactly.
    private static byte[] RemoveWhitespace(byte[] original)
    {
        byte[] compact = new byte[original.Length];
        int length = CopyWithoutWhitespace(original, compact);
        return compact.AsSpan(0, length).ToArray();
    }

    internal static int CopyWithoutWhitespace(ReadOnlySpan<byte> original, Span<byte> compact)
    {
        int length = 0;
        bool inString = false;
        bool escaped = false;
        foreach (byte b in original)
        {
            if (inString)
            {
                if (escaped) escaped = false;
                else if (b == '\\') escaped = true;
                else if (b == '"') inString = false;
            }
            else if (b is (byte)' ' or (byte)'\t' or (byte)'\r' or (byte)'\n')
                continue;
            else
                inString = b == '"';
            compact[length++] = b;
        }
        return length;
    }

    // The pinned Twitter input has 1,264 objects. Adding one unique property per
    // object grows the 466,906-byte compact input to 492,340 bytes. Existing
    // token bytes are copied verbatim, including string escapes and number spellings.
    private static byte[] AddDistinctObjectOrdinals(byte[] compact)
    {
        var reader = new Utf8JsonReader(compact);
        using var result = new MemoryStream(compact.Length);
        Span<byte> digits = stackalloc byte[10];
        int copied = 0;
        int ordinal = 0;
        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.PropertyName && reader.ValueTextEquals("__pocoOrdinal"u8))
                throw new InvalidDataException("The ordinal property already exists in the source fixture.");
            if (reader.TokenType != JsonTokenType.StartObject) continue;
            int afterOpeningBrace = checked((int)reader.BytesConsumed);
            result.Write(compact.AsSpan(copied, afterOpeningBrace - copied));
            result.Write("\"__pocoOrdinal\":"u8);
            if (!Utf8Formatter.TryFormat(ordinal++, digits, out int written))
                throw new InvalidOperationException("Could not format the object ordinal.");
            result.Write(digits[..written]);
            if (compact[afterOpeningBrace] != '}') result.WriteByte((byte)',');
            copied = afterOpeningBrace;
        }
        result.Write(compact.AsSpan(copied));
        return result.ToArray();
    }

    internal static void Verify(JsonElement source, object value)
    {
        switch (value)
        {
            case TwitterFeed feed:
                var statuses = source.GetProperty("statuses"u8);
                Require(feed.Statuses.Length == statuses.GetArrayLength());
                int statusIndex = 0;
                foreach (var status in statuses.EnumerateArray())
                {
                    var result = feed.Statuses[statusIndex++];
                    Require(result.Id == status.GetProperty("id"u8).GetInt64());
                    Require(result.User.ScreenName == status.GetProperty("user"u8).GetProperty("screen_name"u8).GetString());
                }
                break;
            case ConcertCatalog catalog:
                var performances = source.GetProperty("performances"u8);
                Require(catalog.Performances.Length == performances.GetArrayLength());
                int performanceIndex = 0;
                foreach (var performance in performances.EnumerateArray())
                {
                    var result = catalog.Performances[performanceIndex++];
                    Require(result.EventId == performance.GetProperty("eventId"u8).GetInt64());
                    Require(result.Start == performance.GetProperty("start"u8).GetInt64());
                }
                break;
            case FeatureCollection collection:
                var features = source.GetProperty("features"u8);
                Require(collection.Type == source.GetProperty("type"u8).GetString());
                Require(collection.Features.Length == features.GetArrayLength());
                int featureIndex = 0;
                foreach (var feature in features.EnumerateArray())
                {
                    var result = collection.Features[featureIndex++];
                    Require(result.Type == feature.GetProperty("type"u8).GetString());
                    Require(result.Properties.Name == feature.GetProperty("properties"u8).GetProperty("name"u8).GetString());
                    Require(result.Geometry.Type == feature.GetProperty("geometry"u8).GetProperty("type"u8).GetString());
                }
                break;
            default:
                throw new InvalidOperationException("Unexpected projection result.");
        }
    }

    private static void Require(bool condition)
    {
        if (!condition) throw new InvalidOperationException("Projected POCO differs from the input JSON.");
    }
}

[JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Metadata)]
[JsonSerializable(typeof(TwitterFeed))]
[JsonSerializable(typeof(ConcertCatalog))]
[JsonSerializable(typeof(FeatureCollection))]
internal partial class PocoFrameworkContext : JsonSerializerContext { }

[SimdJsonSerializable(typeof(TwitterFeed))]
[SimdJsonSerializable(typeof(ConcertCatalog))]
[SimdJsonSerializable(typeof(FeatureCollection))]
internal static partial class PocoFastContext { }
