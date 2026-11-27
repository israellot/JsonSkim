"""Preflight each serializer in its own process and time verified cases on a native Linux x64 host."""

import argparse
import json
import math
import os
from pathlib import Path
import platform
import re
import resource
import subprocess
import sys

ROOT = Path(__file__).resolve().parents[2]
PROJECT = ROOT / "benchmarks/IsraelLot.SimdJson.Benchmarks"
DLL = PROJECT / "bin/Release/net10.0/IsraelLot.SimdJson.Benchmarks.dll"


def run(mode, output):
    if platform.system() != "Linux" or platform.machine() != "x86_64":
        raise RuntimeError("This benchmark requires a Linux x86-64 host.")
    resource.setrlimit(resource.RLIMIT_CORE, (0, 0))
    dest = output / mode
    dest.mkdir(parents=True, exist_ok=True)
    env = dict(os.environ, LegacyUtf8Json="true" if mode == "legacy" else "false")
    env.pop("SIMDJSON_VERIFIED_PROJECTION_CASES", None)
    subprocess.run(["dotnet", "build", str(PROJECT), "-c", "Release", "--nologo"], cwd=ROOT, env=env, check=True)
    # Original and fork use the same filename. Confirm the actual benchmark DLL
    # matches the NuGet runtime asset, also when switching builds on one runner.
    package = "Utf8Json/1.3.7" if mode == "legacy" else "ZCS.Utf8Json/1.5.1"
    deps = json.loads(DLL.with_suffix(".deps.json").read_text())
    target = deps["targets"][deps["runtimeTarget"]["name"]][package]
    asset, = target["runtime"]
    packages = Path(env.get("NUGET_PACKAGES", Path.home() / ".nuget/packages"))
    if (packages / package.lower() / asset).read_bytes() != (DLL.parent / "Utf8Json.dll").read_bytes():
        raise RuntimeError(f"Incorrect binary loaded for {package}")

    base = ["dotnet", str(DLL)]
    listing = subprocess.check_output(base + ["--list-library-projection-candidates"], text=True, cwd=ROOT, env=env)
    candidates = listing.splitlines()
    if not candidates or len(candidates) != len(set(candidates)):
        raise RuntimeError("Unexpected benchmark candidate list.")
    probes = []
    accepted = []
    for case in candidates:
        try:
            probe = subprocess.run(base + ["--verify-library-projection", case], env=env, cwd=ROOT,
                                   capture_output=True, text=True, errors="replace", timeout=90)
            passed = probe.returncode == 0 and f"Verified {case}." in probe.stdout.splitlines()
            detail = (probe.stdout + probe.stderr).strip()[:1500]
            probes.append(dict(case=case, passed=passed, exit_code=probe.returncode, detail=detail))
        except subprocess.TimeoutExpired:
            passed = False
            probes.append(dict(case=case, passed=False, exit_code=None, detail="90-second preflight timeout"))
        if passed:
            accepted.append(case)
        else:
            print(f"Excluded {case}: {probes[-1]['detail'][:180]}", flush=True)
    (dest / "preflight.json").write_text(json.dumps(probes, indent=2) + "\n")
    if any(not p["passed"] for p in probes if p["case"].endswith(("/Port", "/SystemTextJson"))):
        raise RuntimeError("A reference or port POCO graph failed verification.")
    if mode == "legacy":
        # No need for an unpaired repeat of a port control.
        accepted = [c for c in accepted if c.rsplit("/", 1)[0] + "/Utf8Json" in accepted]
    if not accepted:
        raise RuntimeError("No verified benchmark cases.")
    (dest / "allowlist.txt").write_text("\n".join(accepted) + "\n")
    env["SIMDJSON_VERIFIED_PROJECTION_CASES"] = ",".join(accepted)
    print(f"Starting {len(accepted)} verified cases for {mode}.", flush=True)
    command = base + ["--filter", "*JsonLibraryProjectionBenchmarks*", "--launchCount", "3", "--warmupCount", "6",
                      "--iterationCount", "10", "--iterationTime", "250", "--exporters", "json", "--artifacts", str(dest)]
    with (dest / "console.log").open("w") as log:
        with subprocess.Popen(command, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, env=env,
                              cwd=ROOT, text=True, errors="replace") as proc:
            for line in proc.stdout:
                log.write(line)
                if line.startswith(("// Benchmark:", "// ** Remained", "Global total time:", "Benchmarks with issues",
                                    "// Build Error", "// BenchmarkDotNet has failed")):
                    print(line.rstrip(), flush=True)
                    log.flush()
            if proc.wait():
                raise RuntimeError(f"BenchmarkDotNet failed in {mode}")
    files = list((dest / "results").glob("*-report-full-compressed.json"))
    if len(files) != 1:
        raise RuntimeError("Missing or ambiguous BenchmarkDotNet results.")
    report = json.loads(files[0].read_text(encoding="utf-8-sig"))
    if report["HostEnvironmentInfo"]["Architecture"].lower() != "x64":
        raise RuntimeError("BenchmarkDotNet did not report a native x64 process.")
    measured = []
    for row in report["Benchmarks"]:
        case = re.search(r'Case: "([^"]+)"', row["FullName"]).group(1)
        stats = row.get("Statistics") or {}
        launches = {i["LaunchIndex"] for i in row.get("Measurements", [])
                    if i["IterationMode"] == "Workload" and i["IterationStage"] == "Actual"}
        if not math.isfinite(stats.get("Median", 0)) or stats.get("Median", 0) <= 0 or len(launches) != 3:
            raise RuntimeError(f"Incomplete timing for {case}")
        measured.append(case)
    if sorted(measured) != sorted(accepted):
        raise RuntimeError("Timed cases differ from verified allowlist.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("mode", choices=("main", "legacy"))
    parser.add_argument("output", type=Path)
    args = parser.parse_args()
    run(args.mode, args.output.resolve())
