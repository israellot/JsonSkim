internal static class GenJsonCompetitor
{
    internal static T Read<T>(ReadOnlySpan<byte> utf8) where T : class
    {
        object? value;
        if (typeof(T) == typeof(TwitterFeed)) value = TwitterFeed.FromJsonUtf8(utf8);
        else if (typeof(T) == typeof(ConcertCatalog)) value = ConcertCatalog.FromJsonUtf8(utf8);
        else if (typeof(T) == typeof(FeatureCollection)) value = FeatureCollection.FromJsonUtf8(utf8);
        else if (typeof(T) == typeof(RequestBatch)) value = RequestBatch.FromJsonUtf8(utf8);
        else throw new ArgumentException($"Unregistered GenJson benchmark root {typeof(T)}.");
        return (T)(value ?? throw new InvalidDataException("GenJson did not produce the expected POCO."));
    }
}
