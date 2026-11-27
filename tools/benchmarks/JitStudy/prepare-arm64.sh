#!/usr/bin/env bash
# Build isolated readers for --dump and for BenchmarkDotNet's Variant parameter.
set -euo pipefail
if (( $# < 3 )); then
    echo "Usage: $0 PATH_TO_BASELINE_GIT_REPOSITORY EMPTY_BUILDS_DIRECTORY VARIANT [VARIANT ...]" >&2
    exit 2
fi
repo=$(cd "$1" && pwd)
mkdir -p "$2"
builds=$(cd "$2" && pwd)
patches=$(cd "$(dirname "$0")/patches" && pwd)
shift 2
ref=679f52ce6b5ac251bacbc6446ff28170b319a5f4
for variant do
    case "$variant" in
        baseline) changes=() ;;
        range|dispatch) changes=("$variant") ;;
        range-dispatch) changes=(range dispatch) ;;
        swar-shortkey) changes=(arm-swar arm-shortkey) ;;
        swar|shortkey|address|lifetime|address-lifetime|tbl16) changes=("arm-$variant") ;;
        *) echo "Unknown variant: $variant" >&2; exit 2 ;;
    esac
    dir="$builds/$variant"
    mkdir "$dir"
    git -C "$repo" archive "$ref" | tar -xf - -C "$dir"
    for change in ${changes[@]+"${changes[@]}"}; do
        git -C "$dir" apply "$patches/$change.patch"
    done
    dotnet build "$dir/benchmarks/IsraelLot.SimdJson.Benchmarks" -c Release --nologo
done
