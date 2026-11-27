internal static class Utf8Competitors
{
    internal static T ReadSpanJson<T>(byte[] utf8) =>
        global::SpanJson.JsonSerializer.Generic.Utf8.Deserialize<T>(utf8);

    internal static T ReadUtf8Json<T>(byte[] utf8) =>
        global::Utf8Json.JsonSerializer.Deserialize<T>(utf8);
}
