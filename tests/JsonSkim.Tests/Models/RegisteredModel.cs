[assembly: JsonSkim.JsonSkimSerializable(typeof(List<DateOnly>))]

namespace JsonSkim.Tests;

[JsonSkimSerializable]
internal sealed record RegisteredModel(int Value);
