# DOM allocations and System.Text.Json benchmark rerun

The managed parser reduced warm construction allocations by 76–82% on the four original fixtures. All four independently owned documents retain exactly the same number of bytes as before. The savings come from removing temporary allocations.

## Allocation sources

These are managed bytes per parse before the change. “Retained DOM” includes the final exact-size tape and UTF-8 byte arrays and the document object. A tape entry takes 16 bytes. The depth stack was a minor cost across these inputs.

| Input | Structural offsets | Growing tape | Growing UTF-8 buffer | Depth stack | Retained DOM | Total |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Two orders | 192 | 552 | 312 | 72 | 240 | 1,368 |
| Twitter | 508,056 | 1,048,880 | 1,048,640 | 216 | 804,144 | 3,409,936 |
| CITM catalog | 2,080,968 | 2,097,480 | 524,328 | 128 | 1,239,816 | 5,942,720 |
| Canada | 4,178,144 | 8,388,984 | 312 | 128 | 2,675,168 | 15,242,736 |

The old structural scanner grew a `List<int>`. The parser grew a `List<TapeEntry>` and an `ArrayBufferWriter<byte>`, then copied both into document-owned arrays. Canada needed 167,187 tape entries and just 90 decoded string bytes. Twitter needed 27,259 entries and 367,917 decoded string bytes, so string-buffer growth mattered there.

The scanner, nesting stack, and string decoder now start in stack storage and rent overflow buffers as needed. For larger documents, the parser counts value and property-name entries in the structural index and writes into the final owned tape. Small tapes are copied from stack storage. The document takes an exact-length copy of the decoded UTF-8. Rentals are returned on both success and failure. Written decoded text is cleared when its rental is returned. An input that fails grammar validation can still reserve tape space before the error is found. [DOM builder](../src/DomParser.cs) · [Scratch buffer](../src/ScratchBuffer.cs)

## Warm and first-use allocations

| Input | Before, warm | After, first use¹ | After, warm | Reduction, warm |
| --- | ---: | ---: | ---: | ---: |
| Two orders | 1,368 | 240 | 240 | 82.5% |
| Twitter | 3,409,936 | 2,380,032 | 804,144 | 76.4% |
| CITM catalog | 5,942,720 | 3,864,304 | 1,239,816 | 79.1% |
| Canada | 15,242,736 | 6,871,312 | 2,675,168 | 82.4% |

¹ The first-use measurement ran each dataset in a fresh process after priming the JIT on a small document. It includes the first rentals needed by that input. The warm measurement used four repetitions after warmup. The attribution came from per-thread allocation counters around the original allocation sites in an isolated build. The totals agreed byte-for-byte with the original uninstrumented parser. Array pools can retain scratch storage between calls. Allocated bytes per operation and process peak memory measure different things.

## The same 36 benchmark cases

Each cell shows **median elapsed time / allocated bytes per operation**. The “before” column comes from the original run. The other three columns come from one new run. `JsonElement.Parse` returns an independently owned value. `JsonDocument.Parse` borrows its input, and the benchmark disposes each document inside the operation. BenchmarkDotNet's aggregate allocation estimates can differ slightly from the controlled single-thread attribution above. MB and kB are decimal.

### Parse and read every value

| Input | Port before | Port after | System.Text.Json owned | System.Text.Json borrowed |
| --- | ---: | ---: | ---: | ---: |
| Two orders | 272 ns / 1,472 B | 225 ns / 344 B | 276 ns / 416 B | 260 ns / 176 B |
| Twitter | 1.489 ms / 4.48 MB | 1.614 ms / 1.87 MB | 1.477 ms / 2.05 MB | 1.420 ms / 1.06 MB |
| CITM catalog | 2.417 ms / 7.07 MB | 2.371 ms / 2.37 MB | 4.511 ms / 3.87 MB | 4.456 ms / 1.13 MB |
| Canada | 7.674 ms / 15.24 MB | 7.589 ms / 2.68 MB | 9.563 ms / 4.93 MB | 9.586 ms / 552 B |

The Twitter full-read timing changed direction on repetition. In the full suite, the port took 1.614 ms versus its earlier 1.489 ms. A follow-up run compiled both parser versions into the same benchmark harness and used the identical traversal with a longer 400 ms iteration target. Its medians were 1.510 ms before, 1.396 ms after, and 1.541 ms for the owned System.Text.Json result. Allocation fell from about 4.5 MB to 1.87 MB in both comparisons. The timing evidence does not establish a consistent Twitter speedup or regression.

### Parse and read selected fields

| Input | Port before | Port after | System.Text.Json owned | System.Text.Json borrowed |
| --- | ---: | ---: | ---: | ---: |
| Two orders | 247 ns / 1,368 B | 184 ns / 240 B | 224 ns / 312 B | 213 ns / 72 B |
| Twitter | 0.937 ms / 3.42 MB | 0.820 ms / 809.6 kB | 0.865 ms / 991.7 kB | 0.810 ms / 4,888 B |
| CITM catalog | 1.867 ms / 5.94 MB | 1.725 ms / 1.24 MB | 3.609 ms / 2.75 MB | 3.535 ms / 72 B |
| Canada | 7.142 ms / 15.24 MB | 6.899 ms / 2.68 MB | 4.733 ms / 4.93 MB | 4.333 ms / 72 B |

### Construct the DOM

| Input | Port before | Port after | System.Text.Json owned | System.Text.Json borrowed |
| --- | ---: | ---: | ---: | ---: |
| Two orders | 231 ns / 1,368 B | 163 ns / 240 B | 169 ns / 312 B | 153 ns / 72 B |
| Twitter | 1.063 ms / 3.41 MB | 0.820 ms / 805.2 kB | 0.848 ms / 986.9 kB | 0.782 ms / 72 B |
| CITM catalog | 2.032 ms / 5.95 MB | 1.687 ms / 1.24 MB | 3.459 ms / 2.75 MB | 3.434 ms / 72 B |
| Canada | 7.218 ms / 15.24 MB | 6.632 ms / 2.68 MB | 4.593 ms / 4.93 MB | 4.126 ms / 72 B |

## Verification and reproduction

The rerun used the same comparison source, corpus, and checksums as the [original comparison](SystemTextJson-arm64.md). Both owned DOMs were read after the input buffer had been overwritten. All 29 unit tests passed with normal dispatch and with intrinsics disabled. Ordered DOM results and floating-point bits matched native simdjson on 685 inputs with Arm64 AdvSimd, scalar, and Rosetta-translated AVX2.

Both benchmark runs used an Apple M3 Max on AC power, macOS 27.0.1, .NET 10.0.3 Arm64, SDK 10.0.103, and BenchmarkDotNet 0.15.8. Each case used two process launches, four warmups and eight measured iterations per launch with a 175 ms target. Some iterations were shorter than 100 ms and some timings were multimodal. Latency results are specific to this hardware and workload.

```sh
python3 tools/reference/verify.py --prepare-only
dotnet run -c Release --project benchmarks/IsraelLot.SimdJson.Benchmarks -- \
  --filter '*DomComparison.*' --launchCount 2 --warmupCount 4 --iterationCount 8 \
  --iterationTime 175 --exporters json --artifacts artifacts/dom-comparison-optimized
```
