using System.Text.Json;
using Microsoft.Diagnostics.Tracing;
using Microsoft.Diagnostics.Tracing.Etlx;

if (args.Length == 0) throw new ArgumentException("Supply one or more benchmark worker .nettrace paths.");
foreach (string input in args)
{
    string converted = Path.Combine(Path.GetTempPath(), $"bestbuy-{Guid.NewGuid():N}.etlx");
    try
    {
        TraceLog.CreateFromEventPipeDataFile(input, converted);
        Analyze(converted, input);
    }
    finally { File.Delete(converted); }
}

static void Analyze(string converted, string input)
{
    using var log = new TraceLog(converted);
    using var events = log.Events.GetSource();
    string benchmark = "";
    int thread = -1;
    Window? current = null;
    var windows = new List<Window>();
    var jit = new List<object>();
    events.Clr.MethodLoadVerbose += e =>
    {
        if (!e.MethodNamespace.StartsWith("JsonSlim.") && !e.MethodNamespace.StartsWith("PublicFixtureStudy.") &&
            !e.MethodNamespace.StartsWith("System.Text.Json.") && !e.MethodNamespace.Contains("SortHelper")) return;
        jit.Add(new { ms = e.TimeStampRelativeMSec, type = e.MethodNamespace, name = e.MethodName,
            tier = e.OptimizationTier.ToString(), codeBytes = e.MethodSize });
    };
    events.Dynamic.All += e =>
    {
        if (e.ProviderName != "BenchmarkDotNet.EngineEventSource") return;
        switch ((int)e.ID)
        {
            case 1:
                benchmark = e.PayloadValue(0)?.ToString() ?? "";
                break;
            case 7: case 13: case 15:
                thread = e.ThreadID;
                current = new Window((int)e.ID switch { 7 => "Pilot", 13 => "Warmup", _ => "Actual" },
                    Convert.ToInt64(e.PayloadValue(0)), e.TimeStampRelativeMSec);
                break;
            case 8: case 14: case 16:
                if (current == null) throw new InvalidDataException("Unmatched iteration marker.");
                current.End = e.TimeStampRelativeMSec;
                windows.Add(current);
                current = null;
                break;
        }
    };
    events.AllEvents += e =>
    {
        if (current == null || e.ThreadID != thread || e.ProviderName != "Microsoft-DotNETCore-SampleProfiler") return;
        current.Samples++;
        var seen = new HashSet<string>();
        for (var frame = e.CallStack(); frame != null; frame = frame.Caller)
        {
            string name = frame.CodeAddress.FullMethodName;
            if (string.IsNullOrEmpty(name) || !seen.Add(name)) continue;
            if (seen.Count == 1) current.Leaves[name] = current.Leaves.GetValueOrDefault(name) + 1;
            current.Inclusive[name] = current.Inclusive.GetValueOrDefault(name) + 1;
        }
    };
    events.Process();
    if (log.EventsLost != 0 || benchmark.Length == 0 || windows.Count == 0 || jit.Count == 0 || windows.Sum(w => w.Samples) == 0)
        throw new InvalidDataException($"Incomplete trace {input}: '{benchmark}', lost={log.EventsLost}, windows={windows.Count}, JIT events={jit.Count}, samples={windows.Sum(w => w.Samples)}.");
    File.WriteAllText(Path.ChangeExtension(input, ".json"), JsonSerializer.Serialize(new { benchmark, jit, windows }));
    Console.WriteLine($"{Path.GetFileName(input)}: {benchmark}, {windows.Count} windows, {jit.Count} method versions, {windows.Sum(w => w.Samples)} samples.");
}

sealed class Window(string stage, long operations, double start)
{
    public string Stage { get; } = stage;
    public long Operations { get; } = operations;
    public double Start { get; } = start;
    public double End { get; set; }
    public int Samples { get; set; }
    public Dictionary<string, int> Inclusive { get; } = new();
    public Dictionary<string, int> Leaves { get; } = new();
}
