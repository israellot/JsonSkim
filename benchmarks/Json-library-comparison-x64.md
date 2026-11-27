# Native x64 benchmark of partial POCO deserialization

Our port had the lowest median time on six of the seven inputs on a GitHub-hosted Intel Xeon. JsonSrcGen won Canada with **0.886 ms** versus **1.260 ms** for the port. On the **29.87 MB, 32,768-request batch**, the port took **25.110 ms**, the closest challenger NoJsonSchema took **35.515 ms**, and source-generated System.Text.Json took **46.468 ms**.

The port exceeded the **2× System.Text.Json target on four inputs**. The two compact Twitter variants and the large batch measured 1.77×, 1.41× and 1.85×, respectively. The previous Apple M3 Max run exceeded 2× on all seven. [Arm64 results](Json-library-comparison-arm64.md)

## End-to-end results

Medians are milliseconds per complete UTF-8 payload. Each speedup divides the corresponding library’s median by the port’s median. Values above one favor the port. The fastest third party is chosen from the implementations that returned the verified projection on this input.

| Input | Port ms | System.Text.Json ms | Speedup vs STJ | Fastest third party | Third-party ms | Speedup vs third party |
| --- | ---: | ---: | ---: | --- | ---: | ---: |
| Twitter | 0.277 | 0.676 | 2.44× | JsonSrcGen | 0.439 | 1.58× |
| Twitter compact | 0.205 | 0.362 | 1.77× | JsonSrcGen | 0.282 | 1.38× |
| Twitter distinct | 0.277 | 0.391 | 1.41× | NoJsonSchema | 0.304 | 1.10× |
| CITM | 0.880 | 2.898 | 3.29× | NoJsonSchema | 2.262 | 2.57× |
| CITM compact | 0.328 | 0.759 | 2.32× | Swifter.Json (fast mode) | 0.486 | 1.48× |
| Canada | 1.260 | 4.360 | 3.46× | JsonSrcGen | 0.886 | 0.70× |
| 29.87 MB batch | 25.110 | 46.468 | 1.85× | NoJsonSchema | 35.515 | 1.41× |

## Full comparison

| Implementation | Twitter | Twitter compact | Twitter distinct | CITM | CITM compact | Canada | 29.87 MB batch |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Our generated port | 0.277 | 0.205 | 0.277 | 0.880 | 0.328 | 1.260 | 25.110 |
| System.Text.Json (source gen) | 0.676 | 0.362 | 0.391 | 2.898 | 0.759 | 4.360 | 46.468 |
| SpanJson | 0.693 | 0.499 | 0.533 | 2.886 | 0.891 | 3.486 | 41.674 |
| Utf8Json (original) | 0.646 | 0.487 | 0.533 | 2.426 | 0.985 | — | 52.461 |
| ZCS.Utf8Json (fork) | 0.696 | 0.486 | 0.537 | 2.643 | 1.000 | 5.636 | 53.699 |
| Swifter.Json (default) | 0.619 | 0.319 | 0.342 | 2.905 | 0.518 | 3.129 | 36.517 |
| Swifter.Json (fast mode) | 0.617 | 0.307 | 0.335 | 2.876 | 0.486 | 3.148 | 35.842 |
| NetJSON | 1.592 | 1.300 | 1.334 | 2.893 | 1.017 | 4.091 | 81.879 |
| GenJson | — | 0.651 | 0.724 | — | 1.266 | — | 75.421 |
| GenJson + timed minification | 1.291 | — | — | 2.988 | — | 5.106 | — |
| JsonSrcGen | 0.439 | 0.282 | 0.313 | — | — | 0.886 | — |
| NoJsonSchema | 0.486 | 0.283 | 0.304 | 2.262 | 0.640 | 2.140 | 35.515 |

“Twitter distinct” has a unique unselected property on every object. The GenJson minification pipeline includes whitespace removal, pooled-buffer handling and parsing in the measured operation. Swifter fast mode uses its compact-input setting only for known compact fixtures. Swifter's internal transcoding and NetJSON's explicit UTF-8 to UTF-16 conversion are timed. NoJsonSchema returns its own equivalent schema-generated POCOs and converts to the shared types only for verification outside timing. [Projection harness](IsraelLot.SimdJson.Benchmarks/JsonLibraryProjectionBenchmarks.cs)

## Large request batch

The deterministic input contains 29,871,950 bytes. Every successful implementation returned 32,768 ordered records with the expected ID, status, service name and elapsed time. The first two third-party medians were **0.327 ms** apart, roughly **0.9%**. Swifter fast mode's measured standard deviation was **1.836 ms**, so their relative ordering warrants a repeat before treating that gap as durable. The port's lead over both was over **10 ms**.

| Implementation | Median ms | Managed MB/op |
| --- | ---: | ---: |
| Our generated port | 25.110 | 4.51 |
| NoJsonSchema | 35.515 | 4.25 |
| Swifter.Json (fast mode) | 35.842 | 4.77 |
| Swifter.Json (default) | 36.517 | 4.77 |
| SpanJson | 41.674 | 3.98 |
| System.Text.Json (source gen) | 46.468 | 4.51 |
| Utf8Json (original) | 52.461 | 4.79 |
| ZCS.Utf8Json (fork) | 53.699 | 4.79 |
| GenJson | 75.421 | 3.98 |
| NetJSON | 81.879 | 82.60 |

Allocated bytes include the result graph and managed temporary allocations in a warmed process. Input setup, pool capacity, native allocations and peak working set fall outside this metric. Original Utf8Json used the port control from its separate run for paired ratios in the CSV. That control took **27.567 ms** on this batch, 9.8% longer than the main-run port median. [All observations, allocations, Arm64 comparisons and launch medians](Json-library-comparison-x64.csv)

## Compatibility

Every candidate ran in an isolated x64 preflight process. The successful cases produced fresh POCOs with matching selected values, array sizes and order. Both runs together produced **79 complete timing observations**, including the repeat port controls. The following seven cases failed preflight.

- **GenJson 1.11.0** returned no expected root on original Twitter, CITM and Canada. The timed minification pipeline succeeded on all three.
- **JsonSrcGen 1.1.1** left non-whitespace JSON unread on original and compact CITM and on the large batch. Its Canada and Twitter results passed the same correctness checks.
- **Utf8Json 1.3.7** exhausted its process stack on Canada. The maintained ZCS.Utf8Json 1.5.1 fork completed that input.

These are the same seven exclusions observed on Arm64. Timings compare the valid input workloads. Skipped-field validation, accepted syntax and type-generation behavior differ across the libraries. [Library versions and observed semantics](Json-library-comparison-arm64.md#compatibility-findings)

## Runner and method

Both benchmark sessions ran sequentially on one GitHub-hosted Ubuntu 24.04.5 x64 VM. BenchmarkDotNet reported an **Intel Xeon 6975P-C at 3.85 GHz** and **two logical CPUs on one exposed physical core**. The worker reported **X64 RyuJIT x86-64-v4**, with AVX2 and AVX-512 available and a reported vector size of 256 bits. The instruction-set list records runtime capabilities. The workload was single-threaded and read preloaded bytes. [GitHub Actions run 45909036579](https://github.com/israellot/simdjson-csharp-benchmarks/actions/runs/45909036579)

SDK **10.0.103**, .NET runtime **10.0.3**, BenchmarkDotNet **0.15.8**, three process launches, six warmups and ten measurement iterations per launch with a 250 ms iteration target. The runtime, SDK, inputs and iteration settings match the earlier Arm64 comparison. The hardware, operating system and hosting conditions differ. BenchmarkDotNet flagged short iterations and multimodal distributions in both x64 sessions. Port-to-Arm64 latency comparisons are comparisons of these two machines and execution environments. All 90 unit tests passed on the runner. [Exact source sent to the runner](https://github.com/israellot/simdjson-csharp-benchmarks/tree/679f52ce6b5ac251bacbc6446ff28170b319a5f4) · [Run and verification script](../tools/benchmarks/run_native_x64.py)

The CSV uses BenchmarkDotNet's median, mean and standard deviation. Its per-launch values are medians of actual workload iterations. The Arm64 reference column matches the same implementation, input and session when possible, including the original-Utf8Json port controls. Main-run cases that previously ran in a supplemental session use the corresponding Arm64 supplemental observation. The x64/Arm64 ratio divides the native x64 median by that Arm64 median.

The raw reports, CPU and SDK inventory, preflight records, verified allowlists, benchmark logs and unit-test output are in the `native-x64-results` artifact attached to the linked Actions run.
