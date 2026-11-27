# Porting simdjson to C# and shipping it on NuGet

Build a fully managed parser for applications that receive UTF-8 JSON, read typed fields, and traverse arrays or objects. Ship one `net10.0` assembly with runtime-selected Arm64 and x64 acceleration and a scalar fallback. Start with an immutable, fully validated document object model (DOM). It gives consumers random access and gives the port a precise reference for correctness. A forward-only On-Demand reader can later reuse the structural scanner.

Use **simdjson v5.3.0**, commit `34f8a72e512a4b3e1c88797d4152b474b6a26dc2`, as the behavioral baseline. The workspace starts empty. Two existing projects inform the design. SimdJsonSharp included an AVX2 managed port with a pointer-based API and is now archived. SimdJson.Net ships a native On-Demand wrapper. The reason to build this package is a managed parser that accepts ordinary byte spans, runs on Apple Silicon and x64, and installs with one package reference. [Upstream release](https://github.com/simdjson/simdjson/releases/tag/v5.3.0) · [SimdJsonSharp](https://github.com/EgorBo/SimdJsonSharp) · [SimdJson.Net](https://www.nuget.org/packages/SimdJson.Net)

## The first public API

A consumer who already has UTF-8 bytes should be able to parse a document, find a field using a UTF-8 literal, and read a number. This is the proposed API for the first preview.

```csharp
using IsraelLot.SimdJson;

var document = SimdJsonDocument.Parse("""{"orders":[{"id":42},{"id":93}]}"""u8);
foreach (var order in document.Root.GetProperty("orders"u8).EnumerateArray())
{
    Console.WriteLine(order.GetProperty("id"u8).GetInt64());
}
```

| Contract | Proposed 1.0 behavior |
| --- | --- |
| Input and errors | `Parse(ReadOnlySpan<byte>)` consumes one complete UTF-8 value and validates through the end, including fields the caller never reads. `TryParse` returns a document on success or an error code and zero-based byte offset on failure. Both entry points use the same parser. |
| Ownership | The document owns its token and string buffers. Elements keep the document alive. Callers can immediately reuse the input array. Parsing a slice needs no padding, pinning, or disposal. |
| Navigation | Provide a value kind, array and object enumeration, property lookup with `string` or a UTF-8 key, and typed getters for strings, booleans, `long`, `ulong`, and `double`. Provide `TryGetProperty` for optional fields. Enumerate duplicate keys in source order and return the first match on lookup, including equivalent escaped keys. |
| Values and limits | Follow the default upstream DOM numeric profile. Preserve 64-bit integers exactly, reject integers outside the signed/unsigned range, and parse fractional or exponent forms as finite doubles. Validate UTF-8 and surrogate pairs during parsing. Use an explicit nesting stack, propose a configurable default depth of 1,024, and check capacity arithmetic before allocating. |

The duplicate-key rule matters when migrating code from `System.Text.Json`, whose DOM lookup returns the last match. Treat typed object serialization, a JSON writer, NDJSON/streaming, and forward-only On-Demand traversal as later extensions. [Upstream DOM contract](https://github.com/simdjson/simdjson/blob/v5.3.0/doc/dom.md) · [Upstream lookup](https://github.com/simdjson/simdjson/blob/v5.3.0/include/simdjson/dom/object-inl.h#L181-L189) · [.NET lookup](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.jsonelement.trygetproperty?view=net-10.0)

## Implementation sequence

### 1. Establish the reference and the consumer

Create the library, tests, a BenchmarkDotNet project, and a small console consumer. Pin upstream and fixture revisions. Build a C++ DOM test executable that emits an ordered sequence of property names and typed values. Record `System.Text.Json` baselines on the same inputs. This milestone is complete when the reference runs in CI, the fixtures are present, and the console project restores a locally packed library.

### 2. Build the scalar parser

Stage 1 scans bytes for structural punctuation and token starts outside strings. Stage 2 consumes those offsets, checks JSON grammar, decodes escapes, and builds an indexed array of tagged values (the tape). Store container end offsets for skipping subtrees and decoded UTF-8 strings in a document-owned buffer. Materialize a .NET string when requested. Start numeric conversion with checked integers and the runtime UTF-8 floating-point parser, enforcing JSON number syntax and full-token consumption. [Upstream stage 1](https://github.com/simdjson/simdjson/tree/v5.3.0/src/generic/stage1) · [Stage 2](https://github.com/simdjson/simdjson/tree/v5.3.0/src/generic/stage2) · [Tape layout](https://github.com/simdjson/simdjson/blob/v5.3.0/doc/tape.md)

Run the example from the packed library. Verify that the supported corpus agrees with the native reference on acceptance, traversal order and values, and that elements remain usable after the caller overwrites the input.

### 3. Accelerate the scanner on Arm64 and x64

Implement Arm64 AdvSimd first on the available Apple Silicon machine, then AVX2 on an x64 runner. Both scanners produce the scalar index format. Carry quote state, backslash parity and UTF-8 validation state across blocks. Use bounded loads and a scalar tail or a padded local copy of the final block. Keep grammar, number conversion, and DOM construction shared. Dispatch once per parse and expose backend selection internally for tests.

Require forced backend runs to agree on indexes for valid input, parsed values, and error diagnostics. Measure each SIMD path on its own hardware. If scanner gains disappear in end-to-end parsing, profile conversion, string storage, and tape allocation before optimizing more instructions.

### 4. Publish a preview and 1.0

Publish a preview after the correctness suite and packed consumer pass. Exercise it in a representative application and review the public API and allocation costs. Then tag and publish 1.0.0 with the support matrix, benchmark results, and known limits. The release is complete when a fresh application restores the public version from nuget.org and runs the README example.

## Correctness and performance gates

- **Conformance.** Run the upstream DOM cases and JSONTestSuite in every backend. Require acceptance of `y_` fixtures within documented limits and rejection of `n_` fixtures. Record the expected outcome for each implementation-defined `i_` case. Compare integer values exactly, floating-point bit patterns, decoded strings, and property order against the pinned C++ DOM. Use `System.Text.Json` as a second comparator where its behavior agrees. [Upstream DOM tests](https://github.com/simdjson/simdjson/tree/v5.3.0/tests/dom) · [Pinned upstream data](https://github.com/simdjson/simdjson-data/tree/351949906abde446f0314bf79606fb5d884f5be7) · [JSONTestSuite](https://github.com/nst/JSONTestSuite)
- **Boundaries.** Generate cases around 16-, 32-, and 64-byte boundaries at different input alignments. Cover escaped quotes, odd and even backslash runs, split UTF-8 sequences, truncated input, invalid suffixes, depth limits, integer extrema, floating-point rounding and negative zero. Use randomized differential tests and retain minimized failures as regression fixtures. Run tests with intrinsics disabled as well as on physical Arm64 and x64.
- **Performance.** Benchmark a small API payload, `twitter.json` for text, `citm_catalog.json` for nested data, and `canada.json` for floating-point coordinates. Measure parse-only, parse plus typed traversal, and parse plus a few field reads. Use `JsonDocument` as the primary .NET baseline, `Utf8JsonReader` for equivalent extraction, and native simdjson DOM as the upstream reference. Some APIs defer decoding or conversion until a getter runs. Include that cost in traversal and extraction measurements, along with required input copies. Consume a checksum and report latency, throughput, and allocated bytes by workload, CPU, and runtime. [Upstream performance guide](https://github.com/simdjson/simdjson/blob/v5.3.0/doc/performance.md) · [.NET reader](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/use-utf8jsonreader)

## NuGet delivery

1. Use `IsraelLot.SimdJson` as a working ID. The registry showed no published version under that ID on November 26, 2026. Confirm the publisher account and final name before the first public upload. Target `net10.0` and run consumers on .NET 10 and 11 across Windows, Linux, and macOS. One managed assembly supports the proposed backends. [Microsoft support lifecycle](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core)
2. Use the upstream MIT option for translated core code. Preserve the upstream copyright and license text, track the origin and notices of individual imports, and check fixture licenses before redistribution. Pack the license, notices, README, XML documentation, repository metadata, and Source Link information. Produce a symbol package alongside the library. [Upstream licensing](https://github.com/simdjson/simdjson/blob/v5.3.0/README.md#license) · [NuGet authoring guidance](https://learn.microsoft.com/en-us/nuget/create-packages/package-authoring-best-practices)
3. Run `dotnet pack -c Release` with SDK package validation. Restore the exact version into a clean console application from an isolated local feed and package cache. Run the example and check both IDs printed. Configure a tagged GitHub Actions release workflow with NuGet Trusted Publishing, then repeat the clean restore against nuget.org after indexing. Use 1.0.0 as the API compatibility baseline for later releases. [Package validation](https://learn.microsoft.com/en-us/dotnet/fundamentals/apicompat/package-validation/overview) · [Trusted Publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing)
