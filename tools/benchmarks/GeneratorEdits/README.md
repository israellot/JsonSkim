# Incremental parser generation

The probe uses 128 roots that share one nested model. It edits the same compilation with a persistent Roslyn driver. Roslyn's tracked `EmitParser` step counts source emissions.

| Edit | Emissions | Median time | Allocated |
| --- | ---: | ---: | ---: |
| Unrelated method body, registered roots | 0 of 48 | 12.94 ms | 3.65 MiB |
| Unrelated method body, concrete calls | 0 of 48 | 22.86 ms | 4.60 MiB |
| Rename a constructor-bound property on one root | 48 of 48 | 14.41 ms | 7.17 MiB |
| Rename a property on the shared nested model | 48 of 48 | 14.31 ms | 7.17 MiB |

Counts are totals across three processes and 16 measured edits per workload per process. Each timing and allocation figure is the median of the three process medians.

The generator binds every root again on each edit. Binding produces a plan with no symbols or source locations, so an edit that leaves the contract unchanged yields an equal plan and Roslyn skips the emitter.

## Measurement

AWS Graviton4 (Neoverse-V2), 4 vCPUs, Linux ARM64, .NET SDK 10.0.111, runtime 10.0.11, Roslyn 4.14.0, Release, tiered compilation disabled. Each workload starts with a new driver, one initial generation, and four warmup edits. The timing and current-thread allocation counters cover `RunGenerators`, including discovery, binding, incremental tracking, and emission. Creating the edited compilation and inspecting the result happen outside timing. Artifact builds and process startup are excluded.

The registered-roots workload uses attributes. The concrete-calls workload discovers all 128 roots through calls in an unchanged file. In both cases the edited method shares a file with the nested model. These are warmed generator-driver measurements rather than whole-project build timings.

```sh
dotnet build tools/benchmarks/GeneratorEdits -c Release
for run in 1 2 3; do
  DOTNET_TieredCompilation=0 dotnet tools/benchmarks/GeneratorEdits/bin/Release/net10.0/GeneratorEdits.dll
done
```
