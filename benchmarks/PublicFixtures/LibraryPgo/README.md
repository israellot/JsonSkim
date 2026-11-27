# Shipping a library-only Native AOT profile

## Results

**Use the four-fixture profile for the tested reader.** Its median elapsed time fell by 6.1–18.8% on the M3 Max and 6.9–14.3% on the Xeon across the six main cases. All twelve workload/architecture combinations improved in both adjacent on/off pairs. Reported managed allocation per operation stayed the same in every comparison. The package supplies only reader-library profiles; the consuming application's generated code still gets compiled in the normal way. [Round measurements and launch medians](measurements.csv) · [Aggregate and paired changes](summary.csv) · [Four-fixture x64 run](https://github.com/israellot/simdjson-csharp-benchmarks/actions/runs/46055125552)
### Four-fixture profile

Apple M3 Max and Intel Xeon 6975P-C. Times are µs per complete document or batch. Negative change means less elapsed time with the profile.

| Workload | ARM64 off | ARM64 on | Change | x64 off | x64 on | Change |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Best Buy decode | 196.9 | 170.9 | -13.2% | 240.9 | 208.2 | -13.6% |
| Best Buy filter/sort | 195.6 | 174.2 | -10.9% | 246.1 | 210.9 | -14.3% |
| GitHub events | 24.3 | 22.5 | -7.6% | 30.6 | 28.5 | -6.9% |
| Update-center | 255.5 | 207.6 | -18.8% | 360.6 | 316.6 | -12.2% |
| RequestKey decode | 635.9 | 597.3 | -6.1% | 836.9 | 766.8 | -8.4% |
| RequestKey filter/sort | 640.6 | 591.8 | -7.6% | 848.4 | 773.2 | -8.9% |

### Transfer to unseen consumers

I also published a separate Native AOT consumer with new model types and two inputs excluded from both profiles' training. The Canada projection returns feature names and validates the large coordinate arrays it skips. The Twitter projection returns 100 status IDs, languages, retweet counts and nested author verification flags. Every result was checked against a DOM read of the original fixture. The same off/on binaries were run in counterbalanced order, three fresh processes per mode per round, 12 warmups and eight measured iterations of 1,024 documents each. The holdout timings use a direct Stopwatch loop and the median of six process medians per mode. [Canada fixture](https://github.com/simdjson/simdjson-data/blob/351949906abde446f0314bf79606fb5d884f5be7/jsonexamples/canada.json) · [Twitter fixture](https://github.com/simdjson/simdjson-data/blob/351949906abde446f0314bf79606fb5d884f5be7/jsonexamples/twitter.json) · [Launch data](holdouts.csv) · [Native x64 holdout run](https://github.com/israellot/simdjson-csharp-benchmarks/actions/runs/46056878391)

| Unseen projection | M3 Max off | M3 Max on | Change | EPYC 9V74 off | EPYC 9V74 on | Change |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Canada GeoJSON | 1,053.7 | 1,033.3 | −1.9% | 943.0 | 944.0 | +0.1% |
| Twitter | 203.2 | 186.0 | −8.5% | 251.6 | 243.5 | −3.2% |

The two ARM64 Canada pairs had opposite signs (+0.3% and −7.8%); a repeatable gain on that workload remains unestablished. Twitter improved in both pairs on each host. Each x64 comparison uses its own same-VM control, as the three GitHub Actions jobs received different processors.

### Narrow training control

Apple M3 Max and AMD EPYC 7763. Times are µs per complete document or batch. Negative change means less elapsed time with the profile.

| Workload | ARM64 off | ARM64 on | Change | x64 off | x64 on | Change |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Best Buy decode | 194.1 | 196.5 | +1.2% | 342.9 | 334.9 | -2.3% |
| Best Buy filter/sort | 196.8 | 196.6 | -0.1% | 347.6 | 339.2 | -2.4% |
| GitHub events | 24.4 | 25.4 | +4.4% | 46.6 | 46.5 | -0.2% |
| Update-center | 257.2 | 229.0 | -11.0% | 507.4 | 496.4 | -2.2% |
| RequestKey decode | 638.4 | 672.7 | +5.4% | 953.9 | 955.2 | +0.1% |
| RequestKey filter/sort | 648.2 | 671.0 | +3.5% | 959.1 | 959.0 | -0.0% |


The narrower training mix helped update-center but regressed both held-out ARM64 RequestKey cases in both paired comparisons. Its update-center gain alone would have been a poor basis for choosing the general package profile. [Two-fixture x64 run](https://github.com/israellot/simdjson-csharp-benchmarks/actions/runs/46052327460)

## Release integration

`JsonSkimPackageProfile` is a **pack-time** property. A release maintainer selects a profile that matches the release's reader IL. The packaged target then enables it automatically at Native AOT publish time. An application can set `JsonSkimUsePgoProfile=false` to opt out. With an ordinary pack and no selected MIBC, the output package contains neither asset. A clean console consumer passed under JIT, under an ordinary Native AOT publish using the broad package profile, and in MSBuild item checks for the opt-out and JIT cases. The benchmark also checked the disabled state in real native compiler invocations. The candidate package `1.0.0-pgo.candidate` has the exact runtime DLL, analyzer DLL, MIBC and target from the tested four-fixture package.

The throughput claims above apply to revision `ca62946` on .NET 10.0.3. The current development checkout changed the reader IL and moved to a newer SDK during this study. Regenerate and validate a release profile when updating that code or compiler. The package integration was also smoke-packed with the reorganized project and SDK 10.0.404. [NuGet project](../../../src/JsonSkim/JsonSkim.csproj) · [Consumer build target](../../../src/JsonSkim/buildTransitive/JsonSkim.targets)

## Package and training

The first profile (catalog-products) was trained on an Apple M3 Max using one 78-record Best Buy decode batch and one 654-plugin update-center decode per loop, for 12,000 loops. GitHub events and mixed-position RequestKey were held out. Best Buy filter-and-sort uses the same input and decoder as its decode case. Both reported training traces used .NET 10.0.3 with instrumented tiered PGO. `dotnet-pgo merge --include-reference JsonSkim --compressed` selected the library's methods from the trace. The tested MIBC is 2,849 bytes, with 38 method entries and instrumentation data for 29. Its assembly references are `JsonSkim`, `System.Private.CoreLib` and `System.Private.Canon`. Generated consumer methods, fixture models and framework method profiles are excluded. [Two-fixture profile](../../../tools/benchmarks/LibraryPgo/package/catalog-products.mibc) · [Training and metadata checks](../../../tools/benchmarks/LibraryPgo/train.sh)

The first experimental package was built once from runtime revision `ca629462421f8efe9e9f578f89491ecb147d7338`. The packaged JsonSkim DLL matched the DLL loaded during training byte for byte. Both architectures consumed the same `JsonSkim.1.0.0-pgo.study1.nupkg` from an isolated feed and package cache. The package SHA-256 was `5edd04ea321fcf5342333c665975ce14c1727636e9e93f7545da1fce9c6aecff`; its profile SHA-256 was `ad0fd2634775a144064820005fcceec60b34e99679e5d014f626abeb3e5a5e11`.

The second profile (four-fixtures) was trained on the same machine using approximately equal input bytes per fixture: seven Best Buy batches, five catalogs, forty GitHub event arrays, and one mixed-position RequestKey batch per pass for 1,200 passes. Its 3,061 bytes contain 46 JsonSkim methods, 31 with instrumentation data. Its metadata references JsonSkim and framework assemblies. The library DLL in the four-fixture package is byte-for-byte identical to the one in the two-fixture package. Its package SHA-256 is `b870f3b2cbb8c08fea0688cf2c4d36630a1330b28d5b2fae4a5df0ad8d3fdbcb`, and its MIBC SHA-256 is `63e421b5722cd7d2cf41168c0e85402db0c285edfc20888b37a938e477883d39`. [Four-fixture profile](../../../tools/benchmarks/LibraryPgo/package/four-fixtures.mibc)

The package's `buildTransitive/net10.0/JsonSkim.targets` passes a `MibcFile` item to ILCompiler at publish time. Benchmark projects used an ordinary NuGet PackageReference, and BenchmarkDotNet's generated executable inherited the target through the benchmark project. A separate test target copied the compiler response file. The runner checked for exactly one reference to the MIBC in the installed package in every enabled build and zero in every disabled build. The profile is a compiler input; deployed applications need only the compiled code. [NuGet build asset conventions](https://learn.microsoft.com/en-us/nuget/concepts/msbuild-props-and-targets) · [ILCompiler MIBC input](https://github.com/dotnet/runtime/blob/v10.0.3/src/coreclr/nativeaot/BuildIntegration/Microsoft.NETCore.Native.targets)

## Measurement protocol

SDK 10.0.103, ILCompiler 10.0.3, BenchmarkDotNet 0.15.8, speed optimization and the host instruction set. Each publish measured only the JsonSkim decoder. The other two decoders in fixture setup still verified the selected outputs. Each case used three fresh Native AOT processes with 12 warmups, eight measurements and 1,024 full document or batch invocations per iteration. Four rounds ran sequentially on each host: disabled/enabled/enabled/disabled on ARM64, reversed on x64. Each reported time is the median of six process medians, calculated from the eight raw workload iterations in each process. An adjacent pair in the CSV consists of rounds 1–2 or 3–4. Percentages are changes in elapsed time. [Fixture definitions](../README.md#workloads)

## Reproduction

Use the experimental .NET 10 dotnet-pgo tool to regenerate a profile after reader IL changes. For these published numbers use the measured revision with SDK 10.0.103. The training command writes to a fresh directory. Inspect the method dump and assembly-reference check before selecting a profile for a release. The benchmark requires Bash, jq, an ARM64 or x64 .NET 10 SDK, and a working native toolchain.

```sh
DOTNET_PGO_DLL=/absolute/path/to/dotnet-pgo.dll \
  bash tools/benchmarks/LibraryPgo/train.sh artifacts/new-library-profile four-fixtures
dotnet pack src/JsonSkim/JsonSkim.csproj -c Release -p:PackageVersion=1.0.0-pgo.candidate \
  -p:JsonSkimPackageProfile="$PWD/tools/benchmarks/LibraryPgo/package/four-fixtures.mibc" -o artifacts/pgo-feed
bash tools/benchmarks/LibraryPgo/run.sh \
  artifacts/pgo-feed/JsonSkim.1.0.0-pgo.candidate.nupkg artifacts/pgo-comparison
```

Pass `catalog-products` for the narrower mix. To benchmark freshly trained counters, supply the new training directory’s MIBC instead of the checked-in file in the pack command. Use the checked-in compressed profiles to reproduce the tested inputs. Fresh traces can produce different counters. Feed the identical package to both hosts. The runner retains native worker logs, compiler response files, package and profile digests, BenchmarkDotNet JSON, and allocation measurements. [Runner](../../../tools/benchmarks/LibraryPgo/run.sh) · [Pinned dotnet-pgo tool used in this study](https://pkgs.dev.azure.com/dnceng/public/_packaging/dotnet10-transport/nuget/v3/flat2/dotnet-pgo/10.0.3-servicing.26075.103/dotnet-pgo.10.0.3-servicing.26075.103.nupkg)
