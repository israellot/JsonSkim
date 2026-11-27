# Borrowed simdjson DOM versus System.Text.Json

On an Apple M3 Max, constructing and disposing the borrowed port allocated **64 B per operation** on each of the four inputs. `JsonDocument` allocated **72 B**. Parsing and reading every value took less time with the borrowed port on all four inputs in this run. Canada reversed the result when the consumer read only a few coordinates.

Each cell reports **median elapsed time / managed bytes allocated per operation**. MB and kB are decimal. All borrowed cases include disposal inside the timed operation. The allocation measurement is from a warmed pool. It excludes preloaded input bytes and does not measure the pool's retained capacity or peak memory.

## Parse and read every value

Both libraries walk the same object properties and arrays in order, decode property names and strings to .NET strings, convert all numbers to doubles, and compute the same checksum. The two borrowed modes have an 8 B allocation difference on each input. Most of the allocation on Twitter and CITM comes from requesting .NET strings.

| Input | Borrowed port | Borrowed JsonDocument | Owned port | Owned JsonElement |
| --- | ---: | ---: | ---: | ---: |
| Two orders | 227 ns / 168 B | 267 ns / 176 B | 226 ns / 344 B | 271 ns / 416 B |
| Twitter | 1.255 ms / 1.06 MB | 1.408 ms / 1.06 MB | 1.398 ms / 1.87 MB | 1.503 ms / 2.05 MB |
| CITM catalog | 2.124 ms / 1.13 MB | 4.478 ms / 1.13 MB | 2.344 ms / 2.37 MB | 4.596 ms / 3.87 MB |
| Canada | 7.190 ms / 544 B | 8.392 ms / 552 B | 7.600 ms / 2.68 MB | 8.721 ms / 4.93 MB |

## Parse and read selected fields

The workload reads two integer order IDs, 100 Twitter status IDs and screen names, event IDs and start timestamps for 243 CITM performances, or the first coordinate pair in each of 480 Canada polygon rings. Both DOMs use the same UTF-8 property keys and typed accessors.

| Input | Borrowed port | Borrowed JsonDocument | Owned port | Owned JsonElement |
| --- | ---: | ---: | ---: | ---: |
| Two orders | 187 ns / 64 B | 213 ns / 72 B | 190 ns / 240 B | 224 ns / 312 B |
| Twitter | 0.732 ms / 4,880 B | 0.821 ms / 4,888 B | 0.808 ms / 809.6 kB | 0.850 ms / 991.9 kB |
| CITM catalog | 1.619 ms / 64 B | 3.566 ms / 72 B | 1.719 ms / 1.24 MB | 3.650 ms / 2.75 MB |
| Canada | 6.781 ms / 64 B | 4.246 ms / 72 B | 6.833 ms / 2.68 MB | 4.603 ms / 4.93 MB |

## Construct the DOM

The borrowed methods return the root value kind and dispose the document. The owned methods return a root that remains usable after the caller reuses its input. The port validates and converts every number during construction. System.Text.Json can defer those conversions until a getter runs. On the numeric Canada document, constructing the borrowed port took 6.74 ms against 4.21 ms for `JsonDocument`. Reading every value brought the totals to 7.19 ms and 8.39 ms, respectively.

| Input | Borrowed port | Borrowed JsonDocument | Owned port | Owned JsonElement |
| --- | ---: | ---: | ---: | ---: |
| Two orders | 160 ns / 64 B | 161 ns / 72 B | 160 ns / 240 B | 164 ns / 312 B |
| Twitter | 0.703 ms / 64 B | 0.796 ms / 72 B | 0.810 ms / 805.2 kB | 0.864 ms / 987.3 kB |
| CITM catalog | 1.562 ms / 64 B | 3.497 ms / 72 B | 1.661 ms / 1.24 MB | 3.537 ms / 2.75 MB |
| Canada | 6.743 ms / 64 B | 4.210 ms / 72 B | 6.690 ms / 2.68 MB | 4.400 ms / 4.93 MB |

## Storage and lifetime

`SimdJsonDocument.ParseBorrowed(ReadOnlyMemory<byte>)` holds the input until disposal. The tape uses a rented array. Unescaped property names and strings are slices into the input, and escaped text is decoded into a separate rental. Ordinary string access, lookup and numeric getters use these buffers directly. The first public UTF-8 view of escaped text, or a writer receiving it, takes a stable snapshot of the decoded bytes. These benchmarks request .NET strings and do not request raw escaped views or serialize the DOM. [Document API](../src/SimdJsonDocument.cs) · [Borrowed storage](../src/BorrowedSimdJsonDocument.cs)

## Verification and reproduction

The existing four fixtures, selected-field and full-read code, depth limit of 64, and BenchmarkDotNet settings match the [preceding comparison](Allocation-reduction-arm64.md). The 48 cases include 24 direct borrowed comparisons and 24 owned controls. Setup verifies equal checksums across all four APIs. Source aliasing, disposal, and pool reuse are covered by unit tests. Both port modes matched native simdjson on all 685 conformance fixtures using native Arm64 SIMD, scalar, and Rosetta-translated AVX2. [Benchmark methods](IsraelLot.SimdJson.Benchmarks/DomComparison.cs) · [Workloads](IsraelLot.SimdJson.Benchmarks/DomWorkloads.cs) · [Lifetime tests](../tests/IsraelLot.SimdJson.Tests/BorrowedDomTests.cs)

Apple M3 Max on AC power, macOS 27.0.1, Arm64 .NET 10.0.3, SDK 10.0.103, BenchmarkDotNet 0.15.8. Each case used two process launches, four warmups and eight measured iterations per launch, targeting 175 ms per iteration. Some iterations were shorter than 100 ms and some timing distributions were multimodal. The 160 ns and 161 ns construction times on the two-order input are effectively tied.

```sh
python3 tools/reference/verify.py --prepare-only
dotnet run -c Release --project benchmarks/IsraelLot.SimdJson.Benchmarks -- \
  --filter '*DomComparison.*' --launchCount 2 --warmupCount 4 --iterationCount 8 \
  --iterationTime 175 --exporters json --artifacts artifacts/dom-comparison-borrowed
```
