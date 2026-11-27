# JsonSkim

[![NuGet package from source](https://img.shields.io/badge/NuGet-local%20package-blue)](#read-your-first-product)
[![CI status](https://github.com/israellot/JsonSkim/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/israellot/JsonSkim/actions/workflows/ci.yml?query=branch%3Amain)
[![Line coverage](.github/badges/lines.svg)](https://github.com/israellot/JsonSkim/actions/workflows/coverage.yml?query=branch%3Amain+event%3Apush)
[![Branch coverage](.github/badges/branches.svg)](https://github.com/israellot/JsonSkim/actions/workflows/coverage.yml?query=branch%3Amain+event%3Apush)
[![License](https://img.shields.io/badge/license-MIT-blue)](LICENSE)

JsonSkim generates fast JSON parsers for .NET 10 from the types you define at compile time. For a catalog import, a record with just the SKU and sale price is enough. `Deserialize<T>` reads those fields directly into your record and validates the entire document, including the reviews and images it skips.

On a public Best Buy sample, JsonSkim decoded three fields from 78 products **5.29× as fast as source-generated System.Text.Json** on an Apple M3 Max and **4.92× as fast** on an Intel Xeon 6975P-C. The benchmark reused a result array and measured zero managed bytes allocated by JsonSkim per batch. [Measurements and workloads](benchmarks/PublicFixtures/README.md)

[Try the example](#read-your-first-product) · [Compare performance](#performance-on-utf-8-json) · [Stream an array](#process-an-array-from-a-stream) · [Explore the API](src/JsonSkim/README.md)

## Read your first product

Declare a record with the fields you need. The generator discovers `Product` from the call to `Deserialize<Product>` and places the parser in the app’s root namespace, `Catalog`. Registration attributes are optional.

```csharp
using Catalog;

var json = """{"Sku":4512,"SalePrice":12.99,"reviews":[{"stars":5}]}"""u8;
var product = JsonSkimParser.Deserialize<Product>(json);
Console.WriteLine(product.Sku); // 4512

internal readonly record struct Product(int Sku, decimal SalePrice);
```

To run this example, start in the repository root with Bash and the .NET 10 SDK selected by [global.json](global.json). These commands create the `Catalog` app and install the package built from your checkout into a fresh package cache.

```sh
demo=$(mktemp -d)
cp global.json "$demo/"
dotnet pack src/JsonSkim/JsonSkim.csproj -c Release -o "$demo/feed"
dotnet new console -n Catalog -o "$demo/Catalog" -f net10.0
cd "$demo/Catalog"
dotnet add package JsonSkim --version 1.0.0 --source "$demo/feed" --package-directory "$demo/packages"
```

Replace `Program.cs` in the new app with the C# example above, then run `dotnet run --no-restore`. It prints `4512`.

## Performance on UTF-8 JSON

Speedup is the median time for source-generated System.Text.Json (STJ) divided by the JsonSkim median on the same host and runtime. For example, on the M3 Max with warmed JIT, decoding 78 Best Buy products took 160.8 µs with JsonSkim, 850.9 µs with STJ, and 321.6 µs with a hand-written `Utf8JsonReader`.

| Workload | JIT · M3 Max | JIT · Xeon 6975P-C | Native AOT · M3 Max | Native AOT · EPYC 7763 |
| --- | ---: | ---: | ---: | ---: |
| Best Buy · decode 78 products | 5.29× | 4.92× | 5.25× | 6.13× |
| Best Buy · keep 51 products by price, then sort | 4.84× | 4.82× | 5.38× | 6.04× |
| GitHub · decode 30 events | 2.94× | 2.11× | 2.49× | 2.33× |
| Update-center · build a dictionary of 654 plugins | 2.68× | 1.73× | 2.49× | 2.22× |
| RequestKey · decode 1,024 requests | 5.01× | 3.73× | 4.67× | 5.19× |
| RequestKey · keep 204 failures, then sort by elapsed time | 5.10× | 3.67× | 4.65× | 5.15× |

Best Buy reads SKU, sale price, and the on-sale flag from fixed positions into a reusable result array. The synthetic RequestKey records vary the positions of the status and elapsed-time fields. GitHub events returns a fresh array, and update-center allocates a dictionary and its strings. [Workloads and fixture sources](benchmarks/PublicFixtures/README.md#workloads)

<details>
<summary>Warmed JIT medians in microseconds, including the hand-written reader</summary>

| Workload | M3 Max JsonSkim | M3 Max STJ | M3 Max hand-written | Xeon JsonSkim | Xeon STJ | Xeon hand-written |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Best Buy · decode 78 products | 160.8 | 850.9 | 321.6 | 215.8 | 1,062.3 | 310.2 |
| Best Buy · keep 51 products by price, then sort | 161.3 | 781.5 | 331.6 | 217.9 | 1,050.3 | 312.9 |
| GitHub · decode 30 events | 23.4 | 68.8 | 62.9 | 30.7 | 65.0 | 55.3 |
| Update-center · build a dictionary of 654 plugins | 200.3 | 537.7 | 455.4 | 338.2 | 583.6 | 401.8 |
| RequestKey · decode 1,024 requests | 545.3 | 2,731.7 | 2,640.3 | 819.5 | 3,055.6 | 2,945.4 |
| RequestKey · keep 204 failures, then sort by elapsed time | 543.9 | 2,775.7 | 2,681.3 | 827.8 | 3,041.1 | 2,906.7 |

</details>

BenchmarkDotNet measured median time per complete in-memory batch or document on .NET 10.0.3 across three process launches, after warmup. Startup and disk I/O were excluded. Each decoder consumed the full input. Setup checked every projected value against an independent DOM read. The fixtures contain valid JSON. JsonSkim validates Unicode in skipped strings, while the .NET baselines use their default skip behavior. [Reproduction steps](benchmarks/PublicFixtures/README.md#reproduction) · [JIT timings and allocations](benchmarks/PublicFixtures/results.csv) · [Native AOT timings and allocations](benchmarks/PublicFixtures/NativeAOT.md)

The original x64 BenchmarkDotNet reports and logs are archived with the measured source revisions. The EPYC JIT control ran on the same VM as Native AOT. [Xeon JIT](benchmarks/PublicFixtures/raw/7143b8d-xeon-jit.zip) · [Xeon source](https://github.com/israellot/simdjson-csharp-benchmarks/commit/7143b8dca4c6f4083bf29d3e07bf1e6936af0cf9) · [EPYC Native AOT](benchmarks/PublicFixtures/raw/78f6da1-epyc-aot.zip) · [EPYC JIT control](benchmarks/PublicFixtures/raw/78f6da1-epyc-jit.zip) · [EPYC source](https://github.com/israellot/simdjson-csharp-benchmarks/commit/78f6da1a437c809d9d07eb7ca3bf873b1526ac04)

## Process an array from a stream

For a large top-level array, process one product at a time. Each yielded value owns its data, so you can keep selected products after the stream closes.

```csharp
// In the Catalog app, with a stream containing a UTF-8 JSON array.
foreach (var product in JsonSkimParser.EnumerateArray<Product>(stream))
{
    if (product.SalePrice < 15m)
        Console.WriteLine(product.Sku);
}
```

Stream reads are synchronous and leave the stream open. Finishing enumeration validates the closing bracket and trailing input. Breaking early leaves the suffix unchecked, and read-ahead can advance the stream past the last product you received. Use `Deserialize<Product[]>(stream)` when you want the complete array in memory.

## Model and input compatibility

- Pass BOM-free UTF-8 bytes, a C# string, or a UTF-8 stream. `Deserialize<T>` validates ignored values too. Invalid JSON, an incompatible selected value, or a missing required property throws `JsonException`. The default nesting limit is 64.
- Map nested models, arrays, lists, and string-keyed dictionaries. Records can bind through constructors. Names match case-sensitively, and the last duplicate wins. Use `[JsonPropertyName]` for wire names and `[JsonIgnore]` to omit a member.
- Models that depend on custom converters, polymorphic type selection, string enum names, or collection interfaces fall outside the supported contract. The [API and model guide](src/JsonSkim/README.md) covers scalar types, constructor selection, required members, and registration for open generic callers.

The [package consumer sample](samples/JsonSkimConsumer/Program.cs) exercises all four parser entry points. Report bugs or request features in [GitHub Issues](https://github.com/israellot/JsonSkim/issues). See [how to build, test, and contribute](CONTRIBUTING.md) to work on a change. JsonSkim uses the [MIT license](LICENSE).
