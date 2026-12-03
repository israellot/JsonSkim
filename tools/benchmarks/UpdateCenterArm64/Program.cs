using PublicFixtureStudy;

int checksum = 0;
switch (args)
{
    case ["catalog"]:
        var catalog = new UpdateCenterBenchmarks();
        catalog.Setup();
        for (int i = 0; i < 12_000; i++)
            checksum += catalog.JsonSlim()!.Plugins!.Count;
        break;
    case ["unrelated"]:
        var products = new BestBuyBenchmarks();
        products.Setup();
        var events = new GitHubEventsBenchmarks();
        events.Setup();
        for (int i = 0; i < 12_000; i++)
            checksum += products.JsonSlim() + events.JsonSlim()!.Length;
        break;
    default:
        throw new ArgumentException("Specify catalog or unrelated (Best Buy and GitHub events).");
}
Console.WriteLine(checksum);
