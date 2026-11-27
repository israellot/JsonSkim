internal static class JsonSrcGenCompetitor
{
    [ThreadStatic] private static global::JsonSrcGen.JsonConverter? _converter;

    internal static T Read<T>(ReadOnlySpan<byte> utf8) where T : class
    {
        // The library mutates a supplied POCO and returns the unread input.
        // Reuse its converter, but give each operation a fresh root.
        var converter = _converter ??= new global::JsonSrcGen.JsonConverter();
        object root;
        ReadOnlySpan<byte> remainder;
        if (typeof(T) == typeof(TwitterFeed))
        {
            var feed = new TwitterFeed();
            remainder = converter.FromJson(feed, utf8);
            root = feed;
        }
        else if (typeof(T) == typeof(FeatureCollection))
        {
            var features = new FeatureCollection();
            remainder = converter.FromJson(features, utf8);
            root = features;
        }
        else if (typeof(T) == typeof(ConcertCatalog))
        {
            var catalog = new ConcertCatalog();
            remainder = converter.FromJson(catalog, utf8);
            root = catalog;
        }
        else if (typeof(T) == typeof(RequestBatch))
        {
            var batch = new RequestBatch();
            remainder = converter.FromJson(batch, utf8);
            root = batch;
        }
        else
        {
            throw new NotSupportedException(typeof(T).FullName);
        }
        if (remainder.IndexOfAnyExcept(" \t\r\n"u8) >= 0)
            throw new InvalidDataException("JsonSrcGen left non-whitespace JSON input unread.");
        return (T)root;
    }
}
