#!/usr/bin/env bash
# DOTNET_PGO_DLL points to the extracted .NET 10 dotnet-pgo tool.
set -euo pipefail
cd -P "$(dirname "$0")/../../.."
dest=${1:?Supply a fresh output directory}
pgo=${DOTNET_PGO_DLL:?Supply the absolute path to dotnet-pgo.dll}
test "$(uname -m)" = arm64
test -f "$pgo"
mkdir -p "$(dirname "$dest")"
mkdir "$dest"
dest=$(cd -P "$dest" && pwd -P)
study="$PWD/tools/benchmarks/UpdateCenterArm64"
export JSONSLIM_FIXTURE_DIR="${JSONSLIM_FIXTURE_DIR:-$PWD/artifacts/public-fixtures/input}"
dotnet run -c Release --project benchmarks/PublicFixtures -- --prepare
dotnet build -c Release "$study/Train.csproj"
for corpus in catalog unrelated; do
    env DOTNET_TieredPGO=1 DOTNET_TC_QuickJitForLoops=1 DOTNET_TC_CallCountThreshold=10000 DOTNET_ReadyToRun=0 \
        DOTNET_EnableEventPipe=1 DOTNET_EventPipeConfig='Microsoft-Windows-DotNETRuntime:1E000080018:5' \
        DOTNET_EventPipeOutputPath="$dest/$corpus.nettrace" \
        dotnet "$study/bin/Release/net10.0/Train.dll" "$corpus"
    dotnet "$pgo" create-mibc -t "$dest/$corpus.nettrace" -o "$dest/$corpus.mibc"
done

for mode in aot catalog jit unrelated; do
    dir="$dest/$mode"
    mkdir "$dir"
    (
        unset JSONSLIM_STUDY_MIBC
        args=(--runtimes nativeaot10.0 --ilCompilerVersion 10.0.3 --buildTimeout 600)
        case "$mode" in
            jit) args=(--envVars DOTNET_TieredCompilation:1 DOTNET_TieredPGO:1) ;;
            catalog|unrelated)
                export JSONSLIM_STUDY_MIBC="$dest/$mode.mibc" JSONSLIM_STUDY_OUT="$dir"
                # BenchmarkDotNet's generated AOT project disables Directory.Build.targets.
                export CustomAfterMicrosoftCommonTargets="$study/Profile.targets" ;;
        esac
        dotnet run --no-build -c Release --project benchmarks/PublicFixtures -- \
            --filter '*UpdateCenterBenchmarks.JsonSlim*' --invocationCount 1024 --launchCount 3 \
            --warmupCount 12 --iterationCount 8 "${args[@]}" --exporters json --artifacts "$dir" > "$dir/console.log" 2>&1
        if [[ -n ${JSONSLIM_STUDY_MIBC:-} ]]; then
            grep -Fxq -- "--mibc:$JSONSLIM_STUDY_MIBC" "$dir"/*.rsp
        fi
        worker=NativeAOT
        if [[ $mode == jit ]]; then worker=RyuJIT; fi
        test "$(grep -c "^// Runtime=.*Arm64 $worker" "$dir/console.log")" -eq 3
        jq -e '
            def stage($name; $n):
                [.Measurements[] | select(.IterationMode=="Workload" and .IterationStage==$name)]
                | group_by(.LaunchIndex)
                | length==3 and all(.[]; length==$n and all(.[]; .Operations==1024));
            .Benchmarks | length==1 and all(.[];
                .Statistics.Median>0 and stage("Warmup";12) and stage("Actual";8))
        ' "$dir"/results/*full-compressed.json >/dev/null
    )
done
