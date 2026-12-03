[assembly: JsonSlim.JsonSlimSerializable(typeof(List<DateOnly>))]

namespace JsonSlim.Tests;

[JsonSlimSerializable]
internal sealed record RegisteredModel(int Value);
