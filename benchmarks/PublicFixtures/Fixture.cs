using System.Security.Cryptography;

namespace PublicFixtureStudy;

internal sealed record Fixture(string Name, string Url, string Hash)
{
    private const string SimdJson = "https://raw.githubusercontent.com/simdjson/simdjson-data/351949906abde446f0314bf79606fb5d884f5be7/jsonexamples/";
    internal static readonly Fixture BestBuy = new("bestbuy.ndjson",
        "https://raw.githubusercontent.com/AutomataLab/Pison/8a01ce3354742365321b39ae1ed44edc2a91f7ad/dataset/bestbuy_sample_small_records.json",
        "c91b24b82c592971cf41b017b3bea19136dfc25d2f22ab44c8eb0f38a468d2a2");
    internal static readonly Fixture GitHub = new("github_events.json", SimdJson + "github_events.json",
        "c9eebb2cf2d46649059e9d48700919bacb3e8e0fb58452065a1a9de7778fd22e");
    internal static readonly Fixture UpdateCenter = new("update-center.json", SimdJson + "update-center.json",
        "e7b6a037bfdb5abdf122fa3445ddfacea78522a23df31c4799884c4ebf4c01fa");
    internal static readonly Fixture[] All = [BestBuy, GitHub, UpdateCenter];

    private string FilePath => Path.Combine(Environment.GetEnvironmentVariable("JSONSKIM_FIXTURE_DIR")!, Name);
    private bool Matches(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes)) == Hash;

    internal async Task Prepare(HttpClient client)
    {
        if (File.Exists(FilePath) && Matches(await File.ReadAllBytesAsync(FilePath))) return;
        byte[] bytes = await client.GetByteArrayAsync(Url);
        if (!Matches(bytes)) throw new InvalidDataException($"SHA-256 mismatch for {Url}");
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        string temp = FilePath + "." + Guid.NewGuid() + ".tmp";
        try
        {
            await File.WriteAllBytesAsync(temp, bytes);
            File.Move(temp, FilePath, overwrite: true);
        }
        finally { File.Delete(temp); }
    }

    internal byte[] Load()
    {
        byte[] bytes = File.ReadAllBytes(FilePath);
        if (!Matches(bytes)) throw new InvalidDataException($"Invalid {Name}. Run --prepare to refresh it.");
        return bytes;
    }
}
