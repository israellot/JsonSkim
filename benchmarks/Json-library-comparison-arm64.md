# Fast C# JSON libraries on partial POCO deserialization

The managed simdjson port had the lowest median time on six of seven inputs. JsonSrcGen won Canada, **0.839 ms** to the port's **1.016 ms**. On the 29.87 MB request batch, the port took **18.739 ms**, Swifter.Json's fast mode **21.257 ms**, and source-generated System.Text.Json **41.722 ms**. That gives the port **1.13×** Swifter's throughput on the batch, compared with **2.23×** System.Text.Json's.

## Results

Median milliseconds per complete UTF-8 input, returning a fresh typed object graph. Lower is faster. “Distinct” is compact Twitter with a unique unselected property added to every object. A dash marks an inapplicable configuration or an output-check failure. The compatibility notes explain each case.

| Library and configuration | Twitter | Twitter compact | Twitter distinct | CITM | CITM compact | Canada | 29.87 MB batch |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Our generated port | 0.190 | 0.125 | 0.179 | 0.638 | 0.216 | 1.016 | 18.739 |
| System.Text.Json (source gen) | 0.736 | 0.340 | 0.365 | 3.175 | 0.729 | 2.981 | 41.722 |
| SpanJson | 0.566 | 0.395 | 0.421 | 2.011 | 0.775 | 2.854 | 35.776 |
| Utf8Json (original) | 0.655 | 0.493 | 0.536 | 1.769 | 1.015 | — | 51.343 |
| ZCS.Utf8Json (fork) | 0.673 | 0.532 | 0.575 | 1.828 | 0.929 | 5.180 | 52.276 |
| Swifter.Json (default) | 0.600 | 0.271 | 0.294 | 2.264 | 0.397 | 1.787 | 22.659 |
| Swifter.Json (fast mode) | 0.579 | 0.266 | 0.287 | 2.236 | 0.368 | 1.812 | 21.257 |
| NetJSON | 1.156 | 0.923 | 0.958 | 2.350 | 0.927 | 3.792 | 71.637 |
| GenJson | — | 0.614 | 0.675 | — | 1.145 | — | 65.558 |
| GenJson + timed minification | 1.107 | — | — | 2.319 | — | 4.345 | — |
| JsonSrcGen | 0.312 | 0.234 | 0.246 | — | — | 0.839 | — |
| NoJsonSchema | 0.491 | 0.287 | 0.310 | 1.308 | 0.409 | 1.499 | 29.507 |

Swifter's default and fast configurations are both shown. The fast configuration uses `DeflateDeserialize` for known compact inputs and `StandardDeserialize` for the original formatted files. Its byte-input API transcodes to pooled character storage inside the timed call. NetJSON's adapter decodes UTF-8 to a string inside the timed call. GenJson's separate minification pipeline rents a buffer, removes whitespace outside strings, parses the resulting span, and returns the rental, all inside timing. The three compact inputs and the batch were passed directly to GenJson in the ordinary GenJson row. [Swifter options](https://github.com/Dogwei/Swifter.Json/blob/fb68e0f2acd23c493112651d06348e420e967a3f/Swifter.Json/JsonFormatterOptions.cs) · [Swifter byte-input implementation](https://github.com/Dogwei/Swifter.Json/blob/fb68e0f2acd23c493112651d06348e420e967a3f/Swifter.Json/JsonFormatter.Span.cs) · [NetJSON API](https://github.com/rpgmaker/NetJSON/blob/184123ce75b06a9e7258d650456289a7c25780a0/NetJSON/NetJSON.cs#L3553-L3566)

## The 32,768-request batch

Each implementation returned the same four scalar values per request, including a nested service name and elapsed time. Setup checked all 131,072 selected values and their order. An independent per-input counter in the original projection study found zero repeated-container matches on this batch. The fastest alternative was Swifter.Json. SpanJson used fewer managed bytes than either Swifter or the port.

| Implementation | Median ms | Managed MB/op |
| --- | ---: | ---: |
| Our generated port | 18.739 | 4.51 |
| Swifter.Json (fast mode) | 21.257 | 4.77 |
| Swifter.Json (default) | 22.659 | 4.77 |
| NoJsonSchema | 29.507 | 4.25 |
| SpanJson | 35.776 | 3.98 |
| System.Text.Json (source gen) | 41.722 | 4.51 |
| Utf8Json (original) | 51.343 | 4.79 |
| ZCS.Utf8Json (fork) | 52.276 | 4.79 |
| GenJson | 65.558 | 3.98 |
| NetJSON | 71.637 | 82.60 |

Managed allocation figures include the output graph and temporary managed allocations on a warmed process. They exclude input setup, previously rented buffers, native storage and peak memory. NetJSON's timed UTF-16 string conversion contributes to its 82.60 MB/op. The [CSV results](Json-library-comparison-arm64.csv) include allocated bytes and process-launch timing for every measured case.

## How the shortlist was chosen

- **SpanJson 4.2.1 and Utf8Json 1.3.7** led the large JSON deserialization rows in Im5tu's published .NET 10 suite. Its workload and input conversions differ from this one. Here both receive the existing UTF-8 array. **ZCS.Utf8Json 1.5.1** is the maintained fork and was tested separately from the archived original. [Independent benchmark and source](https://github.com/Im5tu/SerializationBenchmarks#net-10---json-last-run-2026-01-27) · [SpanJson](https://github.com/Tornhoof/SpanJson) · [Utf8Json](https://github.com/neuecc/Utf8Json) · [Fork release](https://github.com/zcsizmadia/ZCS.Utf8Json/releases/tag/v1.5.1)
- **GenJson 1.11.0, JsonSrcGen 1.1.1 and NoJsonSchema.SourceGenerator 1.2.0** offer generated UTF-8 readers. GenJson and JsonSrcGen read the shared POCO classes. NoJsonSchema generates its own classes and parser from a JSON Schema. Its native result has the same nested fields, array shapes, and numeric types. We normalized its graphs only in untimed verification. [GenJson benchmarks](https://github.com/PereViader/GenJson#benchmark) · [JsonSrcGen benchmarks](https://github.com/trampster/JsonSrcGen/tree/master/Benchmarks) · [NoJsonSchema benchmarks and design](https://github.com/hadashiA/NoJsonSchema)
- **Swifter.Json 1.6.0.9 and NetJSON 1.4.7** are speed-oriented typed serializers. Swifter's compact-input setting was relevant to the four compact cases, including the batch. Both run with explicit wire-name mappings on the shared model classes. [Swifter.Json](https://github.com/Dogwei/Swifter.Json) · [NetJSON](https://github.com/rpgmaker/NetJSON)
- **Jil 2.17.0 and 3.0.0-alpha2** failed to initialize their deserializer on this .NET 10 runtime with an ambiguous `TimeSpan.FromSeconds` reflection lookup. This produced no POCO to time. Microsoft's performance repository records the same failure. [Jil](https://github.com/kevin-montrose/Jil) · [.NET performance issue](https://github.com/dotnet/performance/issues/4422)

## Compatibility findings

- **Original Utf8Json** exhausted the process stack on the valid 2.25 MB Canada fixture. The fork returned the verified Canada graph. Because both packages ship `Utf8Json.dll` with the same simple assembly name, the original ran in a separate build against its own package and was paired with a repeat of the port on its six compatible inputs. The port controls in that run differed from the main run by -1.0% to +1.4%. The table uses the main-run port times.
- **GenJson** returned `null` on the three original formatted fixtures. Its documentation requires minified input. The compact Twitter variants, compact CITM, and request batch passed directly. The timed minification row gives an end-to-end result for the original files using an explicit adapter. [GenJson input limitations](https://github.com/PereViader/GenJson/blob/b4a181cc4776f4d4447ead89414f7c102b53d13d/README.md#limitations)
- **JsonSrcGen** returned only one of 243 performances on both CITM files and one of 32,768 requests on the batch. Its UTF-8 API returned non-whitespace input unread. The adapter uses a warmed converter and a fresh root for each call and checks that only trailing whitespace remains. All three Twitter cases and Canada passed. [JsonSrcGen UTF-8 API](https://github.com/trampster/JsonSrcGen#utf8-support) · [Versioned skip implementation](https://github.com/trampster/JsonSrcGen/blob/1.1.1/JsonSrcGen.Inputs/JsonUtf8SpanExtensions.cs#L921-L958)
- **Validation semantics differ.** In small separate probes, the port and System.Text.Json rejected a trailing comma in an ignored array and a second root after the selected object. SpanJson, both Utf8Json versions, both Swifter modes, and GenJson returned the selected ID on both inputs. NoJsonSchema also returned the ID, consistent with its lightweight skipped-container scan. JsonSrcGen and NetJSON accepted the ignored trailing comma. Writing the selected `statuses` key as `stat\u0075ses` produced a different graph for both Utf8Json versions, NetJSON, JsonSrcGen, and NoJsonSchema. These observations apply to these configurations and probes. [NoJsonSchema generated skip code](https://github.com/hadashiA/NoJsonSchema/blob/71c9276fbc813a2206b0927c7daf815dd1a8262a/samples/Bench/Generated/NoJsonBenchSerializer.g.cs#L579-L592)

## Measurement and reproduction

The seven inputs are the [established projection workloads](Poco-projection-arm64.md). All methods start with the same preloaded bytes, call a serializer-specific delegate selected in setup, and return the result. Setup compares every projected field and array order with the original JSON or the independently computed batch values, and checks for fresh roots, arrays, and nested objects across repeated calls. The port and its generator are referenced directly from source. Third-party packages are benchmark dependencies. [Harness](IsraelLot.SimdJson.Benchmarks/JsonLibraryProjectionBenchmarks.cs) · [Shared POCOs](JsonLibraryModels/ProjectionModels.cs) · [Schema for NoJsonSchema](IsraelLot.SimdJson.Benchmarks/NoJsonModels.json)

Apple M3 Max on AC power, macOS 27.0.1, .NET SDK 10.0.103, .NET 10.0.3 Arm64, BenchmarkDotNet 0.15.8. Every case used three launches, six warmup iterations, and ten measurement iterations per launch, targeting 250 ms. The main run, the three timed minification cases, and the original-Utf8Json run used the same settings. Some iteration times were short or multimodal. Timings are warmed single-threaded measurements on valid input.

```sh
python3 tools/reference/verify.py --prepare-only
dotnet run -c Release --project benchmarks/IsraelLot.SimdJson.Benchmarks -- \
  --filter '*JsonLibraryProjectionBenchmarks*' --launchCount 3 --warmupCount 6 \
  --iterationCount 10 --iterationTime 250 --exporters json --artifacts artifacts/library-comparison

LegacyUtf8Json=true dotnet run -c Release --project benchmarks/IsraelLot.SimdJson.Benchmarks -- \
  --filter '*JsonLibraryProjectionBenchmarks*' --launchCount 3 --warmupCount 6 \
  --iterationCount 10 --iterationTime 250 --exporters json --artifacts artifacts/library-comparison-legacy
```

To check a single valid workload without timing, run the benchmark application with `--verify-library-projection request_batch/SwifterFast`. Timings are omitted for configurations that fail the output check.
