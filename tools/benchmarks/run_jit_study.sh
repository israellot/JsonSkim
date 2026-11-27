#!/usr/bin/env bash
set -euo pipefail
study=tools/benchmarks/JitStudy
export JSON_JIT_BUILDS="${JSON_JIT_BUILDS:-$RUNNER_TEMP/projection-variants}"
out="$PWD/artifacts/jit-x64"
driver="$PWD/$study/bin/Release/net10.0/JitStudy.dll"
variants=(baseline masks range dispatch masks-range masks-dispatch range-dispatch all)
case "${1:?specify prepare, disasm or measure}" in
  prepare)
    test "$(uname -m)" = x86_64
    mkdir -p "$out" "$JSON_JIT_BUILDS"
    { uname -a; lscpu; dotnet --info; git rev-parse HEAD; } > "$out/host.txt"
    (perf stat -e instructions:u,cycles:u -- true) > "$out/perf-access.txt" 2>&1 || true
    python3 tools/reference/verify.py --prepare-only
    dotnet build "$study" -c Release --nologo
    for v in "${variants[@]}"; do
        dir="$JSON_JIT_BUILDS/$v"
        mkdir -p "$dir"
        git archive "${JSON_JIT_BASELINE_REF:-HEAD}" | tar -xf - -C "$dir"
        for change in masks range dispatch; do
            if [[ "$v" == all || "-$v-" == *"-$change-"* ]]; then
                git -C "$dir" apply "$PWD/$study/patches/$change.patch"
            fi
        done
        cp "$study/MaskProbe.cs.txt" "$dir/src/StudyMask.cs"
        dotnet build "$dir/benchmarks/IsraelLot.SimdJson.Benchmarks" -c Release --nologo
        if [[ "$v" == baseline || "$v" == all ]]; then
            dotnet test "$dir/tests/IsraelLot.SimdJson.Tests" -c Release --nologo | tee "$out/tests-$v.txt"
        fi
    done
    ;;
  disasm)
    mkdir -p "$out/asm"
    methods='IsraelLot.SimdJson.ProjectionReader:* PocoFastContext:__SimdJsonRead* BatchFastContext:__SimdJsonRead*'
    for v in baseline masks range dispatch all; do
        parser="$JSON_JIT_BUILDS/$v/src/bin/Release/net10.0/IsraelLot.SimdJson.dll"
        for isa in native avx2; do
            flags=()
            if [[ "$isa" == avx2 ]]; then
                flags=(DOTNET_EnableAVX512=0 DOTNET_EnableAVX512v2=0 DOTNET_EnableAVX512v3=0
                       DOTNET_EnableAVX10v1=0 DOTNET_EnableAVX10v2=0)
            fi
            env "${flags[@]}" DOTNET_TieredCompilation=0 DOTNET_JitDisasm='IsraelLot.SimdJson.ProjectionReader:StudyMask' \
                DOTNET_JitStdOutFile="$out/asm/$v-mask-$isa.asm" dotnet "$driver" --check-mask "$parser" \
                | tee "$out/$v-mask-$isa.txt"
            if [[ "$isa" == avx2 ]]; then grep -q 'AVX2=True, AVX512BW=False' "$out/$v-mask-$isa.txt"; fi
        done
        for ds in twitter_compact_distinct canada request_batch; do
            DOTNET_JitDisasm="$methods" DOTNET_JitStdOutFile="$out/asm/$v-$ds-tiered.asm" dotnet "$driver" --dump "$v" "$ds"
        done
        DOTNET_TieredCompilation=0 DOTNET_JitDisasm="$methods" DOTNET_JitStdOutFile="$out/asm/$v-twitter-fullopts.asm" \
            dotnet "$driver" --dump "$v" twitter_compact_distinct
        grep -q '(Tier1' "$out/asm/$v-twitter_compact_distinct-tiered.asm"
    done
    ;;
  measure)
    export JSON_JIT_VARIANTS=$(IFS=,; echo "${variants[*]}")
    export JSON_JIT_DATASETS=twitter,twitter_compact,twitter_compact_distinct,citm_catalog,citm_catalog_compact,canada,request_batch
    dotnet "$driver" --filter '*JitProjectionBenchmarks*' --launchCount 3 --warmupCount 5 --iterationCount 8 \
      --iterationTime 200 --exporters json --artifacts "$out/benchmarks" > "$out/timing.log" 2>&1
    tail -16 "$out/timing.log"
    jq -e '.Benchmarks | length == 56 and all(.[]; .Statistics.Median > 0 and (.Measurements |
        [.[] | select(.IterationMode == "Workload" and .IterationStage == "Actual") | .LaunchIndex] | unique | length == 3))' \
        "$out"/benchmarks/results/*full-compressed.json
    ;;
esac
