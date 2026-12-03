using System.Text.Json.Serialization;

namespace JsonSlim.Tests;

internal sealed class ScalarFields
{
    public byte B { get; set; }
    public sbyte SB { get; set; }
    public short I16 { get; set; }
    public ushort U16 { get; set; }
    public float F32 { get; set; }
    public decimal Money { get; set; }
    public Guid Key { get; set; }
    public DateTime Time { get; set; }
    public DateTimeOffset WithOffset { get; set; }
    public byte[]? Binary { get; set; }
    public List<byte>? Bytes { get; set; }
    public byte?[]? MaybeBytes { get; set; }
    public decimal?[]? Values { get; set; }
}

internal sealed class SampleRecord
{
    public int Id { get; set; }
    public uint Unsigned { get; set; }
    public ulong Large { get; set; }
    public bool Flag { get; set; }
    public string? Default { get; set; } = "missing";
    public List<long?>? Numbers { get; set; }
    [JsonPropertyName("points")] public SamplePoint?[]? Points { get; set; }
    [JsonIgnore] public int Ignored { get; set; } = 17;
    [JsonPropertyName("a\n")] public int Newline { get; set; }
    [JsonPropertyName(@"a\n")] public int BackslashN { get; set; }
    [JsonPropertyName("sé")] public int Accent { get; set; }
}

internal sealed class SamplePoint
{
    public double Value { get; set; }
    [JsonPropertyName("_note")] public string? Note { get; set; }
}
