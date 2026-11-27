# Reading JSON directly into a POCO on ARM64

The generated reader walks the UTF-8 input in member order. Each name determines which setter to call or which value to skip. A strict deserializer continues through the end so it can validate the document and apply later duplicates. The opt-in `ProjectFirst<Type>` reader records which setters have run and returns as soon as all selected values are available. [Generator](../generator/ProjectionGenerator.cs) · [Usage and semantics](../README.md#stop-after-the-first-matches)

## Cost of stopping early

Each operation reads an in-memory UTF-8 object into a fresh POCO with two properties, `Id` and `Label`. The unknown `Payload` holds the 631,515-byte Twitter fixture. The benchmark moves the two selected fields ahead of or behind that payload, or omits `Label`. All three implementations verify their output against the same expected values before timing. Both strict implementations consume the whole input. First-match can leave a suffix unchecked and gives the first occurrence of a duplicate precedence. [Benchmark source](IsraelLot.SimdJson.Benchmarks/PropertyDispatchBenchmarks.cs)

| Selected fields | Port, strict | Port, first-match | System.Text.Json, generated | Allocated per method |
| --- | ---: | ---: | ---: | ---: |
| Both before payload | 238.6 µs | 57.7 ns | 684.4 µs | 64 B |
| Both after payload | 237.9 µs | 237.5 µs | 687.7 µs | 64 B |
| Label missing | 237.9 µs | 237.8 µs | 681.7 µs | 32 B |

BenchmarkDotNet 0.15.8, Apple M3 Max, native ARM64, .NET 10.0.3, Release. Times are medians from three launches with five warmups and eight measured iterations per launch, targeting 200 ms per iteration. Fetching the input and generating serializer metadata at startup are outside the measurements.

## Cost of matching an incoming name

This experiment uses strict deserialization for every strategy. A linear chain compares each incoming name against generated literals. The decision tree groups literals by UTF-8 length, branches on distinguishing byte positions, then checks the full candidate. The automaton walks a generated double-array trie one byte at a time. Escaped names use the same escape-aware fallback in all three builds.

| Strict workload | Linear µs | Decision tree µs | Automaton µs |
| --- | ---: | ---: | ---: |
| 4 modeled fields | 204.7 | 284.3 | 363.4 |
| 8 modeled fields | 280.1 | 412.6 | 492.3 |
| 16 modeled fields | 424.0 | 528.5 | 635.0 |
| 32 modeled fields | 1,085.5 | 920.0 | 1,151.4 |
| 32 modeled fields, mostly misses | 446.3 | 355.7 | 422.8 |
| 32 modeled fields, mixed escapes | 2,585.1 | 2,328.5 | 2,591.2 |
| Compact Twitter, distinct objects | 172.0 | 184.2 | 184.5 |
| 32,768-request batch | 18,108.5 | 18,370.6 | 19,165.6 |

The synthetic cases contain 512 rows. Each row includes 32 unknown names that differ from real fields only in the last byte. Fields are shuffled deterministically. The misses case supplies just two of the 32 modeled fields. The escaped case writes the initial C in CPU-prefixed keys as a Unicode escape. The last two inputs exercise the existing sparse Twitter and request POCOs. Each variant materializes and checks the selected values in setup. The table reports medians in microseconds, with two launches, four warmups and seven measured iterations per launch, targeting 180 ms per iteration.

The strict generator uses the decision tree at 32 properties and the linear chain below that threshold. The cutoff reflects these models on this CPU. First-match readers use field IDs at every width to track which properties have been filled.

## Reproduce

From a clean checkout, run the following commands with the .NET 10 SDK. The experiment builds the three generator variants outside the checkout so BenchmarkDotNet can locate its project unambiguously.

```sh
python3 tools/reference/verify.py --prepare-only
dotnet run -c Release --project benchmarks/IsraelLot.SimdJson.Benchmarks -- \
  --filter '*EarlyProjectionBenchmarks*' --launchCount 3 --warmupCount 5 \
  --iterationCount 8 --iterationTime 200

variant_dir="$(mktemp -d)"
python3 tools/benchmarks/NameDispatch/prepare.py "$variant_dir"
export JSON_JIT_BUILDS="$(cd "$variant_dir" && pwd -P)"
export JSON_JIT_VARIANTS=linear,decision,automaton
export JSON_JIT_DATASETS=names_4,names_8,names_16,names_32,names_32_misses,names_32_escaped,twitter_compact_distinct,request_batch
dotnet run -c Release --project tools/benchmarks/JitStudy -- \
  --filter '*' --launchCount 2 --warmupCount 4 --iterationCount 7 --iterationTime 180
```
