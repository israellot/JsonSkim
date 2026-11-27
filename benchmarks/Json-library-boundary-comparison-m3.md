# M3 Max POCO projection with boundary scanning

Warmed, single-threaded medians in milliseconds. Each operation starts with the same complete UTF-8 buffer and returns a fresh selected POCO graph. The current port validates ignored values. The experimental port scans to their end under the assumption that they contain well-formed UTF-8 JSON. Both traverse the root through its closing delimiter. An application that separately validates its input must account for that cost.

## Fastest verified peer on each input

| Workload | Current port (ms) | Boundary scan (ms) | Fastest peer | Peer (ms) | Peer time / boundary time |
| --- | ---: | ---: | --- | ---: | ---: |
| Twitter | 0.183 | 0.136 | JsonSrcGen | 0.311 | 2.29× |
| Twitter compact | 0.113 | 0.105 | JsonSrcGen | 0.235 | 2.24× |
| Twitter distinct | 0.173 | 0.113 | JsonSrcGen | 0.247 | 2.18× |
| CITM | 0.642 | 0.156 | NoJsonSchema | 1.325 | 8.49× |
| CITM compact | 0.208 | 0.076 | Swifter.Json (fast mode) | 0.375 | 4.93× |
| Canada | 0.938 | 0.163 | JsonSrcGen | 0.839 | 5.16× |
| Request batch | 18.036 | 8.899 | Swifter.Json (fast mode) | 21.207 | 2.38× |

## Complete peer comparison

| Implementation | Twitter | Twitter compact | Twitter distinct | CITM | CITM compact | Canada | Request batch |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Our generated port | 0.183 | 0.113 | 0.173 | 0.642 | 0.208 | 0.938 | 18.036 |
| Boundary scan (prototype) | 0.136 | 0.105 | 0.113 | 0.156 | 0.076 | 0.163 | 8.899 |
| System.Text.Json (source gen) | 0.709 | 0.341 | 0.365 | 3.188 | 0.709 | 2.969 | 41.684 |
| SpanJson | 0.557 | 0.388 | 0.422 | 2.065 | 0.795 | 2.955 | 35.742 |
| Utf8Json (original) | 0.657 | 0.499 | 0.536 | 1.790 | 0.974 | — | 51.327 |
| ZCS.Utf8Json (fork) | 0.678 | 0.531 | 0.576 | 1.825 | 0.933 | 5.204 | 51.786 |
| Swifter.Json (default) | 0.596 | 0.272 | 0.294 | 2.279 | 0.391 | 1.840 | 22.637 |
| Swifter.Json (fast mode) | 0.582 | 0.266 | 0.287 | 2.554 | 0.375 | 1.828 | 21.207 |
| NetJSON | 1.152 | 0.912 | 0.966 | 2.461 | 0.947 | 3.854 | 72.039 |
| GenJson | — | 0.619 | 0.689 | — | 1.142 | — | 66.492 |
| GenJson + timed minification | 1.098 | — | — | 2.255 | — | 4.236 | — |
| JsonSrcGen | 0.311 | 0.235 | 0.247 | — | — | 0.839 | — |
| NoJsonSchema | 0.487 | 0.287 | 0.310 | 1.325 | 0.418 | 1.579 | 29.739 |

## Batch allocations

The 29,871,950-byte batch returns four selected scalar values in nested objects for each of 32,768 requests. Setup checks all 131,072 values and their order. Allocation figures include the returned graph.

| Implementation | Median ms | Managed bytes/op |
| --- | ---: | ---: |
| Boundary scan (prototype) | 8.899 | 4,509,264 |
| Our generated port | 18.036 | 4,509,264 |
| Swifter.Json (fast mode) | 21.207 | 4,771,232 |
| Swifter.Json (default) | 22.637 | 4,771,232 |
| NoJsonSchema | 29.739 | 4,247,064 |
| SpanJson | 35.742 | 3,984,640 |
| System.Text.Json (source gen) | 41.684 | 4,509,736 |
| Utf8Json (original) | 51.327 | 4,794,280 |
| ZCS.Utf8Json (fork) | 51.786 | 4,794,280 |
| GenJson | 66.492 | 3,984,640 |
| NetJSON | 72.039 | 82,601,488 |

## Coverage and method

Apple M3 Max on AC power, native macOS ARM64, .NET 10.0.3, SDK 10.0.103, BenchmarkDotNet 0.15.8. Three process launches, six warmups and ten measurement iterations per launch, targeting 250 ms per iteration. The main, original-Utf8Json and prototype sessions ran sequentially. The CSV includes individual launch medians, standard deviations, package versions and allocated bytes per operation. [Full CSV](Json-library-boundary-comparison-m3.csv)

The harness verifies selected values, array counts and order, and fresh object graphs before timing. NoJsonSchema returns its native generated graph. The NetJSON adapter includes UTF-8 to string conversion and the GenJson minification adapter includes whitespace removal. Swifter fast mode uses its compact option on compact inputs. [Benchmark source](IsraelLot.SimdJson.Benchmarks/JsonLibraryProjectionBenchmarks.cs) · [Original workload and package notes](Json-library-comparison-arm64.md)

The valid inputs allow direct output comparison, while the readers differ in validation. The boundary scan can skip malformed values such as an array with a trailing comma. A separate benchmark measured the scanning algorithm in isolation from peer performance. [Boundary experiment](../artifacts/value-boundary/results.md)

Dashes indicate an inapplicable adapter or a pair that failed the native preflight. Original Utf8Json and its fork share an assembly filename and run in separate builds. The runner checked each binary against its package and repeated the strict port alongside the verified original-Utf8Json cases. The tables use the main-run strict port median.

- main `twitter/GenJson` · Unhandled exception. System.IO.InvalidDataException: GenJson did not produce the expected POCO.
- main `citm_catalog/GenJson` · Unhandled exception. System.IO.InvalidDataException: GenJson did not produce the expected POCO.
- main `citm_catalog/JsonSrcGen` · Unhandled exception. System.IO.InvalidDataException: JsonSrcGen left non-whitespace JSON input unread.
- main `citm_catalog_compact/JsonSrcGen` · Unhandled exception. System.IO.InvalidDataException: JsonSrcGen left non-whitespace JSON input unread.
- main `canada/GenJson` · Unhandled exception. System.IO.InvalidDataException: GenJson did not produce the expected POCO.
- main `request_batch/JsonSrcGen` · Unhandled exception. System.IO.InvalidDataException: JsonSrcGen left non-whitespace JSON input unread.
- legacy `canada/Utf8Json` · Stack overflow.

## Repeatability

The six original-Utf8Json workloads with verified output have matching current-port controls in the main and legacy sessions. Their relative differences give a check on between-session variation.
The observed range was -1.6% to +0.6% across 6 workloads.

80 distinct library/input pairs produced verified results. The CSV contains 86 complete timings including repeated strict controls. Raw BenchmarkDotNet exports are linked for the [main](../artifacts/peer-rerun-m3/main/results/JsonLibraryProjectionBenchmarks-report-full-compressed.json), [legacy](../artifacts/peer-rerun-m3/legacy/results/JsonLibraryProjectionBenchmarks-report-full-compressed.json), [boundary](../artifacts/peer-rerun-m3/boundary/results/JsonLibraryProjectionBenchmarks-report-full-compressed.json) runs.

## Reproduce on the local M3 Max

From the checkout, prepare the input fixtures, then run the local driver and the report generator. The driver uses temporary project copies and checks the host model, process architecture and Utf8Json package binary. [Local driver](../artifacts/peer-rerun-m3/run.py)

```sh
python3 tools/reference/verify.py --prepare-only
python3 artifacts/peer-rerun-m3/run.py
python3 artifacts/peer-rerun-m3/report.py
```
