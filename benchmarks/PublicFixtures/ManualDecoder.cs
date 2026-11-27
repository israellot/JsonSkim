using System.Text.Json;

namespace PublicFixtureStudy;

internal static class ManualDecoder
{
    internal static ProductKey Product(ReadOnlySpan<byte> json)
    {
        var r = new Utf8JsonReader(json);
        Read(ref r);
        Expect(ref r, JsonTokenType.StartObject);
        int sku = 0;
        decimal price = 0;
        bool onSale = false;
        while (Property(ref r))
        {
            if (r.ValueTextEquals("sku"u8)) { Read(ref r); sku = r.GetInt32(); }
            else if (r.ValueTextEquals("salePrice"u8)) { Read(ref r); price = r.GetDecimal(); }
            else if (r.ValueTextEquals("onSale"u8)) { Read(ref r); onSale = r.GetBoolean(); }
            else SkipProperty(ref r);
        }
        Complete(ref r);
        return new(sku, price, onSale);
    }

    internal static EventKey[]? Events(ReadOnlySpan<byte> json)
    {
        var r = new Utf8JsonReader(json);
        Read(ref r);
        if (r.TokenType == JsonTokenType.Null) { Complete(ref r); return null; }
        Expect(ref r, JsonTokenType.StartArray);
        var result = new List<EventKey>();
        Read(ref r);
        while (r.TokenType != JsonTokenType.EndArray)
        {
            Expect(ref r, JsonTokenType.StartObject);
            string? type = null;
            RepositoryKey repo = default;
            DateTimeOffset created = default;
            while (Property(ref r))
            {
                if (r.ValueTextEquals("type"u8)) { Read(ref r); type = r.GetString(); }
                else if (r.ValueTextEquals("repo"u8)) { Read(ref r); repo = Repository(ref r); }
                else if (r.ValueTextEquals("created_at"u8)) { Read(ref r); created = r.GetDateTimeOffset(); }
                else SkipProperty(ref r);
            }
            result.Add(new(type, repo, created));
            Read(ref r);
        }
        Complete(ref r);
        return result.ToArray();
    }

    private static RepositoryKey Repository(ref Utf8JsonReader r)
    {
        Expect(ref r, JsonTokenType.StartObject);
        string? name = null;
        while (Property(ref r))
        {
            if (r.ValueTextEquals("name"u8)) { Read(ref r); name = r.GetString(); }
            else SkipProperty(ref r);
        }
        return new(name);
    }

    internal static UpdateCatalog? Catalog(ReadOnlySpan<byte> json)
    {
        var r = new Utf8JsonReader(json);
        Read(ref r);
        if (r.TokenType == JsonTokenType.Null) { Complete(ref r); return null; }
        Expect(ref r, JsonTokenType.StartObject);
        Dictionary<string, PluginVersion>? plugins = null;
        while (Property(ref r))
        {
            if (r.ValueTextEquals("plugins"u8)) { Read(ref r); plugins = Plugins(ref r); }
            else SkipProperty(ref r);
        }
        Complete(ref r);
        return new(plugins);
    }

    private static Dictionary<string, PluginVersion>? Plugins(ref Utf8JsonReader r)
    {
        if (r.TokenType == JsonTokenType.Null) return null;
        Expect(ref r, JsonTokenType.StartObject);
        var result = new Dictionary<string, PluginVersion>();
        while (Property(ref r))
        {
            string key = r.GetString()!;
            Read(ref r);
            Expect(ref r, JsonTokenType.StartObject);
            string? version = null, requiredCore = null;
            while (Property(ref r))
            {
                if (r.ValueTextEquals("version"u8)) { Read(ref r); version = r.GetString(); }
                else if (r.ValueTextEquals("requiredCore"u8)) { Read(ref r); requiredCore = r.GetString(); }
                else SkipProperty(ref r);
            }
            result[key] = new(version, requiredCore);
        }
        return result;
    }

    private static void Read(ref Utf8JsonReader r)
    {
        if (!r.Read()) throw new JsonException("Unexpected end of input.");
    }

    private static bool Property(ref Utf8JsonReader r)
    {
        Read(ref r);
        if (r.TokenType == JsonTokenType.EndObject) return false;
        Expect(ref r, JsonTokenType.PropertyName);
        return true;
    }

    private static void SkipProperty(ref Utf8JsonReader r)
    {
        Read(ref r);
        r.Skip();
    }

    private static void Expect(ref Utf8JsonReader r, JsonTokenType type)
    {
        if (r.TokenType != type) throw new JsonException($"Expected {type}.");
    }

    private static void Complete(ref Utf8JsonReader r)
    {
        if (r.Read()) throw new JsonException("Trailing value.");
    }
}
