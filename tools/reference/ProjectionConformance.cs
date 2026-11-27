using System.Text.Json;
using IsraelLot.SimdJson;

internal static class ProjectionConformance
{
    internal static int Check(IEnumerable<string> paths)
    {
        int accepted = 0, rejected = 0;
        foreach (string path in paths)
        {
            string name = Path.GetFileName(path);
            bool valid = name.StartsWith("y_", StringComparison.Ordinal);
            if (!valid && !name.StartsWith("n_", StringComparison.Ordinal)) continue;

            // Exercise a skipped subtree, then confirm the next selected property is read.
            byte[] json = [.. """{"Before":1,"unknown":"""u8, .. File.ReadAllBytes(path), .. ""","After":2}"""u8];
            try
            {
                var probe = ProjectionConformanceContext.DeserializeProjectionProbe(json, maxDepth: 1024);
                if (!valid || probe is not { Before: 1, After: 2 })
                    throw new InvalidDataException($"Unexpected projection result on {name}.");
                accepted++;
            }
            catch (JsonException) when (!valid)
            {
                rejected++;
            }
        }
        if (accepted != 95 || rejected != 188)
            throw new InvalidDataException($"Unexpected pinned projection fixture counts: {accepted} valid, {rejected} invalid.");
        Console.WriteLine($"Projection matched {accepted + rejected} required cases ({accepted} accepted, {rejected} rejected).");
        return 0;
    }
}

[SimdJsonSerializable(typeof(ProjectionProbe))]
internal static partial class ProjectionConformanceContext { }

internal sealed class ProjectionProbe
{
    public int Before { get; set; }
    public int After { get; set; }
}
