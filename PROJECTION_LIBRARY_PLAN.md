# A decoding-only JSON library for .NET

JsonSkim 1.0 implements the projection contract described in the [library guide](JsonSkim/README.md), including immutable models and collection roots. The milestones below record the original design and benchmark rationale.

Build one operation for .NET applications that already have UTF-8 bytes and know the fields they need at compile time. The caller defines a small class or struct. A source-generated method reads one JSON object and returns that type. The application can discard the input, filter on the result, or sort compact keys alongside record identifiers.

## Where it earns its place

| Workload | Projection and application decision | What makes it worth testing |
| --- | --- | --- |
| Request and audit log analysis | Read a timestamp and nested response status, keep failed requests, sort by time. | Kubernetes audit records can include complete request and response objects. The selected keys can fit in an unmanaged struct even when the ignored bodies contain strings, arrays and objects. [Kubernetes audit event schema](https://kubernetes.io/docs/reference/config-api/apiserver-audit.v1/#audit-k8s-io-v1-Event) |
| Event routing and replay | Read CloudEvents `type`, `source` or `subject` to select a handler for a structured JSON event. | The envelope carries routing attributes beside application-defined data. This exercises owned strings, optional fields and unpredictable member order. Projection helps when filtering must run in the consumer and the attributes are in the body. [CloudEvents JSON format](https://github.com/cloudevents/spec/blob/main/cloudevents/formats/json-format.md) · [Event Grid filtering examples](https://learn.microsoft.com/en-us/azure/event-grid/event-filtering) |
| GeoJSON feature indexing | Extract a feature ID and one or two application-defined properties, then filter or sort an index of features. | Coordinates can dominate the input. A selected field after the geometry forces a validating decoder to traverse it. A feature collection also exercises arrays of projected structs. [GeoJSON Feature and FeatureCollection](https://www.rfc-editor.org/rfc/rfc7946.html#section-3.2) |

Start with request logs as the reference application. Keep the original buffer index beside each projected key when a later stage needs the full record. If survivors need a full decode, the per-record cost is approximately projection cost plus the survivor fraction times full-decode cost, before downstream work. Measure the crossover against decoding every record once. When callers only need the keys, projection is the entire decoding cost. For sort-heavy jobs, time the sort as well so the application-level gain is visible.

## First public contract

- Input is one complete, contiguous, BOM-free UTF-8 object in a `ReadOnlySpan<byte>`. Preserve the existing class-root handling of JSON `null`; reject it for non-nullable struct roots. The caller supplies framing for multiple records. An object containing an array can project that array into an owned collection.
- Generate one typed entry point per declared root using the existing annotated context. Keep the current writable-property class contract and add mutable structs at the root, in nested properties, and as collection elements. Use the existing scalar conversions and JSON name attributes. Report unsupported model shapes at compile time.
- Ship full-document validation. Consume trailing whitespace, reject extra data, validate ignored values, match names case-sensitively after unescaping, and apply the last occurrence of a selected property. Missing members retain their initialized values. Preserve the existing default depth limit of 64.
- Return owned values. An unmanaged result permits a caller to store a bounded batch in `stackalloc T[n]`; a single struct can simply be returned by value. Selected strings, arrays and lists require their own storage. A numeric-only result is the first candidate for a measured zero-managed-allocation guarantee. [C# stackalloc rules](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/stackalloc)

Consumer code for JsonSkim. Each input buffer contains one already-framed record.

```csharp
using JsonSkim;

[JsonSkimSerializable(typeof(RequestKey))]
internal static partial class RequestContext { }

internal struct RequestKey
{
    public int Status { get; set; }
    public long ElapsedUs { get; set; }
}

internal static class RequestFilter
{
    // Return the upper median duration of failed requests in a small batch.
    internal static long? MedianFailureDuration(ReadOnlySpan<ReadOnlyMemory<byte>> records)
    {
        if (records.Length > 32) throw new ArgumentOutOfRangeException(nameof(records));
        Span<RequestKey> failures = stackalloc RequestKey[32];
        int count = 0;
        foreach (var record in records)
        {
            var key = RequestContext.DeserializeRequestKey(record.Span);
            if (key.Status >= 500) failures[count++] = key;
        }

        var selected = failures[..count];
        selected.Sort(static (a, b) => a.ElapsedUs.CompareTo(b.ElapsedUs));
        return selected.IsEmpty ? null : selected[selected.Length / 2].ElapsedUs;
    }
}
```

For a large retained result set, use an array or pooled buffer sized by the caller. A selected JSON array returned as an ordinary managed array occupies heap storage even when its elements are unmanaged.

## RequestKey benchmark corpus

Use mixed member order within a single batch for the headline measurement. With a published seed, permute the members of each record during fixture generation so `Status` and `ElapsedUs` occupy different slots across records and appear in both relative orders. Include large ignored objects, arrays and strings before, between and after the selected fields. Record their byte sizes and the selected fields' byte offsets across the corpus. A field in the second member slot can still follow a megabyte of ignored data.

Generate bytes once outside timing and feed the identical buffers to every decoder. Keep paired layouts with the same values and ignored payloads for diagnosis, including keys first, keys last and keys straddling a large payload. Measure missing fields separately. To quantify the skip optimization itself, compare the old and improved skip implementations on the same mixed-order corpus with the same validation contract. Report any first-match or trusted-input experiments separately.

## Implementation and decision points

1. **Establish the baseline.** Pin source, SDK, input bytes and expected output for the two existing native architectures. Add a hand-written selective `Utf8JsonReader` implementation and source-generated `System.Text.Json` with the same small output model. Compare class to class and struct to struct. Ensure the hand-written baseline actually enforces the agreed UTF-8 and skipped-value contract, with the cost inside timing. Use the existing fastest eligible peer for each fixture. Publish differences in accepted inputs. [Microsoft reader documentation](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/use-utf8jsonreader)
2. **Make struct projection correct.** Extend root and nested type discovery, generated return types, null handling and assignment. Construct a typed local once, populate it directly and return by value. Exercise explicit parameterless struct initializers, missing members, duplicates, escaped names, nullable nested structs, and array/list elements. Inspect generated code for boxing and mutation of copies. Use a simple unmanaged numeric model with ordinary auto-properties as the first allocation test.
3. **Prove the application result.** Run native x64 and ARM64 on distinct records with 2–4 selected keys. Vary ignored bytes, field position (early, late, missing), escaped names/text, repeated versus unique subtrees, compact versus formatted input, and numeric versus string results. Include tiny records and dense projections as controls. Test both bounded per-record buffers and a single large object containing many records. Measure decode-only, filter-and-sort, and filter-then-fully-decode at several survivor fractions including 0% and 100%. Verify identical keys, order and survivors outside timing. Record records/s, latency, input GB/s, allocated B/record and run-to-run variation.
4. **Optimize the measured bottleneck.** Profile the validating skip path, field dispatch, value conversion and result construction on each architecture. Keep individual changes that improve representative workloads across repeat runs. Use a zero-B/op warmed decode target for the unmanaged numeric model. Aim for at least 2× source-generated System.Text.Json on representative sparse workloads on both architectures. Support a “fastest” claim only for named workloads, runtime, hardware and validation semantics where repeat measurements beat every eligible tested implementation beyond observed variation. Report losses too.
5. **Ship a narrow package.** Produce one runtime-plus-generator NuGet for the existing .NET 10 target. Limit consumer-facing operations to generated decodes. Isolate the prototype DOM, writer-facing helpers and experimental modes from the shipping surface. Generated code runs in the consumer assembly, so identify and version any public runtime helpers it needs. During development use project references. Before a release, verify a clean package consumer, trimming and Native AOT, a scalar fallback run, and conformance on malformed inputs including skipped subtrees, invalid UTF-8, excessive depth and trailing data.

## Evidence and scope of the recommendation

In the recorded whole-document class comparisons, the prototype led six of seven valid-input fixtures on each machine. On the 29.87 MB request batch the M3 Max measured 18.739 ms against 41.722 ms for generated System.Text.Json and 21.257 ms for the nearest peer. The Xeon measured 25.110 ms against 46.468 ms and 35.515 ms respectively. The Xeon run allocated 4.51 MB per operation for both the prototype and System.Text.Json. JsonSrcGen won the Canada fixture on both machines. The first JsonSkim milestone adds an unmanaged struct, a hand-written reader and a filter-and-sort workload. [ARM64 class report](benchmarks/Json-library-comparison-arm64.md) · [x64 class report](benchmarks/Json-library-comparison-x64.md) · [RequestKey milestone](benchmarks/RequestKey/README.md)

The existing first-match mode can return after early keys and leave a malformed suffix unread. On the M3 Max it took 57.7 ns when both keys preceded a 631 KB payload and 237.5 µs when they followed it. The experimental boundary scanner also assumes ignored content is valid. Keep both as research paths for callers who can specify those semantics. Use only full-validation measurements for the first release's performance claims. [Field-order experiment](benchmarks/Property-dispatch-arm64.md) · [Boundary scanner comparison](benchmarks/Json-library-boundary-comparison-m3.md)
