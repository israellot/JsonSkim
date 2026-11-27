using Schema = CompetitorSchemas.Generated;

internal static class NoJsonSchemaCompetitor
{
    internal static Func<byte[], object> Bind<T>() where T : class
    {
        if (typeof(T) == typeof(TwitterFeed)) return b => Schema.GeneratedSerializer.Deserialize<Schema.TwitterFeed>(b);
        if (typeof(T) == typeof(ConcertCatalog)) return b => Schema.GeneratedSerializer.Deserialize<Schema.ConcertCatalog>(b);
        if (typeof(T) == typeof(FeatureCollection)) return b => Schema.GeneratedSerializer.Deserialize<Schema.FeatureCollection>(b);
        if (typeof(T) == typeof(RequestBatch)) return b => Schema.GeneratedSerializer.Deserialize<Schema.RequestBatch>(b);
        throw new NotSupportedException(typeof(T).FullName);
    }

    // The timed method returns the native schema-generated graph. Normalize it only
    // in GlobalSetup so every library can share the same independent verifier.
    internal static object ToBenchmarkModel(object value) => value switch
    {
        Schema.TwitterFeed feed => new TwitterFeed
        {
            Statuses = feed.Statuses.Select(tweet => new Tweet
            {
                Id = tweet.Id,
                User = new TwitterUser { ScreenName = tweet.User.ScreenName }
            }).ToArray()
        },
        Schema.ConcertCatalog catalog => new ConcertCatalog
        {
            Performances = catalog.Performances.Select(item => new Performance
            {
                EventId = item.EventId,
                Start = item.Start
            }).ToArray()
        },
        Schema.FeatureCollection collection => new FeatureCollection
        {
            Type = collection.Type,
            Features = collection.Features.Select(feature => new MapFeature
            {
                Type = feature.Type,
                Properties = new FeatureProperties { Name = feature.Properties.Name },
                Geometry = new FeatureGeometry { Type = feature.Geometry.Type }
            }).ToArray()
        },
        Schema.RequestBatch batch => new RequestBatch
        {
            Requests = batch.Requests.Select(item => new RequestSummary
            {
                Id = item.Id,
                Status = item.Status,
                Routing = new RouteSummary
                {
                    Service = item.Routing.Service,
                    ElapsedMs = item.Routing.ElapsedMs
                }
            }).ToArray()
        },
        _ => throw new ArgumentException("Unknown schema-generated result.", nameof(value))
    };

    internal static void VerifyFresh(object first, object second)
    {
        if (ReferenceEquals(first, second)) throw new InvalidDataException("Schema-generated root was reused.");
        var (firstArray, secondArray, firstItem, secondItem) = (first, second) switch
        {
            (Schema.TwitterFeed a, Schema.TwitterFeed b) =>
                ((Array)a.Statuses, (Array)b.Statuses, (object)a.Statuses[0].User, (object)b.Statuses[0].User),
            (Schema.ConcertCatalog a, Schema.ConcertCatalog b) =>
                (a.Performances, b.Performances, a.Performances[0], b.Performances[0]),
            (Schema.FeatureCollection a, Schema.FeatureCollection b) =>
                (a.Features, b.Features, a.Features[0].Geometry, b.Features[0].Geometry),
            (Schema.RequestBatch a, Schema.RequestBatch b) =>
                (a.Requests, b.Requests, a.Requests[0].Routing, b.Requests[0].Routing),
            _ => throw new ArgumentException("Mismatched schema-generated results.")
        };
        if (ReferenceEquals(firstArray, secondArray) || ReferenceEquals(firstItem, secondItem))
            throw new InvalidDataException("Schema-generated output graph was reused.");
    }
}
