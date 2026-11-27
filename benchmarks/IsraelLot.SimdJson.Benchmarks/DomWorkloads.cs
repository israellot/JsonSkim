using System.Text.Json;
using IsraelLot.SimdJson;

internal static class DomWorkloads
{
    // Use matching strongly typed loops to exercise each DOM's ordinary public API.
    // Hash decoded UTF-16 text, numeric values and container boundaries in document order.
    private const ulong Seed = 14695981039346656037UL;
    private const ulong EndObject = 0x100;
    private const ulong EndArray = 0x101;

    internal static ulong Select(string dataset, JsonElement root)
    {
        ulong hash = Seed;
        switch (dataset)
        {
            case "orders":
                foreach (var order in root.GetProperty("orders"u8).EnumerateArray())
                    hash = Mix(hash, (ulong)order.GetProperty("id"u8).GetInt64());
                break;
            case "twitter":
                foreach (var status in root.GetProperty("statuses"u8).EnumerateArray())
                {
                    hash = Mix(hash, (ulong)status.GetProperty("id"u8).GetInt64());
                    hash = MixString(hash, status.GetProperty("user"u8).GetProperty("screen_name"u8).GetString()!);
                }
                break;
            case "citm_catalog":
                foreach (var performance in root.GetProperty("performances"u8).EnumerateArray())
                {
                    hash = Mix(hash, (ulong)performance.GetProperty("eventId"u8).GetInt64());
                    hash = Mix(hash, (ulong)performance.GetProperty("start"u8).GetInt64());
                }
                break;
            case "canada":
                foreach (var feature in root.GetProperty("features"u8).EnumerateArray())
                {
                    var coordinates = feature.GetProperty("geometry"u8).GetProperty("coordinates"u8);
                    foreach (var ring in coordinates.EnumerateArray())
                    {
                        var points = ring.EnumerateArray();
                        if (!points.MoveNext()) throw new InvalidDataException("Expected a nonempty polygon ring.");
                        foreach (var ordinate in points.Current.EnumerateArray())
                            hash = Mix(hash, BitConverter.DoubleToUInt64Bits(ordinate.GetDouble()));
                    }
                }
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(dataset), dataset, "Unknown projection.");
        }
        return hash;
    }

    internal static ulong Full(JsonElement root) => Visit(Seed, root);

    private static ulong Visit(ulong hash, JsonElement value)
    {
        var kind = value.ValueKind;
        hash = Mix(hash, (ulong)kind);
        switch (kind)
        {
            case JsonValueKind.Object:
                foreach (var property in value.EnumerateObject())
                {
                    hash = MixString(hash, property.Name);
                    hash = Visit(hash, property.Value);
                }
                return Mix(hash, EndObject);
            case JsonValueKind.Array:
                foreach (var item in value.EnumerateArray())
                    hash = Visit(hash, item);
                return Mix(hash, EndArray);
            case JsonValueKind.String:
                return MixString(hash, value.GetString()!);
            case JsonValueKind.Number:
                return Mix(hash, BitConverter.DoubleToUInt64Bits(value.GetDouble()));
            case JsonValueKind.True:
            case JsonValueKind.False:
                return Mix(hash, value.GetBoolean() ? 1UL : 0UL);
            case JsonValueKind.Null:
                return hash;
            default:
                throw new InvalidDataException($"Unexpected JSON value kind {kind}.");
        }
    }

    internal static ulong Select(string dataset, SimdJsonElement root)
    {
        ulong hash = Seed;
        switch (dataset)
        {
            case "orders":
                foreach (var order in root.GetProperty("orders"u8).EnumerateArray())
                    hash = Mix(hash, (ulong)order.GetProperty("id"u8).GetInt64());
                break;
            case "twitter":
                foreach (var status in root.GetProperty("statuses"u8).EnumerateArray())
                {
                    hash = Mix(hash, (ulong)status.GetProperty("id"u8).GetInt64());
                    hash = MixString(hash, status.GetProperty("user"u8).GetProperty("screen_name"u8).GetString()!);
                }
                break;
            case "citm_catalog":
                foreach (var performance in root.GetProperty("performances"u8).EnumerateArray())
                {
                    hash = Mix(hash, (ulong)performance.GetProperty("eventId"u8).GetInt64());
                    hash = Mix(hash, (ulong)performance.GetProperty("start"u8).GetInt64());
                }
                break;
            case "canada":
                foreach (var feature in root.GetProperty("features"u8).EnumerateArray())
                {
                    var coordinates = feature.GetProperty("geometry"u8).GetProperty("coordinates"u8);
                    foreach (var ring in coordinates.EnumerateArray())
                    {
                        var points = ring.EnumerateArray();
                        if (!points.MoveNext()) throw new InvalidDataException("Expected a nonempty polygon ring.");
                        foreach (var ordinate in points.Current.EnumerateArray())
                            hash = Mix(hash, BitConverter.DoubleToUInt64Bits(ordinate.GetDouble()));
                    }
                }
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(dataset), dataset, "Unknown projection.");
        }
        return hash;
    }

    internal static ulong Full(SimdJsonElement root) => Visit(Seed, root);

    private static ulong Visit(ulong hash, SimdJsonElement value)
    {
        var kind = value.ValueKind;
        hash = Mix(hash, (ulong)kind);
        switch (kind)
        {
            case JsonValueKind.Object:
                foreach (var property in value.EnumerateObject())
                {
                    hash = MixString(hash, property.Name);
                    hash = Visit(hash, property.Value);
                }
                return Mix(hash, EndObject);
            case JsonValueKind.Array:
                foreach (var item in value.EnumerateArray())
                    hash = Visit(hash, item);
                return Mix(hash, EndArray);
            case JsonValueKind.String:
                return MixString(hash, value.GetString()!);
            case JsonValueKind.Number:
                return Mix(hash, BitConverter.DoubleToUInt64Bits(value.GetDouble()));
            case JsonValueKind.True:
            case JsonValueKind.False:
                return Mix(hash, value.GetBoolean() ? 1UL : 0UL);
            case JsonValueKind.Null:
                return hash;
            default:
                throw new InvalidDataException($"Unexpected JSON value kind {kind}.");
        }
    }

    private static ulong Mix(ulong hash, ulong value) => unchecked((hash ^ value) * 1099511628211UL);

    private static ulong MixString(ulong hash, string value)
    {
        hash = Mix(hash, (ulong)value.Length);
        foreach (char character in value)
            hash = Mix(hash, character);
        return hash;
    }
}
