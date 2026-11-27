"""Summarize BenchmarkDotNet library-projection exports from one machine."""
import argparse
import csv
import json
import math
import re
import statistics
import sys
import xml.etree.ElementTree as ET
from collections import defaultdict
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
INPUTS = {
    "twitter": ("Twitter", 631_515),
    "twitter_compact": ("Twitter compact", 466_906),
    "twitter_compact_distinct": ("Twitter distinct", 492_340),
    "citm_catalog": ("CITM", 1_727_204),
    "citm_catalog_compact": ("CITM compact", 500_299),
    "canada": ("Canada", 2_251_051),
    "request_batch": ("29.87 MB batch", 29_871_950),
}
# Labels intentionally match the historical Arm64 CSV for comparison by case.
LIBRARIES = {
    "Port": ("Our generated port", None),
    "SystemTextJson": ("System.Text.Json (source gen)", None),
    "SpanJson": ("SpanJson", "SpanJson"),
    "Utf8Json": ("Utf8Json (original)", "Utf8Json"),
    "ZCS.Utf8Json": ("ZCS.Utf8Json (fork)", "ZCS.Utf8Json"),
    "Swifter.Json": ("Swifter.Json (default)", "Swifter.Json"),
    "SwifterFast": ("Swifter.Json (fast mode)", "Swifter.Json"),
    "NetJSON": ("NetJSON", "NetJSON"),
    "GenJson": ("GenJson", "GenJson"),
    "GenJsonMinify": ("GenJson + timed minification", "GenJson"),
    "JsonSrcGen": ("JsonSrcGen", "JsonSrcGen"),
    "NoJsonSchema": ("NoJsonSchema", "NoJsonSchema.SourceGenerator"),
}


def package_versions():
    versions = {}
    for project in (ROOT / "benchmarks").glob("*/*.csproj"):
        for node in ET.parse(project).iter("PackageReference"):
            versions[node.attrib["Include"]] = node.attrib["Version"]
    versions["Port"] = ET.parse(ROOT / "src/IsraelLot.SimdJson.csproj").findtext(".//Version") + " (project reference)"
    return versions


def read_reports(specs, versions, architecture):
    rows, failures, exclusions, hosts, seen = [], [], [], [], set()
    for spec in specs:
        run, sep, name = spec.partition("=")
        if not sep or not run:
            raise ValueError(f"Expected RUN=PATH, got {spec}")
        path = Path(name)
        report = json.loads(path.read_text(encoding="utf-8-sig"))
        host = report["HostEnvironmentInfo"]
        if architecture and host["Architecture"].casefold() != architecture.casefold():
            raise ValueError(f"{name}: expected {architecture}, saw {host['Architecture']}")
        hosts.append(host)
        measured = []
        for case in report["Benchmarks"]:
            match = re.fullmatch(r'JsonLibraryProjectionBenchmarks\.Deserialize\(Case: "([^"/]+)/([^"/]+)"\)', case["FullName"])
            if not match:
                raise ValueError(f"Unexpected benchmark: {case['FullName']}")
            dataset, key = match.groups()
            identity = run, dataset, key
            if identity in seen:
                raise ValueError(f"Repeated result: {identity}")
            seen.add(identity)
            stats = case.get("Statistics") or {}
            timings = defaultdict(list)
            for m in case.get("Measurements") or []:
                if m["IterationMode"] == "Workload" and m["IterationStage"] == "Actual":
                    if m["Operations"] > 0:
                        timings[m["LaunchIndex"]].append(m["Nanoseconds"] / m["Operations"])
            expected = re.search(r'LaunchCount=(\d+)', case["DisplayInfo"])
            indices = sorted(timings)
            allocated = (case.get("Memory") or {}).get("BytesAllocatedPerOperation")
            if (not math.isfinite(stats.get("Median") or 0) or (stats.get("Median") or 0) <= 0 or allocated is None
                    or not indices or (expected and indices != list(range(1, int(expected[1]) + 1)))):
                failures.append(f"{run} {dataset}/{key} has no complete timing, allocation and launch data.")
                continue
            library, package = LIBRARIES[key]
            version = (host["RuntimeVersion"].split()[1] + " (framework)" if key == "SystemTextJson"
                       else versions[package or key])
            rows.append(dict(run=run, input=dataset, input_bytes=INPUTS[dataset][1],
                             implementation=library, version=version, median_ns=stats["Median"],
                             mean_ns=stats["Mean"], stdev_ns=stats["StandardDeviation"],
                             allocated_bytes_per_op=allocated,
                             **{f"launch_{i}_median_ns": statistics.median(timings[i]) for i in indices}))
            measured.append(f"{dataset}/{key}")
        # The native Actions job saves these beside its results directory. Older local
        # reports have only the BDN JSON and can still be summarized.
        allowlist = path.parent.parent / "allowlist.txt"
        if allowlist.exists():
            expected = allowlist.read_text().splitlines()
            if sorted(measured) != sorted(expected):
                missing = sorted(set(expected) - set(measured))
                extra = sorted(set(measured) - set(expected))
                failures.append(f"{run} differs from the verified allowlist (missing {missing}, extra {extra}).")
        preflight = path.parent.parent / "preflight.json"
        if preflight.exists():
            for probe in json.loads(preflight.read_text()):
                if not probe["passed"]:
                    detail = probe.get("detail", "")
                    error = next((line for line in detail.splitlines() if "exception" in line.lower()
                                  or "stack overflow" in line.lower()), None)
                    exclusions.append((run, probe["case"], probe["exit_code"], error or detail.split("\n")[0]))
    if not rows:
        raise ValueError("No complete benchmarks")
    return rows, failures, exclusions, hosts


def port_lookup(rows):
    return {(r["run"], r["input"]): r for r in rows if r["implementation"] == LIBRARIES["Port"][0]}


def primary_map(rows):
    # Supplemental sessions may repeat the port but should never overwrite a main result.
    result = {}
    for r in sorted(rows, key=lambda row: row["run"] != "main"):
        result.setdefault((r["input"], r["implementation"]), r)
    return result


def write_csv(path, rows, reference):
    ports = port_lookup(rows)
    by_run = {(r["run"], r["input"], r["implementation"]): r for r in reference}
    by_case = primary_map(reference)
    for r in rows:
        port = ports.get((r["run"], r["input"]))
        r["port_speedup_vs_implementation"] = r["median_ns"] / port["median_ns"] if port else ""
        if reference:
            case = r["input"], r["implementation"]
            arm = by_run.get((r["run"], *case)) or by_case.get(case)
            r["arm64_median_ns"] = float(arm["median_ns"]) if arm else ""
            r["native_divided_by_arm64_median"] = r["median_ns"] / float(arm["median_ns"]) if arm else ""
    columns = list(dict.fromkeys(key for row in rows for key in row))
    with path.open("w", newline="") as dest:
        writer = csv.DictWriter(dest, fieldnames=columns, quoting=csv.QUOTE_ALL)
        writer.writeheader()
        for r in rows:
            writer.writerow({k: f"{v:.6f}" if isinstance(v, float) else v for k, v in r.items()})


def write_summary(path, rows, failures, exclusions, hosts):
    table = primary_map(rows)
    ports = port_lookup(rows)
    identities = {tuple(h[k] for k in ("ProcessorName", "Architecture", "OsVersion", "RuntimeVersion", "DotNetCliVersion"))
                  for h in hosts}
    lines = ["# POCO projection results", ""]
    for cpu, arch, os, runtime, sdk in sorted(identities):
        lines.append(f"Measured on {cpu} ({arch}), {os}, {runtime}, SDK {sdk}.")
    lines += ["", "## Lowest third-party median for each input", "",
              "The port time is from the winning library’s run when a paired control is available. "
              "The ratio is third-party time divided by port time. Values above one favor the port.", "",
              "| Input | Port ms | Lowest third-party median | Third-party ms | Ratio |",
              "| --- | ---: | --- | ---: | ---: |"]
    for dataset, (label, _) in INPUTS.items():
        rivals = [r for (ds, name), r in table.items() if ds == dataset
                  and name not in (LIBRARIES["Port"][0], LIBRARIES["SystemTextJson"][0])]
        if not rivals:
            continue
        fastest = min(rivals, key=lambda r: r["median_ns"])
        port = ports.get((fastest["run"], dataset)) or table.get((dataset, LIBRARIES["Port"][0]))
        pm = f"{port['median_ns'] / 1e6:.3f}" if port else "—"
        ratio = f"{fastest['median_ns'] / port['median_ns']:.2f}×" if port else "—"
        lines.append(f"| {label} | {pm} | {fastest['implementation']} | {fastest['median_ns'] / 1e6:.3f} | {ratio} |")
    lines += ["", "## All median times in milliseconds", "",
              "| Implementation | " + " | ".join(label for label, _ in INPUTS.values()) + " |",
              "| --- | " + " | ".join("---:" for _ in INPUTS) + " |"]
    for label, _ in LIBRARIES.values():
        cells = [f"{table[ds, label]['median_ns'] / 1e6:.3f}" if (ds, label) in table else "—" for ds in INPUTS]
        lines.append("| " + " | ".join([label] + cells) + " |")
    if exclusions:
        lines += ["", "## Cases excluded by native preflight", ""]
        for run, case, code, detail in exclusions:
            lines.append(f"- {run} `{case}` exited with {code}. {detail[:200]}")
    if failures:
        lines += ["", "## Incomplete measurements", ""] + ["- " + f for f in failures]
    path.write_text("\n".join(lines) + "\n")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--run", action="append", required=True, metavar="RUN=JSON",
                        help="BenchmarkDotNet full JSON. Use main for the primary run and legacy for original Utf8Json.")
    parser.add_argument("--csv", type=Path, required=True)
    parser.add_argument("--markdown", type=Path, required=True)
    parser.add_argument("--architecture", help="Require this BDN host architecture in every report.")
    parser.add_argument("--arm64-csv", type=Path, help="Historical CSV to compare by input and implementation.")
    args = parser.parse_args()
    rows, failures, exclusions, hosts = read_reports(args.run, package_versions(), args.architecture)
    reference = []
    if args.arm64_csv:
        with args.arm64_csv.open(newline="") as f:
            reference = list(csv.DictReader(f))
    write_csv(args.csv, rows, reference)
    write_summary(args.markdown, rows, failures, exclusions, hosts)
    print(f"{len(rows)} complete benchmark cases, {len(exclusions)} preflight exclusions, {len(failures)} incomplete.")
    return 1 if failures else 0


if __name__ == "__main__":
    sys.exit(main())
