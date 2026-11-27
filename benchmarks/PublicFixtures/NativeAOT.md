# Native AOT and warmed JIT on the same JSON projections

The benchmarked operation is a complete in-memory document or batch. All three implementations return the same typed results under Native AOT. Best Buy and RequestKey also run the existing filter-and-sort application workload. The reported times exclude process startup, compilation, file loading, warmup and verification. [Fixture definitions and projection contracts](README.md#workloads)

## Native AOT results

Median microseconds per complete document or batch. The native hosts were an Apple M3 Max and an AMD EPYC 7763. [x64 run and raw artifacts](https://github.com/israellot/simdjson-csharp-benchmarks/actions/runs/46029096472)

| Workload | ARM64 JsonSkim | ARM64 STJ | ARM64 hand-written | x64 JsonSkim | x64 STJ | x64 hand-written |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Best Buy, decode | 203.8 | 1,071.1 | 466.3 | 360.2 | 2,206.5 | 711.9 |
| Best Buy, filter and sort | 203.5 | 1,096.0 | 475.7 | 367.0 | 2,215.8 | 719.5 |
| GitHub events, decode | 26.1 | 65.0 | 54.1 | 47.7 | 111.1 | 86.2 |
| Update-center, decode | 285.4 | 711.7 | 557.2 | 543.2 | 1,203.5 | 824.2 |
| RequestKey, decode | 649.0 | 3,034.0 | 2,889.7 | 995.3 | 5,166.2 | 4,786.5 |
| RequestKey, filter and sort | 660.3 | 3,073.4 | 2,871.2 | 1,002.0 | 5,161.0 | 4,801.2 |

JsonSkim had the lowest Native AOT median for all six workloads on both machines.

## Managed allocations

BenchmarkDotNet reported 2 B per Best Buy batch and 1 B per RequestKey batch for both JsonSkim and the hand-written reader under Native AOT. On the M3 Max, the raw allocation counters totaled 2,016 B and 1,344 B respectively across 1,024 invocations. A separate native executable warmed each JsonSkim benchmark method and measured the current thread's allocations across 1,024 more invocations, consuming the results. It measured **0 B total** for both decode and filter-and-sort on each of these fixtures. Best Buy and RequestKey reuse their output storage. GitHub events returns a new array and update-center returns a new dictionary with owned strings.

## Method

- BenchmarkDotNet 0.15.8 built the native executables with SDK 10.0.103 and ILCompiler 10.0.3, optimizing for speed and the build host's instruction set. Each measured worker reported its own runtime and architecture. The process that orchestrates the build and launches the benchmarks uses the JIT in both modes. [Native AOT toolchain](https://github.com/dotnet/BenchmarkDotNet/blob/v0.15.8/src/BenchmarkDotNet/Toolchains/NativeAot/Generator.cs)
- Both modes used three independent launches, 12 warmups and eight actual measurements per launch. Every warmup and measurement executed 1,024 complete benchmark invocations. The JIT control used normal tiered compilation with dynamic PGO. The Native AOT worker executes precompiled machine code from the start. [Native AOT overview](https://learn.microsoft.com/en-us/dotnet/core/deploying/native-aot/)
- Setup in the measured worker verifies projections and filter/sort output. Each RequestKey worker regenerates the seeded corpus. Its digest matches the JIT run. The CSV records worker runtime strings, throughput timings, three launch medians and managed allocations, including the additional Unicode-validation controls. [All observations](nativeaot-results.csv)

## Reproduction

Supply a fresh directory for each run. On macOS the Native AOT worker used the installed Apple Command Line Tools. On Linux the compiler and linker were provided by the native x64 runner.

```sh
bash tools/benchmarks/run_public_fixtures.sh artifacts/aot/native nativeaot
bash tools/benchmarks/run_public_fixtures.sh artifacts/aot/jit jit
```
