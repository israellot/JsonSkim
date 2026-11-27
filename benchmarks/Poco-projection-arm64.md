# Direct UTF-8-to-POCO projection on .NET 10 Arm64

A Roslyn source generator emits typed readers for the properties on the caller's POCO. The generated methods allocate the selected object graph, read matching scalars and collections, validate unknown fields, and consume the entire input. They do not construct a JSON DOM.

On the Apple M3 Max, the port delivered **2.06× to 5.01× the throughput of System.Text.Json's source-generated deserializer** across seven inputs. Comparing against the faster of the generated and reflection-based framework results on each input gives a minimum of **2.05×**. These are warm, single-threaded measurements for the specified projections.

## End-to-end deserialization

Times are medians in milliseconds per complete UTF-8 buffer. Speedup is the source-generated System.Text.Json median divided by the port median.

| Input | Input bytes | Generated port (ms) | Generated STJ (ms) | Reflection STJ (ms) | Speedup |
| --- | ---: | ---: | ---: | ---: | ---: |
| Twitter | 631,515 | 0.189 | 0.720 | 0.722 | 3.82× |
| Twitter, compact | 466,906 | 0.126 | 0.347 | 0.345 | 2.75× |
| Twitter, compact and distinct | 492,340 | 0.180 | 0.372 | 0.370 | 2.06× |
| CITM catalog | 1,727,204 | 0.649 | 3.253 | 3.285 | 5.01× |
| CITM, compact | 500,299 | 0.219 | 0.724 | 0.732 | 3.30× |
| Canada GeoJSON | 2,251,051 | 1.100 | 3.061 | 3.047 | 2.78× |
| Distinct request batch | 29,871,950 | 18.974 | 42.304 | 42.624 | 2.23× |

- **Twitter** returns 100 status records with a 64-bit ID and a nested user screen name. **CITM** returns 243 performance records with event IDs and start timestamps. **Canada** returns the collection type, feature type, place name and geometry type, skipping the coordinates. The compact variants remove only insignificant whitespace and preserve string escapes and numeric spellings. Setup verifies every projected value, element count, and array position against the original source. [Fixture benchmarks](IsraelLot.SimdJson.Benchmarks/PocoProjectionBenchmarks.cs) · [Pinned upstream inputs](https://github.com/simdjson/simdjson-data/tree/351949906abde446f0314bf79606fb5d884f5be7/jsonexamples)
- **Distinct request batch** is a deterministic, compact 29.87 MB telemetry payload containing 32,768 unique requests. Each output record has an ID, status code, service name, and elapsed time in a nested POCO. The reader validates and skips headers, span arrays, diagnostic strings, and sample arrays. The benchmark verifies all 131,072 selected scalar values and their ordering against independently computed expectations. [Large-batch benchmark](IsraelLot.SimdJson.Benchmarks/LargeBatchProjectionBenchmarks.cs)
- Managed allocations were close because both libraries materialized the same graph. The request batch allocated 4,509,264 B in the port and 4,509,736 B in either framework path. The port allocated 13,456 B for Twitter, 14,032 B for CITM and 416 B for Canada. Each framework path allocated 472 B more on those inputs. Allocation counts exclude input creation and file I/O.

## What accounts for the comparison

The framework baseline uses `JsonSerializer.Deserialize(utf8, GeneratedContext.Default.Model)`; the reflection control uses `JsonSerializer.Deserialize<Model>(utf8)`. On .NET 10 the framework generator supplies deserialization metadata. The port's generator emits property dispatch, direct assignments, and collection loops that call a specialized UTF-8 cursor. The timings cover code generation's resulting read path and the scanner together. [Microsoft source-generation modes](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/source-generation-modes) · [Generator](../generator/ProjectionGenerator.cs)

The scanner uses cached 64-byte string masks, fused Arm64 UTF-8 validation, and a grammar-checked fast path for compact numeric arrays. For unselected containers of at least 128 bytes, the reader can reuse an earlier validation from the same call after an exact byte match at a compatible nesting depth. A separate counter run recorded 98 matches on Twitter and 178 on CITM, saving repeated grammar walks over 189,728 and 455,773 bytes respectively. Each timed operation starts with a fresh cursor.

The **distinct compact Twitter control** inserts a unique unselected ordinal into every one of the 1,264 objects and preserves the original selected values. That control, Canada and the 29.87 MB request batch had **zero** matched containers. Distinct compact Twitter was the closest to the target. Its three individual launch-median speedups against generated System.Text.Json ranged from **2.03× to 2.10×**. Different schemas, selected-field fractions, runtime versions and CPUs can change the result.

## Verification and reproduction

Apple M3 Max on AC power, macOS 27.0.1, .NET 10.0.3 Arm64, SDK 10.0.103, BenchmarkDotNet 0.15.8. Each case had three process launches, six warmup iterations and ten measurement iterations per launch with a 250 ms target. Inputs and expected outputs were prepared before timing. Each benchmark returns a fresh typed root. The distinct-object control was measured in a separate run with identical settings. BenchmarkDotNet flagged some iterations shorter than 100 ms.

```sh
python3 tools/reference/verify.py --prepare-only
dotnet run -c Release --project benchmarks/IsraelLot.SimdJson.Benchmarks -- \
  --filter '*PocoProjectionBenchmarks*' '*LargeBatchProjectionBenchmarks*' \
  --launchCount 3 --warmupCount 6 --iterationCount 10 --iterationTime 250 --exporters json
```

All 90 unit tests passed with normal and scalar dispatch. A fresh consumer compiled and ran the generated method using only the local NuGet feed on .NET 10 and 11. The conformance check embeds all 283 required JSONTestSuite cases inside an ignored field between two selected values to exercise validation and resumption. All 283 matched on native Arm64, scalar and Rosetta-translated x64. The test suite also covers numeric-array grammar, malformed UTF-8 and escapes, nesting limits, repeated-container depth, selected scalar conversion, and input reuse. [Consumer example](../samples/ReadOrders/Program.cs) · [Reference check](../tools/reference/ProjectionConformance.cs)
