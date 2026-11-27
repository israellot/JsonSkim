# ARM64 update-center profile

The largest measured cause of the Native AOT gap is profile-guided code generation in the validating projection loop. The catalog has 654 plugins and 10,790 immediate plugin properties. Only 1,308 properties are selected. Of the 9,482 ignored properties, 7,546 have string values and 1,936 have array values. This makes the cost of recognizing a name and skipping its value visible thousands of times per document.

## Same source, different compilation

The original comparison was 200.3 µs with warmed JIT and 285.4 µs with Native AOT (+42.5%). I reproduced the original source from benchmark commit `78f6da1a437c809d9d07eb7ca3bf873b1526ac04` in an isolated checkout. Its benchmark models, generator and reader sources match this repository’s commit `bf936b4`. The table gives medians in microseconds per full 533,178-byte catalog on the same Apple M3 Max. Each BenchmarkDotNet 0.15.8 case used SDK 10.0.103, runtime/ILCompiler 10.0.3, three fresh processes, 12 warmups, eight measured iterations and 1,024 complete decodes per iteration. Setup verified all 654 key/value pairs against a DOM read. Allocation was constant across profile variants within each runtime. [Historical comparison](../NativeAOT.md) · [Measurements and individual launch medians](measurements.csv)

| Build of the historical decoder | µs/catalog |
| --- | ---: |
| JIT, normal tiering and dynamic PGO | 204.9 |
| JIT, tiering enabled and dynamic PGO disabled | 289.7 |
| Native AOT, speed optimization and native instruction set | 276.5 |
| Native AOT, also trained on Best Buy and GitHub events | 272.0 |
| Native AOT, also trained on update-center | 233.5 |

Disabling dynamic PGO alone cost the warmed JIT 84.8 µs. Giving the native compiler catalog-derived method and edge profiles recovered 43.0 µs of the reproduced 71.6 µs gap, or **60%**, with identical decoder source. The unrelated profile recovered 4.5 µs. These experiments change several compilation decisions together, so they establish the importance of the profile without assigning a cost to each instruction.

## CPU samples and assembly

Two additional warmed processes repeatedly called the same generated decoder using the original model declarations and a small driver. macOS `sample` sampled each process for six seconds at a requested 1 ms interval. The table shows exclusive main-thread samples. JIT addresses were resolved using the runtime's process-specific perf map and Native AOT addresses using native symbols. Profiling runs are separate from the uninstrumented timings. [Main-thread sample counts](native-samples.csv)

| Exclusive frame | Native AOT, 4,918 samples | Tier 1 JIT, 4,932 samples |
| --- | ---: | ---: |
| Generated plugin reader, including inlined code | 22.8% | 54.6% |
| Out-of-line raw string reader with escape flag | 18.9% | 1.6% |
| Out-of-line skipped-container parser | 17.2% | 18.4% |
| Out-of-line `SkipValue` | 11.0% | 0.0% |
| Dictionary insertion (`TryInsert`) | 2.2% | 1.8% |

Sample attribution moves into the caller when a method is inlined. The listings below come from the actual BenchmarkDotNet workers in separate disassembly runs. The JIT listing comes from the final Tier 1 version; the AOT listings come from the Mach-O managed-code section.

- **Stock AOT** branches to `SkipValue` for an unmatched name and calls `TryReadNull` and `ReadString` for selected strings. The skip helper has its own control flow and register saves. The generated plugin reader occupies 2,496 bytes including final alignment.
- **Warmed JIT** lays out the common unmatched-name path inside the generated reader. It tests the token byte, uses the cached string-stop mask, finds a stop with `rbit`/`clz`, verifies the closing quote and advances the cursor in the same method. The Tier 1 listing reports 7,736 bytes and 94 inlinees with PGO data. String validation and container skipping still have fallback paths.
- **Catalog-trained AOT** also emits the quote/stop-mask path inline. The native benchmark reader grows to 6,768 bytes including final alignment. Its direct calls to both `SkipValue` and `ReadString` disappear. Cold validation, unescaping, and container paths remain reachable. Both the stock AOT and warmed JIT listings already contain ARM64 SIMD for classification. Forcing inlining alone in exploratory builds enlarged the native method with little change to the catalog timing. Code size alone does not explain the gain.

[Generated reader, stock AOT](asm/aot-plugin.asm) · [Generated reader, Tier 1](asm/jit-tier1-plugin.asm) · [Generated reader, catalog-trained AOT](asm/aot-trained-plugin.asm)

## Forcing SkipValue to inline

On the M3 Max I compared the default reader with an otherwise identical build applying `MethodImplOptions.AggressiveInlining` to `ProjectionReader.SkipValue` only. Each configuration ran in six fresh normal-tiering JIT processes with dynamic PGO enabled, 12 warmups, eight actual iterations and 1,024 update-center decodes per iteration. The table uses the median of the six process medians per configuration. The historical build order was default/forced/forced/default, and the current workspace snapshot used the reverse order. [Per-process results and allocations](forced-inline-jit.csv)

| Parser and runtime | Default, µs | Forced, µs | Change |
| --- | ---: | ---: | ---: |
| Historical parser, .NET 10.0.3 | 199.87 | 200.62 | +0.38% |
| Workspace parser, .NET 10.0.15 | 187.39 | 187.41 | +0.01% |

The launch ranges overlap in both comparisons. In separate assembly captures the generated Tier 1 plugin reader had the same size and inline counts under both settings within each revision (7,736 bytes historically and 7,172 bytes for the workspace parser). The historical listings differ in block layout and process addresses. The small timing differences do not establish a JIT regression. The earlier Native AOT probe also showed little benefit from forcing this one inline.

## Training-free reader changes

Two changes apply to the ordinary decoder. A validated-container cache entry records a four-byte tag sampled 64 bytes into its input. A different tag rejects a cache candidate cheaply. A matching tag still needs the complete byte comparison and depth check. An untimed instrumented decode counted **7,522** length- and depth-eligible comparisons with the old lookup, **55** matching tags, and **two** exact hits. The new check avoids 7,467 calls to the full comparison on this fixture. Cache capacity and replacement order are preserved. The string scanner returns the cached mask directly on a hit and reads a fresh 64-byte block from one checked base. In ARM64 Native AOT the four separately indexed vector loads became two adjacent `ldp` vector-pair loads. [Before and after refill assembly](asm/refill.asm)

The following independent comparison uses the newer generic parser entry point, `JsonSkimParser.Deserialize<UpdateCatalog>`. Its baseline and candidate were built from isolated snapshots of the same generic-parser source with only the two runtime-reader files varied. The resulting scanner changes are in [ProjectionReader.Strings.cs](../../../src/JsonSkim/ProjectionReader.Strings.cs) and [ProjectionReader.Skip.cs](../../../src/JsonSkim/ProjectionReader.Skip.cs). Three-launch medians use the same benchmark protocol.

| Generic parser | Before | After | Time reduction |
| --- | ---: | ---: | ---: |
| Native AOT, ordinary publish | 274.6 µs | 251.9 µs | 8.3% |
| Warmed JIT | 211.3 µs | 184.6 µs | 12.7% |
| Native AOT, catalog-trained after the reader changes | — | 214.4 µs | 21.9% vs. original ordinary AOT |

The trained candidate comes within 1.5% of the previous JIT median. On the improved source it still takes **16.2% longer** than the warmed JIT. Without training, AOT improved in absolute time while the matched AOT/JIT gap moved from 30.0% to 36.5% because JIT improved more. Application training is an opt-in publish experiment.

The provided reproduction script was also run end to end on a clean, frozen checkout of the reorganized JsonSkim project (commit `f9357ba`). It measured **251.0 µs** for ordinary Native AOT, **204.0 µs** for catalog-trained AOT, **186.3 µs** for warmed JIT, and **239.6 µs** for unrelated-trained AOT. Catalog training recovered 73% of that run’s AOT/JIT difference, leaving trained AOT 9.5% slower than JIT. The shipping solution built with zero warnings, and all 87 tests passed with hardware intrinsics enabled and disabled. Existing tests exercise matching tags with different or malformed suffixes, nesting limits, and invalid UTF-8. The performance measurements here cover ARM64.

## Cross-checks

The mixed-position RequestKey and the other public fixtures exercised the training-free changes on both runtimes. Numbers are medians in microseconds per entire document or batch.

| Workload | JIT before | JIT after | AOT before | AOT after |
| --- | ---: | ---: | ---: | ---: |
| Best Buy decode | 164.7 | 155.9 | 206.0 | 195.5 |
| Best Buy filter and sort | 163.8 | 159.8 | 206.6 | 198.0 |
| GitHub events | 23.7 | 21.7 | 25.7 | 24.1 |
| Update-center | 211.3 | 184.6 | 274.6 | 251.9 |
| RequestKey decode | 543.4 | 526.4 | 654.3 | 638.3 |
| RequestKey filter and sort | 541.8 | 535.9 | 653.2 | 640.2 |

**Disjoint training and evaluation.** I split the 654 plugins by alternating entries in original order, preserving the original bytes of every retained member. A separate, smaller driver trained on the 327 even entries and timed only the 327 odd entries. Every returned dictionary was verified against a DOM projection. Stock AOT, trained AOT and JIT were rotated across three fresh launches each. After an initial 4,000 calls, 12 additional warmups and eight measured iterations of 1,024 calls were used. The medians of the three launch medians were **136.6, 109.6 and 97.8 µs**, respectively. Training transferred to unseen plugin entries with the same schema. [Held-out results](holdout.csv)

**Profile scope.** On the full catalog in the smaller driver, I kept the IL fixed and republished with profiles filtered by assembly. Median-of-launch-medians in µs were untrained 282.2, reader assembly only 248.7, application assembly only 267.7, both 240.5, full profile including framework methods 233.4. These are independent end-to-end measurements. Code layout and inlining can change across assembly boundaries. [Scope ablation](profile-scope.csv)

## Reproduce the publish experiment

Use an ARM64 Mac, the .NET 10 SDK, jq, and the experimental dotnet-pgo tool. This study used the official dotnet10-transport package `10.0.3-servicing.26075.103` (NuGet package SHA-256 `c5c096e0855acff06f8584daef62f0670440b07cb959ac3e8553841635fca8cb`). The benchmark runner builds two profiles from JIT instrumentation. It then checks the Native AOT compiler response file for the exact `--mibc:` argument before accepting a trained result. BenchmarkDotNet's generated worker project disables ordinary Directory.Build.targets imports. [Training and benchmark runner](../../../tools/benchmarks/UpdateCenterArm64/run.sh) · [Pinned dotnet-pgo package](https://pkgs.dev.azure.com/dnceng/public/_packaging/dotnet10-transport/nuget/v3/flat2/dotnet-pgo/10.0.3-servicing.26075.103/dotnet-pgo.10.0.3-servicing.26075.103.nupkg) · [.NET profile collection and MIBC format](https://github.com/dotnet/runtime/blob/v10.0.3/docs/design/features/dotnet-pgo.md) · [Native AOT compiler input](https://github.com/dotnet/runtime/blob/v10.0.3/src/coreclr/nativeaot/BuildIntegration/Microsoft.NETCore.Native.targets)

```sh
DOTNET_PGO_DLL=/absolute/path/to/dotnet-pgo.dll \
  bash tools/benchmarks/UpdateCenterArm64/run.sh artifacts/update-center-pgo-run
```

For the historical assembly comparison, capture the warmed worker with `DOTNET_JitDisasm=PublicFixtureStudy.SkimContext:__SimdJsonRead6` and `DOTNET_JitStdOutFile` set to an absolute output path. For Native AOT, keep the published benchmark worker and symbols, then disassemble its managed-code section with `xcrun llvm-objdump -d --section=__managedcode --no-show-raw-insn <executable>`. The checked-in listings isolate the plugin reader from those outputs.

For an application publish, train on a representative workload with that application's generated models, and supply the profile to the executable project. Check the compiler's response file and benchmark the published executable. The framework does not need the MIBC at runtime.

```xml
<ItemGroup Condition="'$(PublishAot)' == 'true'">
  <MibcFile Include="$(MSBuildProjectDirectory)/profiles/application.mibc" />
</ItemGroup>
```
