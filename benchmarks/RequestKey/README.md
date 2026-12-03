# Mixed-order RequestKey projection

Each decoder receives one complete UTF-8 object at a time and returns the same unmanaged `RequestKey` with an `int Status` and a `long ElapsedUs`. The decode benchmark consumes both fields in a checksum. The application benchmark decodes, keeps records with `Status >= 500`, sorts those keys by elapsed time in a reusable array, and returns the upper median duration. Allocation figures cover the warmed operation, including sorting. Input generation and the caller's reusable destination array are outside timing.

The [current ARM64 and x64 comparison](../PublicFixtures/README.md#results) runs the same corpus at 1,024 benchmark invocations per iteration with 12 warmups. Each invocation processes all 1,024 records.

## DataContract member access

For the one-field DataContract comparison, run `dotnet run -c Release --project benchmarks/RequestKey -- --datacontract --filter '*'`. The benchmark reads the same UTF-8 object into three structs and returns the decoded integer. BenchmarkDotNet measures the time and managed allocations for a public property with `[JsonPropertyName]`, a public data member, and a private data-member field.

## Historical JsonSkim 1.0.0 verification

Median milliseconds for the same mixed-order 1,024-record batch, measured on .NET 10.0.3 with adaptive 150 ms calibration, five warmups and eight measured iterations per launch. JsonSlim and the hand-written reader allocated zero managed bytes for the complete warmed batch, including the filter-and-sort workload with reusable output storage. Source-generated System.Text.Json allocated 32 bytes per record. [All v1 timings and standard deviations](v1-results.csv) · [Native x64 benchmark, tests and Native AOT consumer](https://github.com/israellot/simdjson-csharp-benchmarks/actions/runs/46001086262)

| CPU and workload | JsonSlim | Source-generated System.Text.Json | Hand-written Utf8JsonReader |
| --- | ---: | ---: | ---: |
| Apple M3 Max, decode | 0.503 | 2.565 | 2.468 |
| Apple M3 Max, filter and sort | 0.515 | 2.605 | 2.592 |
| AMD EPYC 9V74, decode | 0.728 | 3.204 | 3.038 |
| AMD EPYC 9V74, filter and sort | 0.730 | 3.150 | 3.006 |

## Initial milestone measurements

Median milliseconds per 1,024-record batch on .NET 10.0.3 (SDK 10.0.103, BenchmarkDotNet 0.15.8). Each case ran in three fresh processes with five warmup and eight measurement iterations per launch. The Apple M3 Max ran macOS and the AMD EPYC 9V74 ran Ubuntu 24.04 on GitHub Actions. [Measurements, throughput and per-launch medians](results.csv) · [Native x64 run and raw artifacts](https://github.com/israellot/simdjson-csharp-benchmarks/actions/runs/45994365090)

| Decoder | M3 Max decode | M3 Max filter + sort | EPYC decode | EPYC filter + sort | Managed B/record |
| --- | ---: | ---: | ---: | ---: | ---: |
| JsonSlim | 0.526 | 0.539 | 0.730 | 0.731 | 0 |
| Source-generated System.Text.Json | 2.593 | 2.683 | 3.206 | 3.695 | 32 |
| Hand-written Utf8JsonReader | 2.579 | 2.609 | 2.999 | 3.003 | 0 |
| System.Text.Json with extra Unicode validation | 2.756 | 2.831 | 3.374 | 3.425 | 32 |
| Utf8JsonReader with extra Unicode validation | 2.692 | 2.736 | 3.248 | 3.257 | 0 |

JsonSlim decoded 1.95 million records/s on ARM64 and 1.40 million on x64. The zero-allocation result also held for sorting with caller-supplied reusable storage. On x64 the two System.Text.Json filter-and-sort configurations varied across process launches, so their relative timings do not estimate the cost of the Unicode pass reliably. The machine-readable results include standard deviations and individual launch medians.

## Corpus and verification

The synthetic corpus contains 1,024 distinct requests (2,615,659 bytes), including 204 failures. A published seed (20261127) shuffles seven object members for each record. `Status` precedes `ElapsedUs` 509 times. The ignored body occurs before both keys 330 times, between them 352 times, and after them 342 times. The byte counts preceding a selected member have minimum/median/maximum 1/497/4,178. Ignored data include nested objects with a decoy `Status`, escaped and multilingual text, arrays of integers, and long runs of plain text. These payloads favor decoders that can scan long strings efficiently. Both selected keys are present in every timed record. [Corpus generator](RequestCorpus.cs)

All decoders verify both fields of every record against the values used to generate it and the entire sorted list against an independently calculated result. Setup also checks missing and duplicate keys, escaped names, malformed ignored arrays, trailing input, and strict readers' rejection of invalid UTF-8 and unpaired escaped surrogates. The concatenated input SHA-256 is `E4EFACBC4AE6D4FD02B3E06D418ADAF3F7C48A53DFB0DE7DB9E9DFE5B1D94C81`. [Benchmark harness](Program.cs)

## Decoder contracts

JsonSlim uses its generated full-document decoder with validating skips and last-occurrence semantics. Source-generated System.Text.Json uses its generated `JsonTypeInfo<RequestKey>`. The hand-written reader performs escape-aware name comparisons, reads the two integers directly, skips unknown values with `Utf8JsonReader.Skip()`, and consumes the complete input. All methods use the same raw input buffers. [Decoder implementations](Decoders.cs)

The stock .NET methods can skip Unicode validation inside unselected strings. Two additional timed controls wrap those same methods with raw UTF-8 validation and a check for possible escaped surrogate code units. The latter falls back to validating escaped string values and names when necessary. These controls measure the extra validation work separately from the stock API timings.

## Reproduction

Run the following from the solution directory on a native .NET 10 host. The verification command also checks that warmed JsonSlim decoding allocates zero managed bytes across the complete batch.

```sh
dotnet run -c Release --project benchmarks/RequestKey -- --verify
dotnet run -c Release --no-build --project benchmarks/RequestKey -- \
  --filter '*' --invocationCount 1024 --launchCount 3 --warmupCount 12 --iterationCount 8 \
  --envVars DOTNET_TieredCompilation:1 DOTNET_TieredPGO:1 --exporters json --artifacts artifacts/requestkey/local
```

## Streaming an array

The stream benchmark reads all 1,024 records as one UTF-8 JSON array. It compares reads capped at 64 and 8,192 bytes. Setup checks every result against the seeded corpus. Both timed operations rewind the same in-memory input, enumerate every element, and consume both fields in the same checksum. JsonSlim uses synchronous enumeration. The framework baseline uses source-generated System.Text.Json metadata and `DeserializeAsyncEnumerable`, its incremental array API. Its in-memory reads complete synchronously. Both sync and async reads obey the cap. BenchmarkDotNet reports elapsed time and managed bytes per complete array.

```sh
dotnet run -c Release --project benchmarks/RequestKey -- --stream --filter '*' \
  --launchCount 3 --warmupCount 3 --iterationCount 5
```

On an Apple M3 Max with .NET 10.0.15 and SDK 10.0.404, BenchmarkDotNet 0.15.8 measured the following means over three launches. Allocations cover the complete array. [BenchmarkDotNet export](stream-arm64.csv)

| Maximum bytes per read | JsonSlim mean | System.Text.Json mean | JsonSlim allocated | System.Text.Json allocated |
| ---: | ---: | ---: | ---: | ---: |
| 64 | 1.532 ms | 4.758 ms | 8.46 KiB | 33.55 KiB |
| 8,192 | 1.272 ms | 3.195 ms | 8.46 KiB | 33.27 KiB |
