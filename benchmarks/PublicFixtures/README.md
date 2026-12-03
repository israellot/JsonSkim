# Public JSON fixture benchmarks

These benchmarks decode pinned UTF-8 inputs into the same typed results using JsonSlim, source-generated System.Text.Json metadata on .NET 10, and a hand-written Utf8JsonReader. The suite also runs the existing mixed-position RequestKey benchmark in a separate BenchmarkDotNet process on the same host.

## Workloads

| Workload | Input and measured operation |
| --- | --- |
| Best Buy, decode | 78 product records, 356,947 bytes including NDJSON framing. Decode every original record into an unmanaged product key containing integer SKU, decimal sale price and the on-sale flag. Store every key in a caller-owned array reused across batches. [Pison sample](https://github.com/AutomataLab/Pison/blob/8a01ce3354742365321b39ae1ed44edc2a91f7ad/dataset/bestbuy_sample_small_records.json) |
| Best Buy, filter and sort | Decode the same 78 products, keep the 51 priced below 15, and sort the retained keys by sale price and then SKU using the same reusable storage. The selected fields have fixed property positions in this upstream sample. |
| GitHub events | A 65,132-byte top-level array of 30 events. Return a fresh array of event keys with event type, repository name and a typed `DateTimeOffset`. Skip each event's heterogeneous payload. [simdjson fixture](https://github.com/simdjson/simdjson-data/blob/351949906abde446f0314bf79606fb5d884f5be7/jsonexamples/github_events.json) |
| Update-center | A 533,178-byte catalog. Return a fresh catalog with a `Dictionary<string, PluginVersion>` containing all 654 plugin names, versions and required core versions. String decoding, dictionary growth and result allocation are timed. [simdjson fixture](https://github.com/simdjson/simdjson-data/blob/351949906abde446f0314bf79606fb5d884f5be7/jsonexamples/update-center.json) |
| RequestKey, decode / filter and sort | Original 1,024-record, 2,615,659-byte corpus with two independently positioned selected fields and 204 failures. Its decoder, shuffling, verification, sorting and two additional Unicode-validation controls use the existing benchmark project. [RequestKey benchmark](../RequestKey/README.md) |

## Measurement provenance

The archived measurements and profiles identify the library by its original name, JsonSkim. The archived x64 runs predate this repository. The Xeon JIT run used revision `7143b8d` of the benchmark repository. The EPYC JIT and Native AOT runs used `78f6da1`. The reproduction commands below build the current checkout. [Xeon source](https://github.com/israellot/simdjson-csharp-benchmarks/commit/7143b8dca4c6f4083bf29d3e07bf1e6936af0cf9) · [EPYC source](https://github.com/israellot/simdjson-csharp-benchmarks/commit/78f6da1a437c809d9d07eb7ca3bf873b1526ac04)

## Results

The table below uses tiered JIT. The [Native AOT comparison](NativeAOT.md) measures the same decoders and fixtures with the same invocation, warmup and launch counts. The [NuGet library-profile study](LibraryPgo/README.md) compares Native AOT publishes of the same package with a bundled MIBC enabled and disabled.

Median microseconds per complete document or batch on Apple M3 Max (native ARM64) and Intel Xeon 6975P-C (native x64). Both hosts used .NET 10.0.3, SDK 10.0.103, and BenchmarkDotNet 0.15.8. STJ uses source-generated metadata. The CSV includes all 44 measurements, the extra RequestKey Unicode controls, managed allocations, standard deviations, and the raw median from each launch. [Measurements](results.csv) · [Native x64 run and artifacts](https://github.com/israellot/simdjson-csharp-benchmarks/actions/runs/46009097264)

| Fixture and workload | ARM64 JsonSlim | ARM64 STJ | ARM64 hand-written | x64 JsonSlim | x64 STJ | x64 hand-written |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Best Buy, decode | 160.8 | 850.9 | 321.6 | 215.8 | 1,062.3 | 310.2 |
| Best Buy, filter and sort | 161.3 | 781.5 | 331.6 | 217.9 | 1,050.3 | 312.9 |
| GitHub events, decode | 23.4 | 68.8 | 62.9 | 30.7 | 65.0 | 55.3 |
| Update-center, decode | 200.3 | 537.7 | 455.4 | 338.2 | 583.6 | 401.8 |
| RequestKey, decode | 545.3 | 2,731.7 | 2,640.3 | 819.5 | 3,055.6 | 2,945.4 |
| RequestKey, filter and sort | 543.9 | 2,775.7 | 2,681.3 | 827.8 | 3,041.1 | 2,906.7 |

On x64, raw Best Buy filter-and-sort launch medians were 217.5, 218.5, 220.0 µs for JsonSlim and 314.6, 313.1, 307.0 µs for the hand-written reader. Each launch median uses all eight actual iterations. The table uses BenchmarkDotNet's pooled medians after overhead and outlier handling.

### Earlier adaptive measurements

The previous comparison calibrated the invocation count at startup and used five warmups. The original EPYC 7763 run measured 522.6 µs for JsonSlim and 510.3 µs for the hand-written Best Buy filter-and-sort path. A subsequent profile found JIT promotions during measurement. The original runs used different hosted VMs. [Earlier ARM64 and x64 measurements](adaptive-results.csv) · [Earlier x64 repeat](x64-repeat.csv) · [Warmup investigation](BestBuyProfile/README.md)

## Method

BenchmarkDotNet 0.15.8, Release, three independent process launches per case, 12 warmup iterations and eight measured iterations per launch. Every warmup and measurement executes exactly 1,024 invocations with tiered compilation and dynamic PGO enabled. One operation processes one complete document or batch. Median elapsed times and managed allocations cover warmed in-memory inputs. Downloads, hash verification, disk I/O, NDJSON line splitting and construction of expected results occur outside timing.

Setup checks every projected field against an independent DOM read. For Best Buy this also checks sorted survivors and order, for GitHub it checks event order and timestamp offsets, and for update-center it checks every dictionary key/value pair. All three paths consume the complete document. The stock .NET paths use their normal skipped-string Unicode behavior while JsonSlim validates skipped strings. These timings compare valid fixture bytes. [Models](Models.cs) · [Benchmarks and verification](FixtureBenchmarks.cs) · [Hand-written readers](ManualDecoder.cs)

## Reproduction

From the solution root, run the following on a native ARM64 or x64 host with the .NET 10 SDK, Bash and jq. Supply a fresh output directory. The runner fetches the fixtures by pinned commit and validates SHA-256 on each load. It caches the inputs under `artifacts/public-fixtures/input`. Set `JSONSLIM_FIXTURE_DIR` to use another location. [Source URLs and digests](Fixture.cs)

```sh
bash tools/benchmarks/run_public_fixtures.sh artifacts/public-fixtures/my-run
```

For Native AOT, pass `nativeaot` as the second argument. The runner uses BenchmarkDotNet's Native AOT toolchain with the ILCompiler version bundled with the SDK in `global.json` and checks the runtime and architecture reported by every measured worker. The default mode uses tiered JIT. The published measurements above used SDK 10.0.103 and ILCompiler 10.0.3. Use the linked measurement revisions to reproduce that toolchain.

```sh
bash tools/benchmarks/run_public_fixtures.sh artifacts/public-fixtures/my-aot-run nativeaot
```

The runner checks the reported architecture, case counts, allocation measurements, and the warmup, measurement and invocation counts for each launch. Raw BenchmarkDotNet JSON, CSV and console logs are retained under the chosen directory.
