# ARM64 JIT investigation of UTF-8-to-POCO projection

On the local Apple M3 Max, the most repeatable win was in the number scanner. The production change makes existing nonnegative-index guards visible to the JIT and uses one bounded word load in the digit loop. Canada went from **1.015 ms to 0.936 ms** in the seven-input comparison. A separate four-input run measured **1.015 ms to 0.938 ms**. The string classifier, whitespace outlining, alternative digit test and generated-key changes remain experiments.

## What the processor was asked to do

The old `EndOfDigits` used `BinaryPrimitives.ReadUInt64LittleEndian(bytes[i..])` inside a loop already guarded by `i <= bytes.Length - 8`. In the optimized ARM64 listing, the JIT still rebuilt the slice, reloaded its length, checked the slice bounds, and checked that eight bytes remained. The compiler also reconstructed two 64-bit constants inside that loop using eight `movz`/`movk` instructions. The original source-level load occupied **13 emitted instructions including two branches to throw paths**. [Original numeric assembly](asm/arm64/digits-baseline-fullopts.asm#L158-L186)

All callers enter the loop with `0 <= i <= bytes.Length`. The eight-byte guard proves that `i..i+7` is readable before every unaligned word load. The remainder is checked byte by byte. The revised parser also uses unsigned comparisons at single-byte reads, so one comparison expresses both bounds. The JIT reduced the word-load sequence to these two instructions and moved the constants into the loop preheader. [Implemented parser](../src/ProjectionReader.Skip.cs) · [Exact patch](../tools/benchmarks/JitStudy/patches/range.patch) · [Revised numeric assembly](asm/arm64/digits-range-fullopts.asm)

```asm
mov  w9, w8           ; 32-bit write zero-extends the input offset into x9
ldr  x9, [x0, x9]    ; load the eight bytes guarded at loop entry
```

For a continuing all-digit iteration, the FullOpts backedge went from **29 static instructions to 10**. The enclosing `TrySkipNumericArrays` method went from **1,364 to 964 code bytes**, and its stack frame from **80 to 16 bytes**. The input length, digit tail, JSON syntax and depth checks still execute where needed. Warmed Tier 1 listings also show the simplified load. They were 1,288 and 940 bytes respectively, with different profile metadata as recorded in the listing headers. These counts describe emitted code, not hardware-retired instructions per document. [Baseline Tier 1](asm/arm64/digits-baseline-tier1.asm) · [Revised Tier 1](asm/arm64/digits-range-tier1.asm)

## End-to-end effect of the implemented change

Medians are milliseconds to parse the input and materialize the selected POCO graph. Each pair comes from the same seven-input session. Allocated bytes per operation were identical in every pair.

| Input | Original ms | Revised ms | Lower median time |
| --- | ---: | ---: | ---: |
| Twitter | 0.184 | 0.181 | 1.9% |
| Twitter, compact | 0.124 | 0.119 | 3.9% |
| Twitter, compact with distinct objects | 0.179 | 0.173 | 3.3% |
| CITM catalog | 0.608 | 0.599 | 1.4% |
| CITM, compact | 0.230 | 0.228 | 0.9% |
| Canada coordinates | 1.015 | 0.936 | 7.8% |
| 29.87 MB request batch | 18.452 | 17.856 | 3.2% |

The Canada result was stable across launches and across two benchmark sessions. The smaller effects varied across runs. The large batch improved by 0.5% in the first session, with overlapping launch medians, and 3.2% in the second. Formatted CITM improved by 2.8% and 1.4% respectively. [All 71 ARM64 measurements and per-launch medians](Projection-jit-arm64.csv)

## Other instruction reductions tested

| Experiment | What changed in the ARM64 listing | End-to-end result |
| --- | --- | --- |
| Compute the string-block base once | Four sign extensions and four indexed vector loads became one base calculation and two `ldp` paired loads. | The 29.87 MB batch was 4.9% quicker, while formatted CITM took 2.6% longer. |
| Build the mask before calling UTF-8 validation | On the non-ASCII path the original preserved the high halves of four NEON registers across the validator call, then restored them. Reordering lets only the scalar mask survive the call. With the base-address change, `ReadRawString` shrank from 944 to 788 bytes. | The combination reduced distinct compact Twitter time by 5.2% and batch time by 4.2%, with a 1.2% higher CITM median. The save/restore moves occur on the validation path. |
| Replace character comparisons with a 16-entry NEON lookup | Clamping controls to 31 and using low nibbles to identify the three possible stop bytes reduces the isolated 64-byte classifier from 102 to 69 static instructions, including cold paths. | All four workload medians were slower in the string-scanner session, despite the smaller classifier. |
| Outline whitespace handling | Five copies of the indentation loop disappeared from the generated Twitter-user caller. Its FullOpts body shrank from 2,664 to 1,880 bytes, plus a shared 112-byte helper. The warmed Tier 1 caller shrank from 7,680 to 6,316 bytes. | Compact distinct Twitter was 4.9% quicker, but formatted CITM was 15.8% slower. Moving work into calls changes the cost of common formatted input. |
| Compare short property names to integer immediates | For unescaped `"id"`, a 16-bit load and comparison with `0x6469` dropped the optimized path from ten instructions to six. The full-name and escaped-name rules are preserved. | Compact CITM improved by 4.9%, while formatted CITM slowed by 2.5%. The 29.87 MB batch was essentially flat. |
| Express the digit predicate with ARM logical immediates | XOR with repeated `0x30`, add repeated `0x06`, then mask with repeated `0xf0`. The containing method shrank to 872 bytes and shed its 24 `movz`/`movk` instructions across three loop copies. Its continuing loop uses 11 instructions. | Canada took 0.979 ms against 0.936 ms for the implemented range change. The alternative did well on compact CITM but failed to improve consistently over the simpler change. |

[String scanner before](asm/arm64/string-baseline-fullopts.asm) · [Paired loads and reordered validation](asm/arm64/string-address-lifetime-fullopts.asm) · [Generated caller before](asm/arm64/user-baseline-fullopts.asm) · [Outlined caller](asm/arm64/user-dispatch-fullopts.asm) · [Outlined helper](asm/arm64/whitespace-helper-fullopts.asm) · [Short-key comparison excerpts](asm/arm64/short-key-extract.asm) · [Alternative digit predicate](asm/arm64/digits-alternative-fullopts.asm)

## Method and reproduction

Native Apple M3 Max on AC power, .NET 10.0.3, SDK 10.0.103, BenchmarkDotNet 0.15.8, default tiered JIT for timing. Each case used three process launches, five warmups and eight measured iterations per launch with a 200 ms target. The three separate sessions cover 16 range/whitespace, 20 string-scanner, and 35 numeric/key cases. Compare variants against the baseline **within their own session**. Setup loads one independently compiled variant and verifies the existing projections before timing. Every case returned the same checked result and recorded the same managed allocation as its session baseline. [Driver](../tools/benchmarks/JitStudy/Program.cs) · [Candidate patches](../tools/benchmarks/JitStudy/patches)

The assembly comes directly from `DOTNET_JitDisasm` on the M3. FullOpts listings use `DOTNET_TieredCompilation=0` to isolate the optimized method. Tiered listings warm the real generated reader and retain the JIT's emitted Tier 1/OSR and PGO annotations. Inlining changes between tiers, so static method sizes from different tiers should not be compared as though they were the same loop.

To reproduce the numeric/key session, use a clone containing the [pinned baseline](https://github.com/israellot/simdjson-csharp-benchmarks/tree/679f52ce6b5ac251bacbc6446ff28170b319a5f4) and the files in this workspace.

```sh
python3 tools/reference/verify.py --prepare-only
export JSON_JIT_BUILDS="$(mktemp -d)"
bash tools/benchmarks/JitStudy/prepare-arm64.sh /path/to/baseline-repo "$JSON_JIT_BUILDS" \
  baseline range swar shortkey swar-shortkey
export JSON_JIT_VARIANTS=baseline,range,swar,shortkey,swar-shortkey
export JSON_JIT_DATASETS=twitter,twitter_compact,twitter_compact_distinct,citm_catalog,citm_catalog_compact,canada,request_batch
dotnet run -c Release --project tools/benchmarks/JitStudy -- --filter '*JitProjectionBenchmarks*' \
  --launchCount 3 --warmupCount 5 --iterationCount 8 --iterationTime 200 --exporters json
DOTNET_TieredCompilation=0 DOTNET_JitDisasm='IsraelLot.SimdJson.ProjectionReader:TrySkipNumericArrays' \
  DOTNET_JitStdOutFile="$PWD/numeric-arm64.asm" \
  dotnet tools/benchmarks/JitStudy/bin/Release/net10.0/JitStudy.dll --dump range canada
```

The workspace parser source matches the measured range variant. The Release solution built successfully, the final 91 tests passed with intrinsics enabled and disabled, and all 283 required projection fixtures matched with normal and scalar dispatch. The supplemental native x64 experiment is reported separately. [Native x64 findings](Projection-jit-x64.md)
