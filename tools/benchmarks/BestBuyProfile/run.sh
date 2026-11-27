#!/usr/bin/env bash
# Collect timings without instrumentation, then trace separate benchmark workers.
set -euo pipefail
cd "$(dirname "$0")/../../.."
dest=${1:?Supply a fresh profile output directory}
mkdir -p "$dest"
dest=$(cd "$dest" && pwd)
export JSONSKIM_FIXTURE_DIR="$PWD/artifacts/public-fixtures/input"
{ uname -a; lscpu; dotnet --info; grep Cpus_allowed_list /proc/self/status; cat /proc/self/cgroup; } > "$dest/host.txt"
snapshot() {
    for file in /sys/fs/cgroup/cpu.max /sys/fs/cgroup/cpu.stat /sys/fs/cgroup/cpu/cpu.stat /proc/pressure/cpu; do
        if [[ -r $file ]]; then echo "$file"; cat "$file"; fi
    done
    head -1 /proc/stat
}
dotnet run -c Release --project benchmarks/PublicFixtures -- --prepare
dotnet run --no-build -c Release --project benchmarks/PublicFixtures -- --verify
app=benchmarks/PublicFixtures/bin/Release/net10.0/PublicFixtures.dll
run() {
    local name=$1 warm=$2 iters=$3 launches=$4
    shift 4
    local dir="$dest/$name"
    mkdir "$dir"
    snapshot > "$dir/host-before.txt"
    dotnet "$app" --filter '*BestBuyBenchmarks.JsonSkim*FilterAndSort*' '*BestBuyBenchmarks.Utf8Reader*FilterAndSort*' \
        --iterationTime 150 --warmupCount "$warm" --iterationCount "$iters" --launchCount "$launches" \
        --exporters json --artifacts "$dir" "$@" > "$dir/console.log" 2>&1
    snapshot > "$dir/host-after.txt"
    jq -e --argjson n "$launches" '.HostEnvironmentInfo.Architecture=="X64" and (.Benchmarks|length)==2 and
      all(.Benchmarks[]; .Parameters=="Task=FilterAndSort" and .Statistics.Median>0 and
      ([.Measurements[]|select(.IterationMode=="Workload" and .IterationStage=="Actual")|.LaunchIndex]|unique|length)==$n)' \
      "$dir"/results/*full-compressed.json >/dev/null
    echo "$name finished"
}

run original 5 8 4
run short 5 8 5 --invocationCount 48
run tier-off 5 8 5 --invocationCount 48 --envVars DOTNET_TieredCompilation:0
run pgo-off 5 8 5 --invocationCount 48 --envVars DOTNET_TieredPGO:0
run long-warm 256 8 4 --invocationCount 48
run steady 12 8 4 --invocationCount 1024
# Only the benchmark workers enable tracing. Each file contains BDN iteration markers,
# runtime method versions and the managed sample profiler on the same clock.
export DOTNET_EventPipeOutputPath="$dest/trace/worker-{pid}.nettrace"
export DOTNET_EventPipeConfig='BenchmarkDotNet.EngineEventSource:FFFFFFFFFFFFFFFF:5,Microsoft-Windows-DotNETRuntime:20019:5,Microsoft-DotNETCore-SampleProfiler:0:5'
run trace 5 60 2 --invocationCount 48 --envVars DOTNET_EnableEventPipe:1
test "$(find "$dest/trace" -name '*.nettrace' | wc -l)" -eq 4
