# Incremental parser generation

The probe uses 128 roots that share one nested model. A cold run binds 129 distinct readers. It then edits the same compilation with a persistent Roslyn driver. A callback counts actual reader bindings and Roslyn's tracked `EmitParser` step counts source emissions.

| Edit | Reader binds before → after | Emissions before → after | Median time before → after | Allocated before → after |
| --- | ---: | ---: | ---: | ---: |
| Unrelated method body, registered roots | 6,192 → 0 | 0 → 0 | 6.97 → 0.90 ms | 3.59 → 0.55 MiB |
| Unrelated method body, concrete calls | 6,192 → 0 | 0 → 0 | 10.36 → 0.22 ms | 4.36 → 0.26 MiB |
| Rename a constructor-bound property on one root | 6,192 → 48 | 48 → 48 | 7.94 → 6.52 ms | 6.93 → 5.97 MiB |
| Rename a property on the shared nested model | 6,192 → 48 | 48 → 48 | 7.91 → 6.45 ms | 6.93 → 5.98 MiB |

Counts are totals across three processes and 16 measured edits per workload per process. Each timing and allocation figure is the median of the three process medians. With the shared-model edit, each parent still reads the same child type, so the generator rebinds just the child's contract and links it into the new parser.

## Measurement

Apple M3 Max, native ARM64, .NET SDK 10.0.404, runtime 10.0.15, Roslyn 4.14.0, Release, tiered compilation disabled. Each workload starts with a new driver, one initial generation, and four warmup edits. The timing and current-thread allocation counters cover `RunGenerators`, including discovery, dependency checking, binding, linking, incremental tracking, and emission. Creating the edited compilation and inspecting the result happen outside timing. Artifact builds and process startup are excluded.

The before and after checkouts ran the same harness in alternating order across six fresh processes. The before checkout used the previous eager semantic binder with the counter immediately before its existing `BindReader` call. Its parser emission was already incremental. The registered-roots workload uses attributes. The concrete-calls workload discovers all 128 roots through calls in an unchanged file. In both cases the edited method shares a file with the nested model. These are warmed generator-driver measurements rather than whole-project build timings.

```sh
dotnet build tools/benchmarks/GeneratorEdits -c Release
for run in 1 2 3; do
  DOTNET_TieredCompilation=0 dotnet tools/benchmarks/GeneratorEdits/bin/Release/net10.0/GeneratorEdits.dll
done
```

A separate first-run check used the registered-root workload without warmups. Median elapsed time across three fresh processes was 843 ms before and 886 ms after. Current-thread allocation rose from 13.53 to 14.69 MiB. This includes first-use Roslyn/JIT work and construction of the dependency index. Timings compare working-tree snapshots; concurrent discovery and diagnostics changes are also present in the final checkout. In a separate matched-source control that excluded those changes, the same three registered-root workloads also performed zero, one, and one reader binds per edit respectively.

## Invalidation

Each successfully bound closed reader records its declaration and name-lookup dependencies. Cached child edges resolve against the current parent. Reader and accessor helper numbers are assigned while emitting, so inserting a root does not invalidate another model solely by shifting helper numbers. Failed contracts are rebound so their diagnostics use current source locations.

A method-body edit in a call-bearing file can change which method or type a name binds to. The generator checks calls in changed trees again. Declaration changes can also invalidate name lookup. Simple-name collisions are tracked conservatively. Changes to references, compilation settings, global imports, or assembly registration context can invalidate the whole cache. The regression tests cover partial graph updates, root insertion, inherited members, cross-file constants, metadata replacement, namespace shadowing, and recursion.
