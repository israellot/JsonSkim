using System.Collections;
using System.Text.Json;
using JsonSlim;
using JsonSlimConformance;

[assembly: JsonSlimSerializable(typeof(string))]
[assembly: JsonSlimSerializable(typeof(bool))]
[assembly: JsonSlimSerializable(typeof(double))]
[assembly: JsonSlimSerializable(typeof(string[]))]
[assembly: JsonSlimSerializable(typeof(bool?[]))]
[assembly: JsonSlimSerializable(typeof(double?[]))]

internal static class SelectedRoots
{
    // Choose a target only when it can represent the entire fixture.
    internal static bool Verify(string file, byte[] json)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        switch (root.ValueKind)
        {
            case JsonValueKind.String or JsonValueKind.Null:
                Compare<string?>(file, json);
                break;
            case JsonValueKind.Number:
                Compare<double>(file, json);
                break;
            case JsonValueKind.True or JsonValueKind.False:
                Compare<bool>(file, json);
                break;
            case JsonValueKind.Array when root.EnumerateArray().All(e => e.ValueKind is JsonValueKind.Null or JsonValueKind.Number):
                Compare<double?[]>(file, json);
                break;
            case JsonValueKind.Array when root.EnumerateArray().All(e => e.ValueKind is JsonValueKind.Null or JsonValueKind.String):
                Compare<string?[]>(file, json);
                break;
            case JsonValueKind.Array when root.EnumerateArray().All(e => e.ValueKind is JsonValueKind.Null or JsonValueKind.True or JsonValueKind.False):
                Compare<bool?[]>(file, json);
                break;
            default:
                return false;
        }
        return true;
    }

    private static void Compare<T>(string file, byte[] json)
    {
        var expected = JsonSerializer.Deserialize<T>(json);
        using var stream = new ShortReadStream(json);
        var equality = StructuralComparisons.StructuralEqualityComparer;
        if (!equality.Equals(expected, JsonSlimParser.Deserialize<T>(json)) ||
            !equality.Equals(expected, JsonSlimParser.Deserialize<T>(stream)))
            throw new InvalidDataException($"Selected root {typeof(T)} disagrees with the reference reader on {file}.");

        byte[] trailing = [.. json, .. " null"u8];
        RejectTrailing(() => JsonSlimParser.Deserialize<T>(trailing));
        using var trailingStream = new ShortReadStream(trailing);
        RejectTrailing(() => JsonSlimParser.Deserialize<T>(trailingStream));

        void RejectTrailing(Action decode)
        {
            try { decode(); }
            catch (JsonException) { return; }
            throw new InvalidDataException($"Accepted trailing input after {file}.");
        }
    }
}
