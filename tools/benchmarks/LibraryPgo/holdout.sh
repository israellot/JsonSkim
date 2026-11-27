#!/usr/bin/env bash
set -euo pipefail
root=$(cd -P "$(dirname "$0")/../../.." && pwd)
sdk=$(cd "$root" && dotnet --version)
pkg=${1:?Supply the packaged profile}
dest=${2:?Supply a fresh result directory}
mkdir -p "$(dirname "$dest")"
mkdir "$dest"
dest=$(cd -P "$dest" && pwd)
work=$(mktemp -d)
work=$(cd -P "$work" && pwd)
trap 'rm -rf "$work"' EXIT
mkdir "$work/feed"
cp "$pkg" "$work/feed/"
pkg="$work/feed/$(basename "$pkg")"
shasum -a 256 "$pkg" > "$dest/package.sha256"
export StudyPackageVersion
StudyPackageVersion=$(unzip -p "$pkg" '*.nuspec' | sed -n 's/.*<version>\([^<]*\)<\/version>.*/\1/p')
test -n "$StudyPackageVersion"
export NUGET_PACKAGES="$work/packages"
cp "$root/Directory.Build.props" "$root/tools/benchmarks/LibraryPgo/Holdout/"{Holdout.csproj,Program.cs} "$work/"
cd "$work"
printf '{"sdk":{"version":"%s","rollForward":"disable"}}\n' "$sdk" > global.json
dotnet --info > "$dest/toolchain.txt"
cat > NuGet.Config <<'XML'
<configuration><packageSources><clear/><add key="local" value="feed"/><add key="public" value="https://api.nuget.org/v3/index.json"/></packageSources><packageSourceMapping><packageSource key="local"><package pattern="JsonSkim"/></packageSource><packageSource key="public"><package pattern="*"/></packageSource></packageSourceMapping></configuration>
XML
for f in canada twitter; do
    curl --retry 3 -fsSL "https://raw.githubusercontent.com/simdjson/simdjson-data/351949906abde446f0314bf79606fb5d884f5be7/jsonexamples/$f.json" -o "$f.json"
done
case "$(uname -m)" in
    arm64|aarch64) order=(off on on off) ;;
    x86_64) order=(on off off on) ;;
    *) exit 1 ;;
esac
# Use the same two native binaries across the counterbalanced launches.
for mode in off on; do
    unset JsonSkimUsePgoProfile
    if [[ $mode == off ]]; then export JsonSkimUsePgoProfile=false; fi
    dir="$dest/$mode"
    mkdir "$dir"
    dotnet publish -c Release -p:ArtifactsPath="$work/build-$mode" -o "$work/native-$mode" -p:NuGetAudit=false > "$dir/publish.log" 2>&1
    rsp=$(find "$work/build-$mode" -name '*.ilc.rsp' | head -1)
    cp "$rsp" "$dir/compiler.rsp"
    grep -i -- '^--mibc:' "$rsp" > "$dir/compiler-profiles.txt" || true
    matches=$(grep -Fxc -- "--mibc:$NUGET_PACKAGES/jsonskim/$StudyPackageVersion/buildTransitive/net10.0/JsonSkim.mibc" "$rsp" || true)
    case "$mode:$matches" in on:1|off:0) ;; *) exit 1 ;; esac
done
for i in 0 1 2 3; do
    mode=${order[$i]}
    for fixture in canada twitter; do
        for launch in 1 2 3; do
            file="$dest/$mode/$((i+1))-$fixture-$launch.csv"
            "$work/native-$mode/Holdout" "$fixture.json" > "$file"
            test "$(wc -l < "$file")" -eq 8
        done
    done
    echo "Held-out projections round $((i+1)) $mode verified."
done
