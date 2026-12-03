namespace JsonSlim.Tests;

internal sealed class DictionaryEnvelope
{
    public Dictionary<string, Dictionary<string, List<int?>>>? Groups { get; set; } = new();
    public Dictionary<string, DictionaryEnvelope?>? Children { get; set; }
}
