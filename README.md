# JsonSkim

JsonSkim projects selected fields into .NET classes, structs, records, and collections. Its generated generic parser accepts UTF-8 bytes, C# strings, and synchronous streams. Start with the [JsonSkim example](JsonSkim/README.md) and the [public fixture and mixed-position RequestKey benchmarks](benchmarks/PublicFixtures/). The solution also contains the original IsraelLot.SimdJson prototype and its historical comparisons.

## IsraelLot.SimdJson prototype

A managed UTF-8 JSON library for .NET 10. Use a source-generated projection to materialize selected properties into C# objects, or a read-only DOM for random access.

## Read a subset into a POCO

Declare the properties you need and annotate a top-level static partial context. The NuGet package includes the generator. Its generated method accepts ordinary UTF-8 bytes.

```csharp
using System.Text.Json.Serialization;
using IsraelLot.SimdJson;

var batch = OrdersContext.DeserializeOrderBatch(
    """{"batch":"example","orders":[{"id":42,"items":[1,2,3]}]}"""u8);
Console.WriteLine(batch!.Orders[0].Id);

[SimdJsonSerializable(typeof(OrderBatch))]
internal static partial class OrdersContext { }

internal sealed class OrderBatch
{
    [JsonPropertyName("orders")] public List<Order> Orders { get; set; } = [];
}

internal sealed class Order
{
    [JsonPropertyName("id")] public long Id { get; set; }
}
```

The generated method constructs the POCOs directly from a single BOM-free UTF-8 JSON value. Keep the input unchanged during the call. The reader validates skipped fields, including strings, numbers and nested containers. Within one call it can reuse the validation of a large ignored container after an exact byte comparison and a nesting-depth check. The returned objects, strings and collections survive input-buffer reuse.

Missing properties keep their initializers, names are case-sensitive, and a later duplicate value replaces the earlier one. The default nesting limit is 64. Malformed input or an incompatible selected value throws `JsonException`.

Projection contracts support classes with public parameterless constructors and public setters, nested classes, single-dimensional arrays, `List<T>`, `Dictionary<string, T>`, nullable values, strings, booleans, standard integer and floating-point types, `decimal`, `Guid`, `DateTime`, and `DateTimeOffset`. A `byte[]` property reads a base64 string. Property mapping supports `JsonPropertyName` and `JsonIgnore`. Contracts requiring parameterized construction, init-only or required properties, polymorphism, or custom converters are outside this version's projection API.

### Stop after the first matches

Use first-match projection when the first occurrence of each selected property is authoritative and the caller can leave the suffix unchecked. For example, a routing header can precede a large payload.

```csharp
using IsraelLot.SimdJson;

var header = HeaderContext.ProjectFirstHeader("""{"Id":42,"Payload":[1,2,3]}"""u8);
Console.WriteLine(header!.Id);

[SimdJsonSerializable(typeof(Header), GenerateFirstMatch = true)]
internal static partial class HeaderContext { }

internal sealed class Header { public int Id { get; set; } }
```

Each object is populated in input order. Duplicate selected names count once, including escape-equivalent spellings. A present `null` counts when the property type accepts it. Missing fields keep their initializers when their object closes. The generated reader can return from inside the final nested object. A selected array or list consumes every element, and a child that still has needed siblings must consume the rest of its object to reach them.

At an early exit the reader checks the delimiter after the selected value and validates the UTF-8 prefix. An object with zero selected properties can finish at its opening brace. The rest of the input can contain malformed JSON or additional values. Use the existing `DeserializeHeader` on the same context for whole-document validation and last-occurrence semantics.

The [ARM64 benchmark](benchmarks/Property-dispatch-arm64.md) measures the cost when the selected fields come first, come last, or are missing.

## Read a DOM

`Parse` validates the complete document and builds an owned tape of typed values. Its elements stay valid when the caller reuses the original buffer.

```csharp
using IsraelLot.SimdJson;

var document = SimdJsonDocument.Parse("""{"orders":[{"id":42},{"id":93}]}"""u8);
foreach (var order in document.Root.GetProperty("orders"u8).EnumerateArray())
{
    Console.WriteLine(order.GetProperty("id"u8).GetInt64());
}
```

## Borrowing an input buffer

Use `ParseBorrowed(ReadOnlyMemory<byte>)` when the input can stay unchanged through the last read. Dispose the document before returning a rented input buffer or modifying its contents.

```csharp
static long ReadId(ReadOnlyMemory<byte> payload)
{
    using var document = SimdJsonDocument.ParseBorrowed(payload);
    return document.Root.GetProperty("id"u8).GetInt64();
}
```

`TryParseBorrowed` returns the same error codes and offsets as `TryParse`, including numeric range errors in fields the caller never reads. The borrowed DOM stores source slices for integers and ordinary floating-point numbers. A numeric getter or `WriteTo` converts a deferred token on each access. `ValueKind` and `NumberKind` need only its tag. For unusually long floating-point tokens or exponents with three or more digits, the parser checks the range using the runtime conversion and keeps that result. The owned DOM continues to convert every number at parse time.

The borrowed mode reads plain UTF-8 names and strings from the input and rents space for the value tape and decoded escapes. Elements, properties, enumerators and UTF-8 views share the document's lifetime. Finish all reads before disposal. The first `GetUtf8String()`, `NameUtf8`, or `WriteTo` operation that exposes escaped text takes a stable copy of the decoded bytes so the caller never receives a span into a parser rental. `GetString()` and property lookup use the existing buffers directly.

## Parsing and access

`TryParse(input, out var document, out var error)` provides an error code and zero-based input byte offset. A leading UTF-8 BOM is accepted. The default `maxDepth` allows 1,024 nested containers, counting the root. The upstream v5.3.0 default accepts 1,023 arrays around a scalar. Integer tokens must fit in an `Int64` or `UInt64`. Fractional and exponent forms produce finite doubles. Strings must contain valid UTF-8 and escaped surrogates must be paired. Object iteration preserves input order and duplicate names. Property lookup returns the first decoded name that matches.

`ValueKind` uses `System.Text.Json.JsonValueKind`. To send a document or one of its elements through an existing `System.Text.Json` pipeline, call `WriteTo(Utf8JsonWriter)`. Writing preserves property order, duplicate keys and numeric values. Number formatting and escape spellings can change.

## Build and test

```sh
dotnet test SimdJson.slnx -c Release
bash tools/test-package.sh
python3 tools/reference/verify.py
```

The package smoke test packs a local alpha in `artifacts/packages` and installs it into the sample application from an isolated feed. To use it in another application, run the following from the library checkout, supplying the consumer project path.

```sh
dotnet add /path/to/App.csproj package IsraelLot.SimdJson --version 0.1.0-alpha.4 --source "$PWD/artifacts/packages"
```

The native comparison uses the pinned simdjson v5.3.0 reference and corpus. Once the corpus is available, run the POCO benchmarks with the following command.

```sh
dotnet run -c Release --project benchmarks/IsraelLot.SimdJson.Benchmarks -- \
  --filter '*PocoProjectionBenchmarks*' '*LargeBatchProjectionBenchmarks*'
```

The DOM scanner selects Arm64 AdvSimd or x64 AVX2 on supported machines and otherwise uses scalar code. The projection reader uses vectorized string scanning and Arm64 UTF-8 validation where supported, with portable fallbacks.
