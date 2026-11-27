# JsonSkim

JsonSkim reads **just the JSON fields your .NET 10 application uses** into a class, struct, or record. For example, a catalog import can read the SKU and sale price of every product while skipping descriptions, images, and reviews. Define the result type and call the generated parser. It validates the entire document without building a JSON DOM.

On a public Best Buy sample, JsonSkim decoded three fields from 78 products **5.29× as fast as source-generated System.Text.Json** on an Apple M3 Max and **4.92× as fast** on an Intel Xeon 6975P-C. The benchmark reused a result array and measured zero managed bytes allocated by JsonSkim per batch. [Measurements and workloads](benchmarks/PublicFixtures/README.md)

## Read your first product

With the .NET 10 SDK, run these commands in Bash from the repository root. They pack JsonSkim and its source generator into a local feed and install the package into a new console app.

```sh
demo=$(mktemp -d)
cp global.json "$demo/"
dotnet pack JsonSkim/JsonSkim.csproj -c Release -o "$demo/feed"
dotnet new console -n Catalog -o "$demo/Catalog" -f net10.0
cd "$demo/Catalog"
dotnet add package JsonSkim --version 1.0.0 --source "$demo/feed"
```

Replace `Program.cs` with the following code. The generator places `JsonSkimParser` in the app's root namespace, which is `Catalog` for this project.

```csharp
using Catalog;
using System.Text.Json.Serialization;

var json = """{"sku":4512,"salePrice":12.99,"reviews":[{"stars":5}]}"""u8;
var product = JsonSkimParser.Deserialize<Product>(json);
Console.WriteLine(product.Sku); // 4512

internal readonly record struct Product(
    [property: JsonPropertyName("sku")] int Sku,
    [property: JsonPropertyName("salePrice")] decimal SalePrice);
```

Run `dotnet run --no-restore` to print `4512`. The concrete type in `Deserialize<Product>` gives the generator everything it needs to discover the model.

## Performance on public JSON

Median microseconds to decode one complete in-memory batch or document on .NET 10.0.3 with tiered JIT. All three decoders produce the same typed results. STJ uses source-generated System.Text.Json metadata. The hand-written decoder uses `Utf8JsonReader`.

| Input and selected fields | Host | JsonSkim | STJ | Hand-written | Speedup vs. STJ |
| --- | --- | ---: | ---: | ---: | ---: |
| 78 Best Buy products · SKU, price, on-sale flag | Apple M3 Max | 160.8 | 850.9 | 321.6 | 5.29× |
| | Intel Xeon 6975P-C | 215.8 | 1,062.3 | 310.2 | 4.92× |
| 30 GitHub events · type, repository, timestamp | Apple M3 Max | 23.4 | 68.8 | 62.9 | 2.94× |
| | Intel Xeon 6975P-C | 30.7 | 65.0 | 55.3 | 2.11× |
| 654 update-center plugins · name, version, required core | Apple M3 Max | 200.3 | 537.7 | 455.4 | 2.68× |
| | Intel Xeon 6975P-C | 338.2 | 583.6 | 401.8 | 1.73× |

Best Buy has fixed field positions and writes into reusable storage. GitHub events allocates a fresh result array, and update-center builds a new dictionary, including its string keys and values. BenchmarkDotNet timed warmed input across three process launches and excluded disk I/O. Each decoder consumed the full input, and setup verified every projected field against an independent DOM read. The fixtures contain valid JSON. JsonSkim also validates Unicode in skipped strings, where the .NET baselines use their default skip behavior. [Method and reproduction](benchmarks/PublicFixtures/README.md#method) · [Raw timings and allocations](benchmarks/PublicFixtures/results.csv) · [Native AOT comparison](benchmarks/PublicFixtures/NativeAOT.md)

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
- Models that depend on custom converters, polymorphic type selection, string enum names, or collection interfaces fall outside the supported contract. The [API and model guide](JsonSkim/README.md) covers scalar types, constructor selection, required members, and registration for open generic callers.

The [package consumer sample](samples/JsonSkimConsumer/Program.cs) exercises all four parser entry points. The original [IsraelLot.SimdJson prototype](src/README.md) documents the separate DOM and first-match APIs. Report bugs or request features in [GitHub Issues](https://github.com/israellot/JsonSkim/issues). JsonSkim uses the [MIT license](LICENSE).
