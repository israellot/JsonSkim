namespace JsonSlim.Tests;

internal struct StructKey
{
    public StructKey() { }
    public int Status { get; set; } = 201;
    public long ElapsedUs { get; set; }
}

internal sealed class StructEnvelope
{
    public StructKey Key { get; set; }
    public StructKey? Optional { get; set; }
    public StructKey[]? Items { get; set; }
    public List<StructKey?>? Values { get; set; }
}
