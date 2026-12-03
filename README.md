# JsonSlim

[![NuGet version](https://img.shields.io/nuget/v/JsonSlim)](https://www.nuget.org/packages/JsonSlim)
[![NuGet downloads](https://img.shields.io/nuget/dt/JsonSlim)](https://www.nuget.org/packages/JsonSlim)
[![CI status](https://github.com/israellot/JsonSkim/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/israellot/JsonSkim/actions/workflows/ci.yml?query=branch%3Amain)
[![Coverage](https://github.com/israellot/JsonSkim/actions/workflows/coverage.yml/badge.svg?branch=main)](https://github.com/israellot/JsonSkim/actions/workflows/coverage.yml)
[![License](https://img.shields.io/badge/license-MIT-blue)](LICENSE)

**One purpose. Maximum performance.**

JsonSlim does one thing. It deserializes JSON into C# objects. For known, trusted data shapes, it generates a parser at compile time that reads the fields in your model and validates everything it skips. With UTF-8 input and an unmanaged result type, that can take **zero managed heap allocations**.

Use JsonSlim alongside System.Text.Json or Newtonsoft.Json on performance-critical paths such as a catalog import or an event consumer. Keep your general-purpose JSON library for serialization, document editing, dynamic models, custom converters, and runtime polymorphism.

## Performance

- **Up to 6.13× the throughput of source-generated System.Text.Json** on the published .NET 10 suite, measured decoding the Best Buy catalog with Native AOT on an AMD EPYC 7763.
- **0 bytes allocated per batch** in the warmed JIT runs of the Best Buy decode benchmark. Each batch reads 78 products into a reused array of value types.
- **Full JSON validation** during deserialization, including structure, string escapes, and Unicode in ignored values.

Each cell shows the System.Text.Json median time divided by the JsonSlim median for the same input and host. Higher is better.

| Workload | JIT · M3 Max | JIT · Xeon 6975P-C | Native AOT · M3 Max | Native AOT · EPYC 7763 |
| --- | ---: | ---: | ---: | ---: |
| Best Buy · decode 78 products | 5.29× | 4.92× | 5.25× | 6.13× |
| Best Buy · keep 51 by price, then sort | 4.84× | 4.82× | 5.38× | 6.04× |
| GitHub · decode 30 events | 2.94× | 2.11× | 2.49× | 2.33× |
| Update-center · build a dictionary of 654 plugins | 2.68× | 1.73× | 2.49× | 2.22× |
| RequestKey · decode 1,024 requests | 5.01× | 3.73× | 4.67× | 5.19× |
| RequestKey · keep 204 failures, then sort | 5.10× | 3.67× | 4.65× | 5.15× |

### Compared with a hand-written reader

Median time per complete document or batch on an Apple M3 Max with warmed JIT (.NET 10.0.3). Lower is better.

| Decode workload | JsonSlim | Source-generated System.Text.Json | Hand-written `Utf8JsonReader` |
| --- | ---: | ---: | ---: |
| Best Buy | 160.8 µs | 850.9 µs | 321.6 µs |
| GitHub events | 23.4 µs | 68.8 µs | 62.9 µs |
| Update-center | 200.3 µs | 537.7 µs | 455.4 µs |
| RequestKey | 545.3 µs | 2,731.7 µs | 2,640.3 µs |

Best Buy reads three fields at fixed positions. The synthetic RequestKey workload varies the positions of its two fields. The other fixtures show the cost of allocating results, including an array of GitHub events and a dictionary of plugin names and versions.

BenchmarkDotNet timed in-memory decoding across three process launches. Each implementation consumed the full input, and setup checked the results against an independent DOM read. The fixtures contain valid JSON. The .NET baselines use their default behavior for skipped strings. The x64 figures come from archived runs of the earlier benchmark repository. [Workloads, methodology, and provenance](benchmarks/PublicFixtures/README.md) · [JIT timings and allocations](benchmarks/PublicFixtures/results.csv) · [Native AOT results](benchmarks/PublicFixtures/NativeAOT.md)

## Getting started

Create a .NET 10 console app and install the package, which includes the source generator. Existing users can follow the [migration guide from JsonSkim](src/JsonSlim/README.md#migrating-from-jsonskim).

```sh
dotnet new console -n Catalog -f net10.0
cd Catalog
dotnet add package JsonSlim
```

Replace `Program.cs` with this example and run `dotnet run`.

```csharp
using Catalog;

var json = """{"Sku":4512,"SalePrice":12.99,"reviews":[{"stars":5}]}"""u8;
var product = JsonSlimParser.Deserialize<Product>(json);
Console.WriteLine(product.Sku); // 4512

internal readonly record struct Product(int Sku, decimal SalePrice);
```

The call to `Deserialize<Product>` tells the generator to emit a parser in the app’s root namespace, `Catalog`. The parser reads the SKU and price directly into the record. It validates the reviews array without building a list or allocating review objects. The same model works with JIT and Native AOT.

## Zero-allocation deserialization

For a service that records request status and latency, both values fit in a struct. This example can run without allocating on the managed heap once the parser is warm.

```csharp
using Catalog;

var json = """{"Status":200,"ElapsedUs":145,"tags":["api","checkout"]}"""u8;
var request = JsonSlimParser.Deserialize<RequestKey>(json);
Console.WriteLine(request.ElapsedUs); // 145

internal readonly record struct RequestKey(int Status, long ElapsedUs);
```

The UTF-8 literal supplies the input bytes directly. The parser returns two numbers by value and skips the tag strings without constructing them. The zero-allocation claim applies to the decode call. If you retain many results, you can write each struct into an existing array. Models that return strings, arrays, dictionaries, or class instances need storage for those results. [Per-workload allocation measurements](benchmarks/PublicFixtures/results.csv)

## Input and streaming

| To read | Call |
| --- | --- |
| One value from BOM-free UTF-8 bytes | `JsonSlimParser.Deserialize<Product>(utf8Bytes)` |
| One value from a C# string or character span | `JsonSlimParser.Deserialize<Product>(jsonText)` |
| A whole array from a UTF-8 stream | `JsonSlimParser.Deserialize<Product[]>(stream)` |
| One element at a time from a streamed array | `JsonSlimParser.EnumerateArray<Product>(stream)` |

Pass UTF-8 bytes when you already have them. Text input is transcoded to UTF-8. For a large top-level array, you can filter as you read and keep only the matching products.

```csharp
using var stream = File.OpenRead("products.json");
foreach (var product in JsonSlimParser.EnumerateArray<Product>(stream))
{
    if (product.SalePrice < 15m)
        Console.WriteLine(product.Sku);
}
```

Stream reads are synchronous, support non-seekable streams, and leave the stream open. Each yielded value owns its data. Finishing enumeration validates the closing bracket and trailing input. Breaking early leaves the suffix unchecked, and read-ahead can move the stream past the last yielded item. [Runnable consumer sample](samples/JsonSlimConsumer/Program.cs)

## Models and mapping

| Family | Supported targets |
| --- | --- |
| Models | Concrete classes, structs, and records, including nested models and constructor-bound members |
| Collections | One-dimensional and jagged arrays, `List<T>`, `Dictionary<string, T>`, and supported concrete subclasses of those lists and dictionaries |
| Numbers | Signed and unsigned 8- through 128-bit integers, `Half`, `float`, and `double`, plus `decimal` and numeric enums |
| Other values | Strings, characters, booleans, `Guid`, date and time types, nullable value types, and `byte[]` from Base64 strings |

Names are case-sensitive, and the last duplicate supplies the final value. Use `[JsonPropertyName]` to map a wire name, including on a positional record.

```csharp
using System.Text.Json.Serialization;

internal readonly record struct CatalogEntry(
    [property: JsonPropertyName("sku")] int Sku,
    [property: JsonPropertyName("sale_price")] decimal SalePrice);
```

Use `[JsonIgnore]`, `[JsonInclude]`, `[JsonRequired]`, and `[JsonConstructor]` to control member and constructor binding. Existing models can also use `[DataContract]` and `[DataMember]`. Concrete parser calls discover their target types and nested members automatically. For an open generic caller, register each concrete root explicitly if the generator cannot discover it elsewhere in the project.

```csharp
using JsonSlim;

[assembly: JsonSlimSerializable(typeof(CatalogEntry))]
```

Malformed JSON, a missing required member, or an incompatible selected value throws `JsonException`. The default nesting limit is 64. Unsupported model shapes produce generator diagnostics. The model guide covers constructor selection, required members, null handling, and parser naming. [API and model guide](src/JsonSlim/README.md) · [DataContract example](src/JsonSlim/README.md#datacontract-attributes)

## Reproduce the benchmarks

From the repository root, use the SDK pinned in `global.json`, Bash, and jq. Supply a fresh output directory for each run. Native AOT also requires the platform’s native build toolchain.

```sh
bash tools/benchmarks/run_public_fixtures.sh artifacts/public-fixtures/my-run
bash tools/benchmarks/run_public_fixtures.sh artifacts/public-fixtures/my-aot-run nativeaot
```

The runner downloads pinned fixtures, verifies their SHA-256 hashes, checks decoder output, and saves the raw BenchmarkDotNet reports and logs. [Benchmark reproduction guide](benchmarks/PublicFixtures/README.md#reproduction)

## Contributing

For performance changes, include a reproducible measurement of the affected workload. The contribution guide covers building, testing, and submitting changes. [Contributing guide](CONTRIBUTING.md) · [Report an issue](https://github.com/israellot/JsonSkim/issues)

## License

JsonSlim uses the [MIT license](LICENSE).
