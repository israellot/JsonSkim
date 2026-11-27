global using ProjectionBenchmarks.Models;

#pragma warning disable CA2252 // Swifter.Core 1.6.0.9 marks its net7 assembly as preview.
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using GenJson;
using Swifter.RW;

namespace ProjectionBenchmarks.Models;

[global::GenJson.GenJson, global::JsonSrcGen.Json]
public sealed partial class TwitterFeed
{
    [JsonPropertyName("statuses"), DataMember(Name = "statuses"), RWField("statuses"), GenJsonPropertyName("statuses"), global::JsonSrcGen.JsonName("statuses")]
    public Tweet[] Statuses { get; set; } = null!;
}

[global::GenJson.GenJson, global::JsonSrcGen.Json]
public sealed partial class Tweet
{
    [JsonPropertyName("id"), DataMember(Name = "id"), RWField("id"), GenJsonPropertyName("id"), global::JsonSrcGen.JsonName("id")]
    public long Id { get; set; }
    [JsonPropertyName("user"), DataMember(Name = "user"), RWField("user"), GenJsonPropertyName("user"), global::JsonSrcGen.JsonName("user")]
    public TwitterUser User { get; set; } = null!;
}

[global::GenJson.GenJson, global::JsonSrcGen.Json]
public sealed partial class TwitterUser
{
    [JsonPropertyName("screen_name"), DataMember(Name = "screen_name"), RWField("screen_name"), GenJsonPropertyName("screen_name"), global::JsonSrcGen.JsonName("screen_name")]
    public string ScreenName { get; set; } = null!;
}

[global::GenJson.GenJson, global::JsonSrcGen.Json]
public sealed partial class ConcertCatalog
{
    [JsonPropertyName("performances"), DataMember(Name = "performances"), RWField("performances"), GenJsonPropertyName("performances"), global::JsonSrcGen.JsonName("performances")]
    public Performance[] Performances { get; set; } = null!;
}

[global::GenJson.GenJson, global::JsonSrcGen.Json]
public sealed partial class Performance
{
    [JsonPropertyName("eventId"), DataMember(Name = "eventId"), RWField("eventId"), GenJsonPropertyName("eventId"), global::JsonSrcGen.JsonName("eventId")]
    public long EventId { get; set; }
    [JsonPropertyName("start"), DataMember(Name = "start"), RWField("start"), GenJsonPropertyName("start"), global::JsonSrcGen.JsonName("start")]
    public long Start { get; set; }
}

[global::GenJson.GenJson, global::JsonSrcGen.Json]
public sealed partial class FeatureCollection
{
    [JsonPropertyName("type"), DataMember(Name = "type"), RWField("type"), GenJsonPropertyName("type"), global::JsonSrcGen.JsonName("type")]
    public string Type { get; set; } = null!;
    [JsonPropertyName("features"), DataMember(Name = "features"), RWField("features"), GenJsonPropertyName("features"), global::JsonSrcGen.JsonName("features")]
    public MapFeature[] Features { get; set; } = null!;
}

[global::GenJson.GenJson, global::JsonSrcGen.Json]
public sealed partial class MapFeature
{
    [JsonPropertyName("type"), DataMember(Name = "type"), RWField("type"), GenJsonPropertyName("type"), global::JsonSrcGen.JsonName("type")]
    public string Type { get; set; } = null!;
    [JsonPropertyName("properties"), DataMember(Name = "properties"), RWField("properties"), GenJsonPropertyName("properties"), global::JsonSrcGen.JsonName("properties")]
    public FeatureProperties Properties { get; set; } = null!;
    [JsonPropertyName("geometry"), DataMember(Name = "geometry"), RWField("geometry"), GenJsonPropertyName("geometry"), global::JsonSrcGen.JsonName("geometry")]
    public FeatureGeometry Geometry { get; set; } = null!;
}

[global::GenJson.GenJson, global::JsonSrcGen.Json]
public sealed partial class FeatureProperties
{
    [JsonPropertyName("name"), DataMember(Name = "name"), RWField("name"), GenJsonPropertyName("name"), global::JsonSrcGen.JsonName("name")]
    public string Name { get; set; } = null!;
}

[global::GenJson.GenJson, global::JsonSrcGen.Json]
public sealed partial class FeatureGeometry
{
    [JsonPropertyName("type"), DataMember(Name = "type"), RWField("type"), GenJsonPropertyName("type"), global::JsonSrcGen.JsonName("type")]
    public string Type { get; set; } = null!;
}

[global::GenJson.GenJson, global::JsonSrcGen.Json]
public sealed partial class RequestBatch
{
    [JsonPropertyName("requests"), DataMember(Name = "requests"), RWField("requests"), GenJsonPropertyName("requests"), global::JsonSrcGen.JsonName("requests")]
    public RequestSummary[] Requests { get; set; } = null!;
}

[global::GenJson.GenJson, global::JsonSrcGen.Json]
public sealed partial class RequestSummary
{
    [JsonPropertyName("id"), DataMember(Name = "id"), RWField("id"), GenJsonPropertyName("id"), global::JsonSrcGen.JsonName("id")]
    public long Id { get; set; }
    [JsonPropertyName("routing"), DataMember(Name = "routing"), RWField("routing"), GenJsonPropertyName("routing"), global::JsonSrcGen.JsonName("routing")]
    public RouteSummary Routing { get; set; } = null!;
    [JsonPropertyName("status"), DataMember(Name = "status"), RWField("status"), GenJsonPropertyName("status"), global::JsonSrcGen.JsonName("status")]
    public int Status { get; set; }
}

[global::GenJson.GenJson, global::JsonSrcGen.Json]
public sealed partial class RouteSummary
{
    [JsonPropertyName("service"), DataMember(Name = "service"), RWField("service"), GenJsonPropertyName("service"), global::JsonSrcGen.JsonName("service")]
    public string Service { get; set; } = null!;
    [JsonPropertyName("elapsedMs"), DataMember(Name = "elapsedMs"), RWField("elapsedMs"), GenJsonPropertyName("elapsedMs"), global::JsonSrcGen.JsonName("elapsedMs")]
    public double ElapsedMs { get; set; }
}
