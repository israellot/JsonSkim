# Deferred numbers in the borrowed DOM

On an Apple M3 Max, the borrowed port's median time to parse Canada and select 960 coordinates fell **42%**, from **6.793 ms** with eager conversion to **3.918 ms** with deferred conversion. `JsonDocument` took **4.271 ms**. Parsing and reading every Canada value cost **6% more** than the eager port, **7.683 ms** versus **7.243 ms**. `JsonDocument` took **9.155 ms** for the full read. Both port versions allocated the same number of managed bytes in these workloads.

## What moved to the getter

The port checks numeric grammar and classifies the number during parsing. For ordinary borrowed numbers, the tape now stores the source offset and byte length. Reading `ValueKind` or `NumberKind` uses the tag alone. A numeric getter converts from that bounded UTF-8 slice on each call. `WriteTo` converts before invoking the writer. Concurrent readers share an immutable tape.

The parser compares integer digit strings with the signed and unsigned 64-bit limits. For floating-point tokens of up to 209 bytes with at most two exponent digits, even the conservative bound on magnitude is finite. Other floating-point tokens use the runtime converter during parsing and keep its value. This retains the existing error code and byte offset for an overflowing number, including when the caller never reads it. The owned DOM retains eager conversion. [Parser](../src/DomParser.cs) · [Getters](../src/SimdJsonElement.cs)

All numbers in the benchmark fixtures qualified for deferral. Canada has 111,080 floating-point tokens and 46 integers. Selecting the first coordinate pair in each of 480 rings reads 960 ordinates, about 0.86% of the document's numbers. Full traversal reads all 111,126 through `GetDouble()`.

## Parse and read every value

Cells show **median time / allocated bytes per operation**. The eager and deferred borrowed ports and both framework controls ran in the same benchmark session. Inputs were preloaded and pools were warm. Small timing differences are specific to this run.

| Input | Deferred borrowed port | Eager borrowed port | JsonDocument (borrowed) | Port (owned) | JsonElement (owned) |
| --- | ---: | ---: | ---: | ---: | ---: |
| Two orders | 237 ns / 168 B | 229 ns / 168 B | 258 ns / 176 B | 226 ns / 344 B | 278 ns / 416 B |
| Twitter | 1.257 ms / 1.06 MB | 1.242 ms / 1.06 MB | 1.409 ms / 1.06 MB | 1.340 ms / 1.87 MB | 1.504 ms / 2.05 MB |
| CITM catalog | 2.118 ms / 1.13 MB | 2.122 ms / 1.13 MB | 4.370 ms / 1.13 MB | 2.287 ms / 2.37 MB | 4.552 ms / 3.87 MB |
| Canada | 7.683 ms / 544 B | 7.243 ms / 544 B | 9.155 ms / 552 B | 7.330 ms / 2.68 MB | 9.580 ms / 4.93 MB |

Canada showed the largest full-read penalty in milliseconds. On CITM the two port medians differed by less than 0.2%. On Twitter the deferred port took about 1.2% longer, and on the 32-byte orders payload the difference was about 8 ns. Deferred conversion moved work onto the traversal path; none of the full-read workloads skipped a number.

## Parse and read selected fields

| Input | Deferred borrowed port | Eager borrowed port | JsonDocument (borrowed) | Port (owned) | JsonElement (owned) |
| --- | ---: | ---: | ---: | ---: | ---: |
| Two orders | 188 ns / 64 B | 191 ns / 64 B | 215 ns / 72 B | 193 ns / 240 B | 218 ns / 312 B |
| Twitter | 0.715 ms / 4,880 B | 0.722 ms / 4,880 B | 0.816 ms / 4,888 B | 0.838 ms / 809.4 kB | 0.877 ms / 991.9 kB |
| CITM catalog | 1.564 ms / 64 B | 1.600 ms / 64 B | 3.578 ms / 72 B | 1.737 ms / 1.24 MB | 3.678 ms / 2.75 MB |
| Canada | 3.918 ms / 64 B | 6.793 ms / 64 B | 4.271 ms / 72 B | 7.106 ms / 2.68 MB | 4.596 ms / 4.93 MB |

A longer repeat of Canada's selected-field workload used five warmups and a 400 ms iteration target. Median times were **4.105 ms deferred, 6.680 ms eager, and 4.300 ms for JsonDocument**. That repeat put the eager-to-deferred saving at 39%. It also narrowed the measured advantage over JsonDocument from 8% to 5%.

## Construct the DOM

| Input | Deferred borrowed port | Eager borrowed port | JsonDocument (borrowed) | Port (owned) | JsonElement (owned) |
| --- | ---: | ---: | ---: | ---: | ---: |
| Two orders | 158 ns / 64 B | 159 ns / 64 B | 156 ns / 72 B | 162 ns / 240 B | 165 ns / 312 B |
| Twitter | 0.702 ms / 64 B | 0.701 ms / 64 B | 0.782 ms / 72 B | 0.806 ms / 805.2 kB | 0.837 ms / 987.4 kB |
| CITM catalog | 1.557 ms / 64 B | 1.627 ms / 64 B | 3.422 ms / 72 B | 1.695 ms / 1.24 MB | 3.439 ms / 2.75 MB |
| Canada | 3.941 ms / 64 B | 6.718 ms / 64 B | 4.239 ms / 72 B | 6.832 ms / 2.68 MB | 4.607 ms / 4.93 MB |

## Verification and reproduction

- The standard 48 comparisons used the same inputs, field selections, typed getters, checksum loops, maximum depth of 64, and disposal boundaries as the [previous borrowed-DOM benchmark](Borrowed-dom-arm64.md). Twelve additional cases timed the previous eager borrowed implementation. The comparison harness compiled its frozen alpha.2 sources under a separate namespace for side-by-side measurement. Setup checked the eager baseline and the new parser against the same `JsonDocument` checksums outside timing. [Standard benchmarks](IsraelLot.SimdJson.Benchmarks/DomComparison.cs) · [Read workloads](IsraelLot.SimdJson.Benchmarks/DomWorkloads.cs)
- Apple M3 Max on AC power, macOS 27.0.1, .NET 10.0.3 Arm64, SDK 10.0.103, BenchmarkDotNet 0.15.8. Each case had two launches, four warmups and eight measurement iterations per launch with a 175 ms target. BenchmarkDotNet flagged short iterations and multimodal timing distributions. MB and kB are decimal. Allocation figures exclude input storage and memory retained in pools.
- All 43 unit tests passed with hardware intrinsics enabled and disabled. Both DOM modes matched native simdjson on 685 fixtures on Arm64, scalar, and Rosetta-translated AVX2. An additional 544 generated numeric cases agreed on acceptance, number kinds and floating-point bits. The packed consumer ran on .NET 10 and 11. [Numeric regression tests](../tests/IsraelLot.SimdJson.Tests/BorrowedNumberTests.cs)

The first command runs the current parser and framework controls. The second uses the preserved eager reference and paired driver in this workspace to reproduce all 60 cases.

```sh
python3 tools/reference/verify.py --prepare-only

dotnet run -c Release --project benchmarks/IsraelLot.SimdJson.Benchmarks -- \
  --filter '*DomComparison.*' --launchCount 2 --warmupCount 4 --iterationCount 8 \
  --iterationTime 175 --exporters json --artifacts artifacts/deferred-current

dotnet run -c Release --project artifacts/deferred-numbers/paired -- \
  --filter '*DomComparison.*' --launchCount 2 --warmupCount 4 --iterationCount 8 \
  --iterationTime 175 --exporters json --artifacts artifacts/dom-comparison-deferred
```
