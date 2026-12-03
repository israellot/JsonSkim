#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
output=${1:?Supply a fresh results directory}
runtime=${2:-jit}
case "$runtime" in
  jit) runtime_args=(--envVars DOTNET_TieredCompilation:1 DOTNET_TieredPGO:1) ;;
  nativeaot)
    compiler=$(dotnet msbuild src/JsonSlim/JsonSlim.csproj -getProperty:BundledNETCoreAppPackageVersion)
    runtime_args=(--runtimes nativeaot10.0 --ilCompilerVersion "$compiler" --buildTimeout 600)
    ;;
  *) echo "Specify jit or nativeaot as the second argument" >&2; exit 1 ;;
esac
mkdir -p "$output"
output=$(cd "$output" && pwd)
export JSONSLIM_FIXTURE_DIR="${JSONSLIM_FIXTURE_DIR:-$PWD/artifacts/public-fixtures/input}"
case "$(uname -m)" in
  arm64|aarch64) architecture=Arm64 ;;
  x86_64) architecture=X64 ;;
  *) echo "Unsupported host architecture" >&2; exit 1 ;;
esac

dotnet run -c Release --project benchmarks/PublicFixtures -- --prepare
for project in PublicFixtures RequestKey; do
  destination="$output/$project"
  dotnet run -c Release --project "benchmarks/$project" -- --verify
  mkdir "$destination"
  dotnet run -c Release --no-build --project "benchmarks/$project" -- \
    --filter '*' --invocationCount 1024 --launchCount 3 --warmupCount 12 --iterationCount 8 \
    "${runtime_args[@]}" \
    --exporters json --artifacts "$destination" > "$destination/console.log" 2>&1

  expected=12
  if [[ $project == RequestKey ]]; then expected=10; fi
  jq -se --arg arch "$architecture" --argjson expected "$expected" '
    def complete_stage($stage; $count):
      [.Measurements[] | select(.IterationMode == "Workload" and .IterationStage == $stage)]
      | group_by(.LaunchIndex)
      | map(select(length == $count and all(.[]; .Operations == 1024)) | .[0].LaunchIndex) == [1,2,3];
    all(.[]; .HostEnvironmentInfo.Architecture == $arch) and
    ([.[].Benchmarks[].FullName] | unique | length == $expected) and
    ([.[].Benchmarks[]] | length == $expected and all(.[];
      .Statistics.Median > 0 and (.Memory.BytesAllocatedPerOperation | type == "number") and
      complete_stage("Warmup"; 12) and complete_stage("Actual"; 8)))
  ' "$destination"/results/*-report-full-compressed.json > /dev/null
  if [[ $runtime == nativeaot ]]; then
    # HostEnvironmentInfo describes the JIT coordinator. Inspect every measured worker.
    awk -v count="$((expected * 3))" -v arch="$architecture" '
      /^\/\/ Runtime=/ { total++; if (tolower($0) ~ /nativeaot/ && index(tolower($0), tolower(arch))) native++ }
      END { exit !(total == count && native == count) }
    ' "$destination/console.log"
  fi
  echo "$project: $expected verified $runtime timings on $architecture."
done
