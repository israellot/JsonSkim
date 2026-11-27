# Escape handling in DOM and POCO readers on the M3 Max

## Validating DOM

The structural scanner previously fell back to a byte loop for a whole 64-byte block whenever it contained a backslash. It now computes which quotes are escaped with a fixed number of integer operations, carrying one bit across block boundaries. Strings, numbers and document grammar are still validated. The scanner falls back on an out-of-string backslash to preserve scalar offsets for malformed input. [Structural scanner](../src/StructuralIndex.cs) · [simdjson escape scanner](https://github.com/simdjson/simdjson/blob/v5.3.0/src/generic/stage1/json_escape_scanner.h)

| Workload | Current comparison baseline | Adopted escape mask |
| --- | ---: | ---: |
| Escape-heavy DOM | 685.38 µs | 523.50 µs |
| Twitter DOM | 714.38 µs | 683.31 µs |
| CITM DOM | 1.65 ms | 1.66 ms |
| Canada DOM | 3.91 ms | 4.00 ms |
| Escape-heavy structural scan | 221.88 µs | 64.22 µs |
| Twitter structural scan | 199.50 µs | 181.45 µs |
| Canada structural scan | 807.97 µs | 833.86 µs |

Canada contains zero backslashes. Its standalone scan took 3.2% longer with the new code in this comparison. A follow-up kept the ordinary block emitter out of line: the optimized ARM64 scan-loop listing shrank from 732 to 532 bytes, but Canada scan time still rose versus its paired baseline. The adopted version uses the runtime’s default inlining decision. [Inlining experiment](../artifacts/skip-adoption/cold/results/JitProjectionBenchmarks-report-full-compressed.json) · [Adopted ARM64 assembly](../artifacts/skip-adoption/dommask.asm)

DOM timings include borrowed document creation, reading its root kind, and disposal. The separate scan rows only build the structural offset index. Setup compared complete DOM content with System.Text.Json.

## Trusted-input boundary prototype

The revised prototype reuses the DOM's escape mask. In a skipped string it first searches for a quote. After encountering an escaped quote it can locate the first unescaped quote in an entire NEON block. In long stretches without quotes it switches back to the ordinary quote search. These measurements compare versions of the trusted-input prototype on valid JSON. Both skip inner grammar checks. The experimental patch can be applied to an isolated copy of the current source with `git apply tools/benchmarks/BoundaryScan/trusted-skip.patch`. [Benchmark-only patch](../tools/benchmarks/BoundaryScan/trusted-skip.patch)

| Workload | Previous boundary scan | Revised boundary scan |
| --- | ---: | ---: |
| Standalone string, frequent escaped quotes | 133.37 µs | 15.51 µs |
| A container holding an escape-heavy string | 52.58 µs | 24.51 µs |
| One escaped quote, then 260 KB of plain text | 4.73 µs | 4.64 µs |
| 64 escaped quotes, then 260 KB of plain text | 4.96 µs | 4.75 µs |
| 260 KB plain string | 8.77 µs | 4.74 µs |
| Skip Canada | 173.07 µs | 176.40 µs |
| Four-byte container, long remaining input | 74.29 ns | 72.26 ns |
| Compact Twitter, distinct objects | 119.08 µs | 118.40 µs |
| 29.87 MB request batch | 10.41 ms | 9.30 ms |

The plain-string baseline varied between 4.67 µs in the strategy comparison and 8.77 µs in the final run. Plain strings use the same quote-search fast path. The request-batch result also changed direction between runs, so neither workload establishes a general speedup.

The dense string fixture repeats escaped quotes, backslashes and brackets 20,000 times. The container fixture encloses the same token in an array. The sparse and mixed cases check whether SIMD setup or continued vector scanning hurts a predominantly plain string. Each timed call materializes a fresh projection. Setup compares the selected values with System.Text.Json before timing.

The boundary probe reached the following token in 47,560 cases with both NEON and scalar execution. It also checked 96 nesting limits and two truncated inputs. The validated DOM passed 108 tests on each path and matched the native reference on 685 fixtures in owned and borrowed modes. [Boundary checks](../artifacts/skip-adoption/patch-check.log) · [Reference checks](../artifacts/skip-adoption/conformance.log)

## Other candidates

The short-container experiment first tries up to eight scalar bytes and restarts in the general scanner if the value continues. It was inspired by go-json's short-value path. The PMULL experiment replaces the shift/XOR prefix with an ARM polynomial multiplication when supported. Upstream simdjson discusses this trade-off in its ARM64 implementation. [go-json short-value experiment](https://github.com/goccy/go-json/commit/2da917d84f0684ad61505124e612d30ec3f33fd2) · [simdjson ARM64 prefix XOR](https://github.com/simdjson/simdjson/blob/v5.3.0/include/simdjson/arm64/bitmask.h)

| Workload | Previous boundary scan | Mask only | Eight-byte probe | PMULL |
| --- | ---: | ---: | ---: | ---: |
| Skip Canada | 168.84 µs | 170.62 µs | 171.63 µs | 173.78 µs |
| A container holding an escape-heavy string | 51.32 µs | 24.11 µs | 47.76 µs | 50.64 µs |
| Four-byte container, long remaining input | 71.19 ns | 69.94 ns | 66.65 ns | 69.58 ns |
| Compact Twitter, distinct objects | 119.26 µs | 116.72 µs | 121.90 µs | 118.75 µs |
| 29.87 MB request batch | 9.56 ms | 10.45 ms | 11.18 ms | 9.49 ms |

| Workload | Previous boundary scan | Stay in SIMD | Resume quote search across gaps |
| --- | ---: | ---: | ---: |
| Standalone string, frequent escaped quotes | 132.49 µs | 15.59 µs | 15.64 µs |
| One escaped quote, then 260 KB of plain text | 4.68 µs | 14.56 µs | 4.69 µs |
| 64 escaped quotes, then 260 KB of plain text | 4.97 µs | 14.58 µs | 4.70 µs |
| 260 KB plain string | 4.67 µs | 4.67 µs | 4.66 µs |
| Compact Twitter, distinct objects | 118.00 µs | 115.26 µs | 118.60 µs |
| 29.87 MB request batch | 10.40 ms | 10.48 ms | 10.67 ms |

Native Apple M3 Max, .NET 10.0.3, SDK 10.0.103, BenchmarkDotNet 0.15.8. Values are medians. Final comparisons and the string strategy comparison used three process launches per case, four warmups and seven measured iterations per launch with a 150 ms target. Initial screening used two launches. Managed allocations were equal within each comparison. All timings in a given row are from the same session. Raw exports include variance and individual launches. [domconfirm](../artifacts/skip-adoption/domconfirm/results/JitProjectionBenchmarks-report-full-compressed.json) · [patchconfirm](../artifacts/skip-adoption/patchconfirm/results/JitProjectionBenchmarks-report-full-compressed.json) · [screening](../artifacts/skip-adoption/screening/results/JitProjectionBenchmarks-report-full-compressed.json) · [selection](../artifacts/skip-adoption/selection/results/JitProjectionBenchmarks-report-full-compressed.json)
