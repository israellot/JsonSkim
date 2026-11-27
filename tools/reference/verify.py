"""Verify JsonSkim against the pinned JSONTestSuite cases with hardware and scalar dispatch."""

import hashlib
import os
import subprocess
import tarfile
import tempfile
import urllib.request
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
CACHE = ROOT / "artifacts/reference"
DATA = "351949906abde446f0314bf79606fb5d884f5be7"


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


def main():
    archive = dependency("simdjson-data.tar.gz", f"https://codeload.github.com/simdjson/simdjson-data/tar.gz/{DATA}",
                         "257371accdfca69814ec88841031bd8183409abf5048fff797df516092b6ded9")
    project = HERE / "ProjectionConformance.csproj"
    subprocess.run(["dotnet", "restore", project, "--locked-mode"], check=True, cwd=ROOT)
    subprocess.run(["dotnet", "build", project, "-c", "Release", "--no-restore"], check=True, cwd=ROOT)
    with tempfile.TemporaryDirectory() as folder, tarfile.open(archive) as source:
        for member in source:
            path = Path(member.name)
            if member.isfile() and path.parent == Path(f"simdjson-data-{DATA}/jsonchecker/minefield") and path.name.startswith(("y_", "n_")):
                (Path(folder) / path.name).write_bytes(source.extractfile(member).read())
        for overrides in [{}, {"DOTNET_EnableHWIntrinsic": "0"}]:
            subprocess.run(["dotnet", "run", "--no-build", "-c", "Release", "--project", project, "--", folder],
                           check=True, cwd=ROOT, env={**os.environ, **overrides})


if __name__ == "__main__":
    main()
