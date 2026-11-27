#!/usr/bin/env bash
set -euo pipefail
root=$(cd "$(dirname "$0")/.." && pwd)
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
cd "$root"
dotnet pack src/JsonSkim/JsonSkim.csproj -c Release -o "$work/feed"
cp samples/JsonSkimConsumer/{JsonSkimConsumer.csproj,Program.cs} global.json "$work/"
cd "$work"
export NUGET_PACKAGES="$work/packages"
if command -v cygpath >/dev/null; then
    export NUGET_PACKAGES="$(cygpath -w "$NUGET_PACKAGES")"
fi
dotnet restore --source "$work/feed" -p:NuGetAudit=false
grep -Fq 'name="M:JsonSkim.StreamProjectionReader.ReadPropertyName' "$work"/packages/jsonskim/*/lib/net10.0/JsonSkim.xml
dotnet run --no-restore -c Release
if [[ ${1:-} == --native-aot ]]; then
    # NuGet supplies the SDK's native compiler and platform packs. JsonSkim is already in this isolated cache.
    dotnet publish -c Release -p:PublishAot=true -p:TrimmerSingleWarn=false \
        -p:ILLinkTreatWarningsAsErrors=true -p:IlcTreatWarningsAsErrors=true -o native
    ./native/JsonSkimConsumer
fi
