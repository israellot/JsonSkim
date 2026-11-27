#!/usr/bin/env bash
set -euo pipefail
root=$(cd "$(dirname "$0")/.." && pwd)
cd "$root"
feed="$root/artifacts/packages"
mkdir -p "$feed"
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
dotnet pack src/IsraelLot.SimdJson.csproj -c Release -o "$feed"
cp samples/ReadOrders/Program.cs samples/ReadOrders/ReadOrders.csproj "$work/"
cp Directory.Build.props "$work/"
# Resolve only the locally produced nupkg, even when the caller has a populated NuGet cache.
export NUGET_PACKAGES="$work/packages"
if command -v cygpath >/dev/null; then
    export NUGET_PACKAGES="$(cygpath -w "$NUGET_PACKAGES")"
fi
cd "$work"
framework=${1:-net10.0}
# Use each target's own SDK and its installed reference packs for this offline restore.
printf '{"sdk":{"version":"%s.100","rollForward":"latestFeature"}}\n' "${framework#net}" > global.json
dotnet restore "$work/ReadOrders.csproj" --source "$feed" -p:ConsumerFramework="$framework" -p:NuGetAudit=false
dotnet build "$work/ReadOrders.csproj" -c Release --no-restore -p:ConsumerFramework="$framework"
output=$(dotnet "$work/bin/Release/$framework/ReadOrders.dll")
output=${output//$'\r'/}
if [[ "$output" != $'42\n93' ]]; then
    echo "Unexpected sample output: $output" >&2
    exit 1
fi
echo "Local NuGet consumer passed ($framework)."
