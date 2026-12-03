#!/usr/bin/env bash
set -euo pipefail
root=$(cd "$(dirname "$0")/.." && pwd)
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
cd "$root"
dotnet pack src/JsonSlim/JsonSlim.csproj -c Release "-p:WarningsAsErrors=NU1903%3BNU1904" -o "$work/feed"
dotnet run --file tools/VerifyPackage.cs -- "$work/feed"
cp samples/JsonSlimConsumer/{JsonSlimConsumer.csproj,Program.cs} global.json "$work/"
cd "$work"
export NUGET_PACKAGES="$work/packages"
if command -v cygpath >/dev/null; then
    export NUGET_PACKAGES="$(cygpath -w "$NUGET_PACKAGES")"
fi
dotnet restore --source "$work/feed" -p:NuGetAudit=false
grep -Fq 'name="M:JsonSlim.JsonSlimStreamReader.ReadPropertyName' "$work"/packages/jsonslim/*/lib/net10.0/JsonSlim.xml
dotnet run --no-restore -c Release
if [[ ${1:-} == --native-aot ]]; then
    # NuGet supplies the SDK's native compiler and platform packs. JsonSlim is already in this isolated cache.
    dotnet publish -c Release -p:PublishAot=true -p:TrimmerSingleWarn=false \
        "-p:WarningsAsErrors=NU1903%3BNU1904" -p:ILLinkTreatWarningsAsErrors=true -p:IlcTreatWarningsAsErrors=true -o native
    ./native/JsonSlimConsumer
fi
