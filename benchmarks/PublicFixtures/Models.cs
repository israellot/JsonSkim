using System.Text.Json.Serialization;
using JsonSkim;

namespace PublicFixtureStudy;

public readonly record struct ProductKey(
    [property: JsonPropertyName("sku")] int Sku,
    [property: JsonPropertyName("salePrice")] decimal SalePrice,
    [property: JsonPropertyName("onSale")] bool OnSale);

public readonly record struct EventKey(
    [property: JsonPropertyName("type")] string? Type,
    [property: JsonPropertyName("repo")] RepositoryKey Repository,
    [property: JsonPropertyName("created_at")] DateTimeOffset CreatedAt);

public readonly record struct RepositoryKey([property: JsonPropertyName("name")] string? Name);

public readonly record struct PluginVersion(
    [property: JsonPropertyName("version")] string? Version,
    [property: JsonPropertyName("requiredCore")] string? RequiredCore);

public sealed record UpdateCatalog([property: JsonPropertyName("plugins")] Dictionary<string, PluginVersion>? Plugins);

[JsonSkimSerializable(typeof(ProductKey))]
[JsonSkimSerializable(typeof(EventKey[]))]
[JsonSkimSerializable(typeof(UpdateCatalog))]
internal static partial class SkimContext { }

[JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Metadata)]
[JsonSerializable(typeof(ProductKey))]
[JsonSerializable(typeof(EventKey[]))]
[JsonSerializable(typeof(UpdateCatalog))]
internal partial class FrameworkContext : JsonSerializerContext { }
