# UTF-8 text fields in generated POCOs on the Apple M3 Max

The experimental generator reads a JSON string as text into a C# `Memory<byte>` property. The borrowed entry point accepts `Memory<byte>` input so an unescaped value can refer directly to the original byte range. Escaped values need decoded bytes: the prototype allocates a byte array sized to the raw token contents, copies plain runs, and encodes escaped Unicode scalars directly to UTF-8. The returned slice contains exactly the decoded bytes. The copied control uses owned bytes for all nonempty text fields. All three paths project the same values.

The returned memory is writable. Mutating a borrowed slice changes the input; modifying or recycling the input changes the POCO. A single retained slice can keep a whole managed input array alive. Retention and peak working set are outside the per-operation allocation measurements. A non-nullable `Memory<byte>` rejects JSON null, while `Memory<byte>?` distinguishes null from empty text. The experiment treats strings as UTF-8 text; the existing `byte[]` projection semantics for base64 remain separate.

## Validating POCO reader

| Workload | String µs | Borrowed UTF-8 µs | Copied UTF-8 µs | String B/op | Borrowed B/op | Copied B/op |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Twitter | 189.35 | 186.91 | 186.54 | 13,456 | 9,440 | 13,360 |
| Twitter compact | 126.85 | 122.25 | 122.00 | 13,456 | 9,440 | 13,360 |
| Twitter compact, distinct | 168.18 | 173.25 | 173.24 | 13,456 | 9,440 | 13,360 |
| CITM | 657.11 | 650.94 | 665.37 | 14,032 | 14,032 | 14,032 |
| CITM compact | 213.74 | 212.91 | 216.40 | 14,032 | 14,032 | 14,032 |
| Canada | 957.64 | 964.12 | 956.02 | 416 | 272 | 416 |
| 32,768-request batch | 17,644.04 | 17,060.38 | 17,421.12 | 4,509,264 | 3,408,256 | 4,561,688 |
| 4,096 plain multilingual strings | 150.69 | 57.06 | 73.30 | 327,192 | 196,888 | 393,496 |
| 4,096 escaped multilingual strings | 589.01 | 394.16 | 396.29 | 327,192 | 459,032 | 459,032 |

## Trusted-input boundary reader

| Workload | String µs | Borrowed UTF-8 µs | Copied UTF-8 µs | String B/op | Borrowed B/op | Copied B/op |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Twitter | 142.93 | 140.71 | 139.76 | 13,456 | 9,440 | 13,360 |
| Twitter compact | 118.91 | 107.85 | 108.17 | 13,456 | 9,440 | 13,360 |
| Twitter compact, distinct | 120.03 | 117.64 | 117.42 | 13,456 | 9,440 | 13,360 |
| CITM | 166.74 | 167.16 | 165.76 | 14,032 | 14,032 | 14,032 |
| CITM compact | 83.73 | 83.59 | 83.38 | 14,032 | 14,032 | 14,032 |
| Canada | 177.24 | 176.64 | 175.65 | 416 | 272 | 416 |
| 32,768-request batch | 9,562.66 | 9,586.59 | 9,139.49 | 4,509,264 | 3,408,256 | 4,561,688 |
| 4,096 plain multilingual strings | 152.08 | 56.46 | 73.36 | 327,192 | 196,888 | 393,496 |
| 4,096 escaped multilingual strings | 585.56 | 393.82 | 397.25 | 327,192 | 459,032 | 459,032 |

## Allocation and timing trade-offs

The validating batch reader saved 1,101,008 B/op when its service names borrowed the input. Canada selected only four strings, so there was little time to save. CITM selected no strings. The text-rich control isolates the cost of returning UTF-16 strings versus copying or borrowing UTF-8 text. It uses the same decoded text in both wire encodings.

The all-escaped input needs separate byte storage for every selected value. Each buffer in this prototype is sized to the encoded token, and each array entry stores a memory slice. Both contribute to the measured allocation. For plain values the copied-UTF-8 control shows the cost of making the graph independent of the input.

## Workloads and verification

Twitter selects 100 screen names and Canada selects four metadata strings. The request batch selects 32,768 short service names across 29,871,950 input bytes. CITM selects only numeric fields and acts as a control. The two text fixtures contain the same 4,096 values, each consisting of `café 東京 🚀 ` and a decimal index. One writes the Unicode characters directly and the other uses JSON Unicode escapes, including a surrogate pair. Each fixture is preloaded before timing.

Each timed operation returns a fresh graph; it does not convert the returned bytes to .NET strings. Setup verifies all output fields and ordering against independently checked values. A test with a sliced input verifies aliasing by mutating a returned view, and checks decoded escaped text survives input changes. Both the normal and intrinsics-disabled validating builds ran 114 tests; the boundary build ran the six text-specific tests.

BenchmarkDotNet 0.15.8, Apple M3 Max, native ARM64, .NET 10.0.3, Release. Three process launches per case, four warmups and seven measurement iterations per launch, targeting 150 ms. Reported times are medians. The validating and trusted sessions ran sequentially; compare representations within each session. The previous peer results use different sessions. [CSV with per-launch timings](Utf8-poco-text-m3.csv) · [Validating raw data](../artifacts/utf8-poco/validating/results/Utf8TextBenchmarks-report-full-compressed.json) · [Trusted raw data](../artifacts/utf8-poco/trusted/results/Utf8TextBenchmarks-report-full-compressed.json)

## Calling the experimental API

```csharp
[SimdJsonSerializable(typeof(Record), GenerateBorrowedUtf8 = true)]
internal static partial class MyJson { }
internal sealed class Record { public Memory<byte> Name { get; set; } }

// Inside the caller, payload is a byte[] owned by the application.
// var row = MyJson.DeserializeBorrowedRecord(payload.AsMemory())!;
// bool isCheckout = row.Name.Span.SequenceEqual("checkout"u8);
```

## Reproduction

The experiment runs from temporary project copies. The UTF-8 field feature is a benchmark patch. [Generator and runtime patch](../tools/benchmarks/Utf8Poco/borrowed-text.patch) · [Benchmark](../tools/benchmarks/Utf8Poco/Utf8TextBenchmarks.cs.txt) · [Isolation and lifetime tests](../tools/benchmarks/Utf8Poco/Utf8TextTests.cs.txt)

```sh
python3 tools/reference/verify.py --prepare-only
python3 tools/benchmarks/Utf8Poco/run.py artifacts/utf8-poco-repeat
```
