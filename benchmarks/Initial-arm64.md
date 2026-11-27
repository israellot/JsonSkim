# First managed DOM baseline on Arm64

Apple M3 Max, macOS 27.0.1, .NET 10.0.3, SDK 10.0.103, BenchmarkDotNet 0.15.8. These exploratory results use one launch, two warmups and three measured iterations of 200 ms. Timings are means. The Twitter run showed the most variation. Use a longer run to evaluate small differences.

## Parse a complete document

Both parsers start with the same byte array and return the root value kind. The port validates and converts every scalar and owns its arrays. `JsonDocument.Parse` borrows the input, uses pooled metadata, defers scalar conversion, and is disposed within each iteration. Its warm-pool allocation was 72 bytes per call on these inputs. The port's allocation includes temporary buffers and the retained document.

| Input | Input size | Managed port | System.Text.Json | Port allocated per parse |
| --- | ---: | ---: | ---: | ---: |
| Two orders | 32 B | 222 ns | 145 ns | 1,368 B |
| Twitter | 631,515 B | 1.12 ms | 0.93 ms | 3.41 MB |
| CITM catalog | 1,727,204 B | 2.10 ms | 3.51 ms | 5.95 MB |
| Canada | 2,251,051 B | 7.18 ms | 4.19 ms | 15.24 MB |

## Parse and read integer IDs

Both implementations parse an array of orders, traverse every order and sum its ID into an Int64. Setup verifies the checksum. For 1,000 orders, the managed port took 109.4 μs and allocated 545 KB. System.Text.Json took 76.9 μs and allocated 72 bytes. For two orders the means were 311 ns and 245 ns, respectively.

## Structural scan

| Input | Scalar | Arm64 AdvSimd |
| --- | ---: | ---: |
| Twitter | 529 μs | 230 μs |
| CITM catalog | 1,412 μs | 607 μs |
| Canada | 2,266 μs | 1,035 μs |

The scanner benefits from SIMD on all three large files. The complete parser's allocation volume makes structural index storage, tape growth and final buffer copies the first candidates for profiling. Canada also exercises eager double conversion.

## Reproduce

```sh
python3 tools/reference/verify.py --prepare-only
dotnet run -c Release --project benchmarks/IsraelLot.SimdJson.Benchmarks -- \
  --filter '*' --job short --launchCount 1 --warmupCount 2 --iterationCount 3 --iterationTime 200
```
