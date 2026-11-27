# Managed simdjson and System.Text.Json DOM performance

On an Apple M3 Max, the managed port took less time to read every field in the CITM and Canada files than either System.Text.Json API. For selected-field reads, System.Text.Json took less time on three of the four inputs. System.Text.Json also allocated fewer bytes in every workload, including when both parsers had to return an independently owned DOM.

Each cell gives **median elapsed time / managed bytes allocated per operation**. MB and kB are decimal. Allocations include temporary objects. A warmed array pool can reuse previously allocated buffers, so these figures do not measure peak memory or retained document size.

## Parse and read every value

Both traversals visit objects and arrays in order, request each property name and string as a .NET string, read every number with `GetDouble()`, and read all booleans and nulls. The timing includes computing the same checksum over those values. This workload exercises the conversion work that System.Text.Json can defer until access.

| Input | JsonDocument (borrowed) | JsonElement (owned) | Managed port (owned) |
| --- | ---: | ---: | ---: |
| Two orders | 262 ns / 176 B | 272 ns / 416 B | 272 ns / 1,472 B |
| Twitter | 1.387 ms / 1.06 MB | 1.747 ms / 2.05 MB | 1.489 ms / 4.48 MB |
| CITM catalog | 4.410 ms / 1.13 MB | 4.646 ms / 3.87 MB | 2.417 ms / 7.07 MB |
| Canada | 9.355 ms / 552 B | 9.756 ms / 4.93 MB | 7.674 ms / 15.24 MB |

## Parse and read selected fields

The two-order payload supplies two integer IDs. Twitter supplies 100 status IDs and user screen names. CITM supplies event IDs and start timestamps for 243 performances. Canada supplies the first coordinate pair in each of 480 polygon rings. All paths use the same UTF-8 property keys and typed getters. IDs and timestamps use `GetInt64()` to preserve integer precision.

| Input | JsonDocument (borrowed) | JsonElement (owned) | Managed port (owned) |
| --- | ---: | ---: | ---: |
| Two orders | 205 ns / 72 B | 219 ns / 312 B | 247 ns / 1,368 B |
| Twitter | 0.827 ms / 4,888 B | 0.848 ms / 991.6 kB | 0.937 ms / 3.42 MB |
| CITM catalog | 3.518 ms / 72 B | 3.638 ms / 2.75 MB | 1.867 ms / 5.94 MB |
| Canada | 4.389 ms / 72 B | 4.734 ms / 4.93 MB | 7.142 ms / 15.24 MB |

## Construct the DOM

The two owned methods return an element the caller can retain and use after overwriting the input. System.Text.Json exposes this operation directly in .NET 10 through `JsonElement.Parse(ReadOnlySpan<byte>)`. The borrowed column measures the common short-lived `JsonDocument.Parse(byte[])` path, reading its root kind and disposing it before returning. The managed port validates and converts all scalar values during parsing. [Owned element implementation](https://github.com/dotnet/runtime/blob/v10.0.3/src/libraries/System.Text.Json/src/System/Text/Json/Document/JsonDocument.Parse.cs#L175-L183) · [JsonDocument input lifetime](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.jsondocument.parse?view=net-10.0)

| Input | JsonDocument (borrowed) | JsonElement (owned) | Managed port (owned) |
| --- | ---: | ---: | ---: |
| Two orders | 158 ns / 72 B | 164 ns / 312 B | 231 ns / 1,368 B |
| Twitter | 0.780 ms / 72 B | 0.868 ms / 986.7 kB | 1.063 ms / 3.41 MB |
| CITM catalog | 3.351 ms / 72 B | 3.607 ms / 2.75 MB | 2.032 ms / 5.95 MB |
| Canada | 4.137 ms / 72 B | 4.481 ms / 4.93 MB | 7.218 ms / 15.24 MB |

## Measurement conditions

- **Environment.** Apple M3 Max on AC power, macOS 27.0.1, .NET 10.0.3 Arm64, SDK 10.0.103, BenchmarkDotNet 0.15.8, Release build. Each case had two process launches, four warmups and eight measurement iterations per launch with a 175 ms target. BenchmarkDotNet flagged some shorter iterations and multimodal distributions. Compare within a row. Each workload ran independently, so subtracting a parse-only time from a parse-and-read time is unreliable.
- **Inputs.** The same preloaded UTF-8 bytes were used for every implementation. Input sizes were 32 B (orders), 631,515 B (Twitter), 1,727,204 B (CITM), and 2,251,051 B (Canada). Fixture loading, setup and checksum verification were outside timing. All parsers used a maximum nesting depth of 64. [Pinned upstream fixtures](https://github.com/simdjson/simdjson-data/tree/351949906abde446f0314bf79606fb5d884f5be7/jsonexamples)
- **Verification.** All three APIs produced the same selected-field and full-traversal checksums for each fixture. Setup overwrote the source buffer for both owned DOMs before checking them. The borrowed input stayed valid until disposal. The cases use valid JSON and measure one document at a time. [Benchmark entry points](IsraelLot.SimdJson.Benchmarks/DomComparison.cs) · [Read workloads](IsraelLot.SimdJson.Benchmarks/DomWorkloads.cs)

## Reproduce

```sh
python3 tools/reference/verify.py --prepare-only
dotnet run -c Release --project benchmarks/IsraelLot.SimdJson.Benchmarks -- \
  --filter '*DomComparison.*' --launchCount 2 --warmupCount 4 --iterationCount 8 \
  --iterationTime 175 --exporters json --artifacts artifacts/dom-comparison
```

