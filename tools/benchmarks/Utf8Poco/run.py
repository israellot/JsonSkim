"""Run the isolated UTF-8 POCO experiment with the validating and boundary readers."""
import argparse
import os
from pathlib import Path
import shutil
import subprocess
import tempfile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[2]
BENCH = Path("benchmarks/IsraelLot.SimdJson.Benchmarks")
TESTS = Path("tests/IsraelLot.SimdJson.Tests")


def run(mode, output):
    with tempfile.TemporaryDirectory(prefix=f"utf8-poco-{mode}-") as temp:
        work = Path(temp)
        for folder in (Path("src"), Path("generator"), BENCH, Path("benchmarks/JsonLibraryModels"), TESTS):
            shutil.copytree(ROOT / folder, work / folder, ignore=shutil.ignore_patterns("bin", "obj"))
        for name in ("global.json", "Directory.Build.props", "SimdJson.slnx"):
            shutil.copy2(ROOT / name, work / name)
        subprocess.run(["git", "apply", str(HERE / "borrowed-text.patch")], cwd=work, check=True)
        if mode == "trusted":
            patch = HERE.parent / "BoundaryScan/trusted-skip.patch"
            subprocess.run(["git", "apply", str(patch)], cwd=work, check=True)
        fixtures = work / "artifacts/reference/fixtures"
        fixtures.parent.mkdir(parents=True)
        fixtures.symlink_to(ROOT / "artifacts/reference/fixtures", target_is_directory=True)
        for name in ("Utf8TextBenchmarks", "Utf8Models", "Utf8TextTests"):
            target = TESTS if name == "Utf8TextTests" else BENCH
            shutil.copy2(HERE / f"{name}.cs.txt", work / target / f"{name}.cs")
        test = ["dotnet", "test", str(TESTS), "-c", "Release", "--nologo"]
        if mode == "trusted":
            test += ["--filter", "FullyQualifiedName~Utf8TextTests"]
        subprocess.run(test, cwd=work, check=True)
        if mode == "validating":
            subprocess.run(test + ["--no-build"], cwd=work, check=True,
                           env={**os.environ, "DOTNET_EnableHWIntrinsic": "0"})
        subprocess.run(["dotnet", "run", "-c", "Release", "--project", str(BENCH), "--",
                        "--filter", "*Utf8TextBenchmarks*", "--launchCount", "3",
                        "--warmupCount", "4", "--iterationCount", "7", "--iterationTime", "150",
                        "--exporters", "json", "--artifacts", str(output / mode)], cwd=work, check=True)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("output", type=Path)
    args = parser.parse_args()
    for mode in ("validating", "trusted"):
        run(mode, args.output.resolve())
