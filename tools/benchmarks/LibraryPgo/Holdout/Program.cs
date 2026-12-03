using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using PgoHoldout;

if (RuntimeFeature.IsDynamicCodeSupported) throw new InvalidOperationException("Native AOT worker required.");
if (args is not [var path]) throw new ArgumentException("Supply one pinned Canada or Twitter file.");
var input = File.ReadAllBytes(path);
var hash = Convert.ToHexStringLower(SHA256.HashData(input));
using var dom = JsonDocument.Parse(input);
Func<int> decode;
int count;
switch (hash)
{
    case "f83b3b354030d5dd58740c68ac4fecef64cb730a0d12a90362a7f23077f50d78":
        var expectedFeatures = dom.RootElement.GetProperty("features").EnumerateArray()
            .Select(x => new FeatureKey(new FeatureProperties(x.GetProperty("properties").GetProperty("name").GetString()))).ToArray();
        if (expectedFeatures.Length != 1 || !JsonSlimParser.Deserialize<GeoIndex>(input)!.Features.SequenceEqual(expectedFeatures))
            throw new InvalidDataException("Unexpected GeoJSON projection.");
        count = expectedFeatures.Length;
        decode = () => JsonSlimParser.Deserialize<GeoIndex>(input)!.Features.Length;
        break;
    case "30721e496a8d73cfc50658923c34eb2c0fbe15ee6835005e43ee624d8dedf200":
        var expectedTweets = dom.RootElement.GetProperty("statuses").EnumerateArray()
            .Select(x => new TweetKey(x.GetProperty("id_str").GetString(), x.GetProperty("lang").GetString(),
                x.GetProperty("retweet_count").GetInt32(), new Author(x.GetProperty("user").GetProperty("verified").GetBoolean()))).ToArray();
        if (expectedTweets.Length != 100 || !JsonSlimParser.Deserialize<FeedIndex>(input)!.Statuses.SequenceEqual(expectedTweets))
            throw new InvalidDataException("Unexpected tweet projection.");
        count = expectedTweets.Length;
        decode = () => JsonSlimParser.Deserialize<FeedIndex>(input)!.Statuses.Length;
        break;
    default: throw new InvalidDataException("Unknown fixture digest.");
}
const int batch = 1024;
for (int iter = 0; iter < 20; iter++)
{
    long before = GC.GetAllocatedBytesForCurrentThread();
    long start = Stopwatch.GetTimestamp();
    int checksum = 0;
    for (int i = 0; i < batch; i++) checksum += decode();
    double elapsed = Stopwatch.GetElapsedTime(start).TotalMicroseconds;
    long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
    if (checksum != count * batch) throw new InvalidDataException();
    if (iter >= 12) Console.WriteLine(FormattableString.Invariant($"{iter - 11},{batch},{elapsed/batch:F5},{allocated/batch}"));
}

internal sealed record GeoIndex([property: JsonPropertyName("features")] FeatureKey[] Features);
internal readonly record struct FeatureKey([property: JsonPropertyName("properties")] FeatureProperties Properties);
internal readonly record struct FeatureProperties([property: JsonPropertyName("name")] string? Name);
internal sealed record FeedIndex([property: JsonPropertyName("statuses")] TweetKey[] Statuses);
internal readonly record struct TweetKey([property: JsonPropertyName("id_str")] string? Id,
    [property: JsonPropertyName("lang")] string? Language, [property: JsonPropertyName("retweet_count")] int Retweets,
    [property: JsonPropertyName("user")] Author Author);
internal readonly record struct Author([property: JsonPropertyName("verified")] bool Verified);
