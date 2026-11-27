#:property PublishAot=false
// Verify the debugger can match the shipped runtime to its symbols and source.
using System.IO.Compression;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.Json;
using System.Xml.Linq;

string feed = args.Single();
using var package = ZipFile.OpenRead(Directory.GetFiles(feed, "*.nupkg").Single());
using var symbols = ZipFile.OpenRead(Directory.GetFiles(feed, "*.snupkg").Single());
const string runtime = "lib/net10.0/JsonSkim";
using var docs = OpenEntry(package, runtime + ".xml");
var streamReaderDocs = XDocument.Load(docs).Descendants("member")
    .Where(member => ((string?)member.Attribute("name"))?.StartsWith("M:JsonSkim.StreamProjectionReader.", StringComparison.Ordinal) == true);
if (!streamReaderDocs.Any() || streamReaderDocs.Any(member => string.IsNullOrWhiteSpace(member.Element("summary")?.Value)))
    throw new InvalidDataException("The packaged XML documentation lacks stream reader summaries.");
using var assembly = OpenEntry(package, runtime + ".dll");
using var pe = new PEReader(assembly);
using var pdb = OpenEntry(symbols, runtime + ".pdb");
using var runtimeSymbols = MetadataReaderProvider.FromPortablePdbStream(pdb);
VerifySymbols(pe, runtimeSymbols.GetMetadataReader(), "ProjectionReader.cs");

using var analyzer = OpenEntry(package, "analyzers/dotnet/cs/JsonSkim.Generator.dll");
using var analyzerPe = new PEReader(analyzer);
var embedded = analyzerPe.ReadDebugDirectory().Single(entry => entry.Type == DebugDirectoryEntryType.EmbeddedPortablePdb);
using var generatorSymbols = analyzerPe.ReadEmbeddedPortablePdbDebugDirectoryData(embedded);
VerifySymbols(analyzerPe, generatorSymbols.GetMetadataReader(), "ProjectionGenerator.Parser.cs");
Console.WriteLine("Verified matching runtime and generator symbols, embedded source and Source Link metadata.");

static void VerifySymbols(PEReader assembly, MetadataReader symbols, string sourceFile)
{
    var entry = assembly.ReadDebugDirectory().Single(item => item.Type == DebugDirectoryEntryType.CodeView);
    var codeView = assembly.ReadCodeViewDebugDirectoryData(entry);
    var pdbId = new BlobContentId(symbols.DebugMetadataHeader!.Id);
    if (pdbId.Guid != codeView.Guid || pdbId.Stamp != entry.Stamp)
        throw new InvalidDataException($"The packaged PDB for {sourceFile} does not match its assembly.");

    var sourceLinkKind = new Guid("CC110556-A091-4D38-9FEC-25AB9A351A6A");
    var embeddedSourceKind = new Guid("0E8A571B-6926-466E-B4AD-8AB04611F5FE");
    var sourceLink = symbols.CustomDebugInformation.Select(symbols.GetCustomDebugInformation)
        .Single(record => symbols.GetGuid(record.Kind) == sourceLinkKind);
    using var mapping = JsonDocument.Parse(symbols.GetBlobBytes(sourceLink.Value));
    if (!mapping.RootElement.GetProperty("documents").EnumerateObject().Any())
        throw new InvalidDataException($"The PDB for {sourceFile} has no Source Link document mapping.");

    var document = symbols.Documents.Single(handle =>
        Path.GetFileName(symbols.GetString(symbols.GetDocument(handle).Name)) == sourceFile);
    if (!symbols.GetCustomDebugInformation(document).Select(symbols.GetCustomDebugInformation)
        .Any(record => symbols.GetGuid(record.Kind) == embeddedSourceKind && symbols.GetBlobReader(record.Value).Length > 4))
        throw new InvalidDataException($"The packaged PDB lacks embedded source for {sourceFile}.");
}

static MemoryStream OpenEntry(ZipArchive archive, string name)
{
    var entry = archive.GetEntry(name) ?? throw new InvalidDataException($"Missing package entry {name}.");
    using var source = entry.Open();
    var result = new MemoryStream();
    source.CopyTo(result);
    result.Position = 0;
    return result;
}
