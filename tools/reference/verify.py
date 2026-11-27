"""Compare the managed parser with the pinned simdjson DOM on the same byte inputs."""

import argparse
import hashlib
import json
import os
import random
import subprocess
import sys
import tarfile
import urllib.request
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
CACHE = ROOT / "artifacts/reference"
SIMDJSON = "34f8a72e512a4b3e1c88797d4152b474b6a26dc2"
DATA = "351949906abde446f0314bf79606fb5d884f5be7"
EXAMPLES = {"twitter.json", "citm_catalog.json", "canada.json"}
# JSONTestSuite labels these cases implementation-defined. The other i_ files are rejected.
ACCEPTED_OPTIONAL = {
    "i_number_double_huge_neg_exp.json",
    "i_number_real_underflow.json",
    "i_structure_500_nested_arrays.json",
    "i_structure_UTF-8_BOM_empty_object.json",
}


def dependency(name, url, digest):
    path = CACHE / "deps" / name
    path.parent.mkdir(parents=True, exist_ok=True)
    if not path.exists() or hashlib.sha256(path.read_bytes()).hexdigest() != digest:
        print(f"Fetching {name} ...", flush=True)
        with urllib.request.urlopen(url, timeout=90) as response:
            content = response.read()
        if hashlib.sha256(content).hexdigest() != digest:
            raise ValueError(f"Checksum mismatch for {url}")
        path.write_bytes(content)
    return path


def prepare_inputs():
    base = f"https://raw.githubusercontent.com/simdjson/simdjson/{SIMDJSON}/singleheader"
    dependency("simdjson.cpp", f"{base}/simdjson.cpp", "dc1fbb68da44d1886e2c44451650f2082e7afca2f504f1bdffbef3d0634c71bf")
    dependency("simdjson.h", f"{base}/simdjson.h", "d2a524c7614cb841b7d4d64576990c7adebc7075fa2ca46b7da2e3390e32f48d")
    archive = dependency("simdjson-data.tar.gz", f"https://codeload.github.com/simdjson/simdjson-data/tar.gz/{DATA}",
                         "257371accdfca69814ec88841031bd8183409abf5048fff797df516092b6ded9")
    fixtures = []
    with tarfile.open(archive) as source:
        for member in source:
            path = Path(member.name).relative_to(f"simdjson-data-{DATA}")
            if not member.isfile() or path.suffix != ".json":
                continue
            if not (path.parent in (Path("jsonchecker"), Path("jsonchecker/minefield")) or
                    (path.parent == Path("jsonexamples") and path.name in EXAMPLES)):
                continue
            target = CACHE / "fixtures" / path
            target.parent.mkdir(parents=True, exist_ok=True)
            target.write_bytes(source.extractfile(member).read())
            fixtures.append(target)
    if len(fixtures) != 429:
        raise ValueError(f"Expected 429 fixtures from the pinned archive, got {len(fixtures)}")
    return sorted(fixtures)


def generated_inputs():
    folder = CACHE / "generated"
    folder.mkdir(exist_ok=True)
    cases = []
    rng = random.Random(20261126)
    # Generate paired valid/mutated inputs with quote, UTF-8 and escape boundaries.
    for i in range(128):
        sample = ["x" * i + '\\"😀', rng.randrange(-(2**63), 2**64),
                  {"k": rng.uniform(-1e180, 1e180), "j": [True, None, "€"]}]
        data = json.dumps(sample, ensure_ascii=i % 2 == 0).encode()
        mutated = bytearray(data)
        mutated[rng.randrange(len(data))] = rng.randrange(256)
        for variant, content in (("valid", data), ("mutated", mutated)):
            path = folder / f"{i:03}-{variant}.json"
            path.write_bytes(content)
            cases.append(path)
    return cases


def expected_acceptance(path):
    if path.name.startswith("i_"):
        return path.name in ACCEPTED_OPTIONAL
    if "EXCLUDE" in path.name:
        return None
    if path.name.startswith(("y_", "pass")) or path.name in EXAMPLES:
        return True
    if path.name.startswith(("n_", "fail")):
        return False
    return None


def run_checked(args, output, env=None):
    with output.open("wb") as stream:
        subprocess.run(args, stdout=stream, check=True, env=env, cwd=ROOT)


def compare(fixtures, native_path, managed_path):
    mismatches = 0
    accepted = 0
    with native_path.open("rb") as native, managed_path.open("rb") as managed:
        for path in fixtures:
            expected = native.readline().rstrip(b"\r\n")
            actual = managed.readline().rstrip(b"\r\n")
            if not expected or not actual:
                raise ValueError(f"Missing oracle output for {path}")
            valid = expected != b"!"
            accepted += valid
            policy = expected_acceptance(path)
            if policy is not None and valid != policy:
                raise ValueError(f"Native oracle disagrees with expected acceptance of {path}")
            if expected != actual:
                mismatches += 1
                if mismatches <= 20:
                    limit = min(len(expected), len(actual))
                    i = next((n for n in range(limit) if expected[n] != actual[n]), limit)
                    print(f"{path.name}: event output differs at byte {i}. "
                          f"Native {expected[i:i+40]!r}, managed {actual[i:i+40]!r}.", file=sys.stderr)
        if native.read(1) or managed.read(1):
            raise ValueError("Oracle emitted extra rows")
    if mismatches:
        raise ValueError(f"{mismatches} mismatches over {len(fixtures)} fixtures")
    print(f"Matched {len(fixtures)} fixtures ({accepted} accepted, {len(fixtures) - accepted} rejected).")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--prepare-only", action="store_true", help="download and unpack pinned dependencies")
    parser.add_argument("--native-only", action="store_true", help="build and check just the native reference")
    args = parser.parse_args()
    fixtures = prepare_inputs()
    if args.prepare_only:
        print(f"Prepared {len(fixtures)} fixtures under {CACHE / 'fixtures'}")
        return
    fixtures += generated_inputs()
    manifest = CACHE / "manifest.txt"
    manifest.write_bytes("".join(f"{p}\n" for p in fixtures).encode("utf-8"))
    exe = CACHE / "oracle"
    deps = CACHE / "deps"
    cpp = HERE / "oracle.cpp"
    sources = (cpp, deps / "simdjson.h", deps / "simdjson.cpp")
    if not exe.exists() or any(f.stat().st_mtime > exe.stat().st_mtime for f in sources):
        subprocess.run([os.environ.get("CXX", "c++"), "-std=c++17", "-O2", "-I", deps, cpp,
                        deps / "simdjson.cpp", "-o", exe], check=True)
    reference = CACHE / "native.events"
    run_checked([exe, manifest], reference)
    if args.native_only:
        compare(fixtures, reference, reference)
        return
    project = HERE / "ManagedOracle.csproj"
    subprocess.run(["dotnet", "build", project, "-c", "Release", "--nologo"], check=True, cwd=ROOT)
    dll = HERE / "bin/Release/net10.0/ManagedOracle.dll"
    for name, overrides in [("auto", {}), ("scalar", {"DOTNET_EnableHWIntrinsic": "0"})]:
        for mode, options in [("owned", []), ("borrowed", ["--borrowed"])]:
            print(f"Comparing {mode} DOM, {name} dispatch ...", flush=True)
            managed = CACHE / (f"{name}.events" if mode == "owned" else f"{name}-borrowed.events")
            run_checked(["dotnet", dll, manifest, *options], managed, env={**os.environ, **overrides})
            compare(fixtures, reference, managed)
        subprocess.run(["dotnet", dll, manifest, "--projections"], check=True, cwd=ROOT,
                       env={**os.environ, **overrides})


if __name__ == "__main__":
    main()
