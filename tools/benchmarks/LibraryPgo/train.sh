#!/usr/bin/env bash
# Build the reader-library MIBC on the maintainer's machine; consumers only need the package.
set -euo pipefail
cd -P "$(dirname "$0")/../../.."
dest=${1:?Supply a fresh training output directory}
pgo=${DOTNET_PGO_DLL:?Set DOTNET_PGO_DLL to the .NET 10 dotnet-pgo.dll}
mix=${2:-four-fixtures}
test -f "$pgo"
mkdir -p "$(dirname "$dest")"
mkdir "$dest"
dest=$(cd -P "$dest" && pwd)
dotnet --info > "$dest/training-toolchain.txt"
export JSONSLIM_FIXTURE_DIR="${JSONSLIM_FIXTURE_DIR:-$PWD/artifacts/public-fixtures/input}"
dotnet run -c Release --project benchmarks/PublicFixtures -- --prepare
trainer=tools/benchmarks/LibraryPgo
dotnet build -c Release "$trainer/Trainer.csproj"
env DOTNET_TieredPGO=1 DOTNET_TC_QuickJitForLoops=1 DOTNET_TC_CallCountThreshold=10000 DOTNET_ReadyToRun=0 \
    DOTNET_EnableEventPipe=1 DOTNET_EventPipeConfig='Microsoft-Windows-DotNETRuntime:1E000080018:5' \
    DOTNET_EventPipeOutputPath="$dest/training.nettrace" \
    dotnet "$trainer/bin/Release/net10.0/Trainer.dll" "$mix"
dotnet "$pgo" create-mibc -t "$dest/training.nettrace" -o "$dest/full.mibc"
dotnet "$pgo" merge -i "$dest/full.mibc" --include-reference JsonSlim --compressed -o "$dest/JsonSlim.mibc"
dotnet "$pgo" dump -i "$dest/JsonSlim.mibc" -o "$dest/methods.json"
jq -e '(.Methods|length>0) and all(.Methods[];.Method|startswith("[JsonSlim]"))
    and any(.Methods[];.InstrumentationData|length>0)' "$dest/methods.json" >/dev/null
dotnet "$trainer/bin/Release/net10.0/Trainer.dll" --check-references "$dest/JsonSlim.mibc"
shasum -a 256 "$dest/JsonSlim.mibc"
