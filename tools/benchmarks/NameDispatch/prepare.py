"""Build the same POCO benchmarks with three generated property matchers."""
from pathlib import Path
import shutil
import subprocess
import sys

root = Path(__file__).resolve().parents[3]
builds = Path(sys.argv[1]).resolve()
for variant in ["linear", "decision", "automaton"]:
    dest = builds / variant
    for folder in ["src", "generator", "benchmarks/IsraelLot.SimdJson.Benchmarks", "benchmarks/JsonLibraryModels"]:
        target = dest / folder
        target.mkdir(parents=True, exist_ok=True)
        for path in (root / folder).iterdir():
            if path.suffix in (".cs", ".csproj", ".json"):
                shutil.copy2(path, target / path.name)
    for name in ["Directory.Build.props", "global.json"]:
        shutil.copy2(root / name, dest / name)
    gen = dest / "generator/ProjectionGenerator.cs"
    source = gen.read_text()
    # Exercise each strategy at all widths, independently of the shipping threshold.
    old = "first || properties.Count >= IndexedDispatchThreshold"
    assert old in source
    source = source.replace(old, "first" if variant == "linear" else "true")
    if variant == "automaton":
        start = source.index('            Open("switch (name.Length)");')
        end = source.index('            Close();\n        }', start)
        source = source[:start] + Path(__file__).with_name("trie-emitter.cs.txt").read_text() + source[end:]
    gen.write_text(source)
    subprocess.run(["dotnet", "build", str(dest / "benchmarks/IsraelLot.SimdJson.Benchmarks"),
                    "-c", "Release", "--nologo"], check=True, cwd=root)
