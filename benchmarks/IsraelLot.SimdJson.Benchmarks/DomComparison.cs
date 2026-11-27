using BenchmarkDotNet.Attributes;
using IsraelLot.SimdJson;
using System.Text.Json;

public enum DomAccess { Selected, All }

public abstract class DomComparisonInput
{
    [Params("orders", "twitter", "citm_catalog", "canada")]
    public string Dataset { get; set; } = null!;

    protected byte[] Utf8 { get; private set; } = null!;
    // JsonDocument and JsonElement use a default nesting limit of 64.
    protected const int MaxDepth = 64;

    [GlobalSetup]
    public void LoadAndVerify()
    {
        Utf8 = Datasets.Load(Dataset);
        using var borrowed = JsonDocument.Parse(Utf8);
        ulong selected = DomWorkloads.Select(Dataset, borrowed.RootElement);
        ulong full = DomWorkloads.Full(borrowed.RootElement);
        using var borrowedPort = SimdJsonDocument.ParseBorrowed(Utf8, MaxDepth);
        if (selected != DomWorkloads.Select(Dataset, borrowedPort.Root) || full != DomWorkloads.Full(borrowedPort.Root))
            throw new InvalidOperationException($"Borrowed DOM checksums differ for {Dataset}.");

        byte[] reusableInput = (byte[])Utf8.Clone();
        var owned = JsonElement.Parse(reusableInput);
        var port = SimdJsonDocument.Parse(reusableInput, MaxDepth).Root;
        Array.Fill(reusableInput, (byte)' ');
        if (selected != DomWorkloads.Select(Dataset, owned) || selected != DomWorkloads.Select(Dataset, port)
            || full != DomWorkloads.Full(owned) || full != DomWorkloads.Full(port))
            throw new InvalidOperationException($"DOM checksums or ownership differ for {Dataset}.");
    }
}

[MemoryDiagnoser]
public class CreateDomComparison : DomComparisonInput
{
    [Benchmark(Baseline = true)]
    public JsonElement OwnedJsonElement() => JsonElement.Parse(Utf8);

    [Benchmark]
    public SimdJsonElement OwnedPort() => SimdJsonDocument.Parse(Utf8, MaxDepth).Root;

    [Benchmark]
    public JsonValueKind BorrowedJsonDocument()
    {
        using var document = JsonDocument.Parse(Utf8);
        return document.RootElement.ValueKind;
    }

    [Benchmark]
    public JsonValueKind BorrowedPort()
    {
        using var document = SimdJsonDocument.ParseBorrowed(Utf8, MaxDepth);
        return document.Root.ValueKind;
    }
}

[MemoryDiagnoser]
public class ReadDomComparison : DomComparisonInput
{
    [Params(DomAccess.Selected, DomAccess.All)]
    public DomAccess Access { get; set; }

    [Benchmark(Baseline = true)]
    public ulong BorrowedJsonDocument()
    {
        using var document = JsonDocument.Parse(Utf8);
        var root = document.RootElement;
        return Access == DomAccess.Selected ? DomWorkloads.Select(Dataset, root) : DomWorkloads.Full(root);
    }

    [Benchmark]
    public ulong BorrowedPort()
    {
        using var document = SimdJsonDocument.ParseBorrowed(Utf8, MaxDepth);
        var root = document.Root;
        return Access == DomAccess.Selected ? DomWorkloads.Select(Dataset, root) : DomWorkloads.Full(root);
    }

    [Benchmark]
    public ulong OwnedJsonElement()
    {
        var root = JsonElement.Parse(Utf8);
        return Access == DomAccess.Selected ? DomWorkloads.Select(Dataset, root) : DomWorkloads.Full(root);
    }

    [Benchmark]
    public ulong OwnedPort()
    {
        var root = SimdJsonDocument.Parse(Utf8, MaxDepth).Root;
        return Access == DomAccess.Selected ? DomWorkloads.Select(Dataset, root) : DomWorkloads.Full(root);
    }
}
