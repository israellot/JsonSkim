using System.Text.Json;
using JsonSkimConformance;

var paths = Directory.GetFiles(args.Single(), "*.json");
Verify("span", json => JsonSkimParser.Deserialize<ConformanceProbe>(json, maxDepth: 1024));
Verify("short-read stream", json =>
{
    using var stream = new ShortReadStream(json);
    return JsonSkimParser.Deserialize<ConformanceProbe>(stream, maxDepth: 1024);
});

int selected = paths.Where(path => Path.GetFileName(path).StartsWith("y_", StringComparison.Ordinal))
    .Count(path => SelectedRoots.Verify(Path.GetFileName(path), File.ReadAllBytes(path)));
if (selected != 81) throw new InvalidDataException($"Expected 81 selected root cases, found {selected}.");
Console.WriteLine($"Selected scalar and array roots: {selected} compared to System.Text.Json through span and stream.");

void Verify(string reader, Func<byte[], ConformanceProbe?> decode)
{
    int accepted = 0, rejected = 0;
    foreach (string path in paths)
    {
        string name = Path.GetFileName(path);
        bool valid = name.StartsWith("y_", StringComparison.Ordinal);
        if (!valid && !name.StartsWith("n_", StringComparison.Ordinal)) continue;

        // A valid skip must leave the cursor at the following selected property.
        byte[] json = [.. """{"Before":1,"unknown":"""u8, .. File.ReadAllBytes(path), .. ""","After":2}"""u8];
        try
        {
            if (decode(json) is not { Before: 1, After: 2 } || !valid)
                throw new InvalidDataException($"Unexpected {reader} result on {name}.");
            accepted++;
        }
        catch (JsonException) when (!valid)
        {
            rejected++;
        }
    }
    if (accepted != 95 || rejected != 188)
        throw new InvalidDataException($"Unexpected {reader} counts: {accepted} valid, {rejected} invalid.");
    Console.WriteLine($"{reader}: {accepted} accepted, {rejected} rejected.");
}

internal sealed class ShortReadStream(byte[] input) : MemoryStream(input)
{
    public override int Read(byte[] buffer, int offset, int count) => base.Read(buffer, offset, Math.Min(count, 3));
}

internal sealed class ConformanceProbe
{
    public int Before { get; set; }
    public int After { get; set; }
}
