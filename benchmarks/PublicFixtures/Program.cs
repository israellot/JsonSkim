using BenchmarkDotNet.Running;
using PublicFixtureStudy;

// Resolve the input directory before BenchmarkDotNet starts its child processes.
const string variable = "JSONSKIM_FIXTURE_DIR";
Environment.SetEnvironmentVariable(variable, Path.GetFullPath(
    Environment.GetEnvironmentVariable(variable) ?? "artifacts/public-fixtures/input"));
if (args is ["--prepare"])
{
    using var client = new HttpClient();
    foreach (var fixture in Fixture.All) await fixture.Prepare(client);
}
else if (args is ["--verify"])
{
    new BestBuyBenchmarks().Setup();
    new GitHubEventsBenchmarks().Setup();
    new UpdateCenterBenchmarks().Setup();
    Console.WriteLine("Verified every projected field and the filtered and sorted products.");
}
else
{
    BenchmarkSwitcher.FromAssembly(typeof(BestBuyBenchmarks).Assembly).Run(args);
}
