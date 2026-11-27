#!/usr/bin/env bash
# Benchmark a real package reference. The capture target only copies the ILCompiler response.
set -euo pipefail
root=$(cd -P "$(dirname "$0")/../../.." && pwd)
sdk=$(cd "$root" && dotnet --version)
compiler=$(cd "$root" && dotnet msbuild benchmarks/PublicFixtures/PublicFixtures.csproj -getProperty:BundledNETCoreAppPackageVersion)
package=${1:?Supply the nupkg to test}
dest=${2:?Supply a fresh output directory}
mkdir -p "$(dirname "$dest")"
mkdir "$dest"
dest=$(cd -P "$dest" && pwd)
work=$(mktemp -d)
work=$(cd -P "$work" && pwd)
trap 'rm -rf "$work"' EXIT
mkdir -p "$work/feed" "$work/benchmarks"
cp "$package" "$work/feed/"
pkg="$work/feed/$(basename "$package")"
version=$(unzip -p "$pkg" '*.nuspec' | sed -n 's/.*<version>\([^<]*\)<\/version>.*/\1/p')
test -n "$version"
shasum -a 256 "$pkg" > "$dest/package.sha256"
unzip -p "$pkg" buildTransitive/net10.0/JsonSkim.mibc | shasum -a 256 > "$dest/profile.sha256"
export NUGET_PACKAGES="$work/cache"
export JSONSKIM_FIXTURE_DIR="${JSONSKIM_FIXTURE_DIR:-$root/artifacts/public-fixtures/input}"
cp "$root/Directory.Build.props" "$work/"
printf '{"sdk":{"version":"%s","rollForward":"disable"}}\n' "$sdk" > "$work/global.json"
cat > "$work/NuGet.Config" <<'XML'
<configuration>
  <packageSources>
    <clear />
    <add key="experiment" value="feed" />
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="experiment"><package pattern="JsonSkim" /></packageSource>
    <packageSource key="nuget.org"><package pattern="*" /></packageSource>
  </packageSourceMapping>
</configuration>
XML
for suite in PublicFixtures RequestKey; do
    mkdir "$work/benchmarks/$suite"
    cp "$root/benchmarks/$suite/"*.cs "$work/benchmarks/$suite/"
    # Preserve the fixture's own metadata, model code and BDN version. Replace both
    # project references with one package reference (the package supplies the generator).
    awk -v ver="$version" '
        /<ProjectReference Include=".*\/JsonSkim\/JsonSkim.csproj"/ {
            print "    <PackageReference Include=\"JsonSkim\" Version=\"[" ver "]\" />"; next
        }
        /<ProjectReference Include=".*\/JsonSkim[.]Generator[.]csproj"/ { next }
        {print}
    ' "$root/benchmarks/$suite/$suite.csproj" > "$work/benchmarks/$suite/$suite.csproj"
done
cd "$work"
test "$(dotnet --version)" = "$sdk"
dotnet --info > "$dest/toolchain.txt"
dotnet run -c Release --project benchmarks/PublicFixtures -- --prepare
for suite in PublicFixtures RequestKey; do dotnet run -c Release --project "benchmarks/$suite" -- --verify; done
cache="$NUGET_PACKAGES/jsonskim/$version"
cmp "$pkg" "$cache/jsonskim.$version.nupkg"
profile="$cache/buildTransitive/net10.0/JsonSkim.mibc"
unzip -p "$pkg" buildTransitive/net10.0/JsonSkim.mibc | cmp - "$profile"
case "$(uname -m)" in
    arm64|aarch64) arch=Arm64; order=(off on on off) ;;
    x86_64) arch=X64; order=(on off off on) ;;
    *) echo "Native ARM64 or x64 required" >&2; exit 1 ;;
esac
for i in 0 1 2 3; do
    mode=${order[$i]}
    unset JsonSkimUsePgoProfile
    if [[ $mode == off ]]; then export JsonSkimUsePgoProfile=false; fi
    for suite in PublicFixtures RequestKey; do
        dir="$dest/$((i+1))-$mode/$suite"
        mkdir -p "$dir"
        export CustomAfterMicrosoftCommonTargets="$root/tools/benchmarks/LibraryPgo/Capture.targets"
        export JsonSkimStudyOutput="$dir"
        dotnet run --no-build -c Release --project "benchmarks/$suite" -- \
            --filter '*.JsonSkim*' --runtimes nativeaot10.0 --ilCompilerVersion "$compiler" --buildTimeout 600 \
            --invocationCount 1024 --launchCount 3 --warmupCount 12 --iterationCount 8 \
            --exporters json --artifacts "$dir" > "$dir/console.log" 2>&1
        rsp=("$dir"/*.rsp)
        test "${#rsp[@]}" = 1 && test -f "${rsp[0]}"
        matches=$(grep -Fxc -- "--mibc:$profile" "${rsp[0]}" || true)
        case "$mode:$matches" in on:1|off:0) ;; *) echo "Unexpected package profile count: $mode $matches" >&2; exit 1 ;; esac
        grep -i -- '^--mibc:' "${rsp[0]}" > "$dir/compiler-profiles.txt" || true
        expected=4
        if [[ $suite == RequestKey ]]; then expected=2; fi
        test "$(grep -c "^// Runtime=.NET $compiler, $arch NativeAOT" "$dir/console.log")" -eq "$((expected * 3))"
        jq -se --argjson n "$expected" --arg arch "$arch" '
          def stage($s; $n):
            [.Measurements[] | select(.IterationMode=="Workload" and .IterationStage==$s)] | group_by(.LaunchIndex)
            | length==3 and all(.[]; length==$n and all(.[]; .Operations==1024));
          all(.[]; .HostEnvironmentInfo.Architecture==$arch) and
          ([.[].Benchmarks[]] | length==$n and all(.[]; .Method=="JsonSkim" and .Statistics.Median>0 and stage("Warmup";12) and stage("Actual";8)))
        ' "$dir"/results/*full-compressed.json >/dev/null
        echo "$arch round $((i+1)) $mode $suite: $expected cases verified"
    done
done
