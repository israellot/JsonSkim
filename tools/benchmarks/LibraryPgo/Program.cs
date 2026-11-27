using System.IO.Compression;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using PublicFixtureStudy;
using RequestKeyStudy;

if (args is ["--check-references", var file])
{
    using var zip = ZipFile.OpenRead(file);
    using var entry = zip.Entries.Single().Open();
    using var image = new MemoryStream();
    entry.CopyTo(image);
    image.Position = 0;
    using var pe = new PEReader(image);
    var metadata = pe.GetMetadataReader();
    foreach (var handle in metadata.AssemblyReferences)
    {
        string name = metadata.GetString(metadata.GetAssemblyReference(handle).Name);
        if (name != "JsonSkim" && !name.StartsWith("System.", StringComparison.Ordinal))
            throw new InvalidDataException($"Unexpected assembly reference in package profile: {name}");
        Console.WriteLine(name);
    }
    return;
}
if (args is not (["catalog-products"] or ["four-fixtures"]))
    throw new ArgumentException("Specify catalog-products, four-fixtures or --check-references <profile>.");

Console.WriteLine($"Training {args[0]} with {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription} on {System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture}.");
var products = new BestBuyBenchmarks();
products.Setup();
var catalog = new UpdateCenterBenchmarks();
catalog.Setup();
long checksum = 0;
if (args[0] == "catalog-products")
{
    for (int i = 0; i < 12_000; i++)
        checksum += products.JsonSkim() + catalog.JsonSkim()!.Plugins!.Count;
}
else
{
    var events = new GitHubEventsBenchmarks();
    events.Setup();
    var requests = new RequestKeyBenchmarks();
    requests.Setup();
    // Roughly 2.5 MB per fixture per pass, keeping the small event file represented.
    for (int pass = 0; pass < 1_200; pass++)
    {
        for (int i = 0; i < 7; i++) checksum += products.JsonSkim();
        for (int i = 0; i < 5; i++) checksum += catalog.JsonSkim()!.Plugins!.Count;
        for (int i = 0; i < 40; i++) checksum += events.JsonSkim()!.Length;
        checksum += requests.JsonSkim();
    }
}
Console.WriteLine(checksum);
