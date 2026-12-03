"""Compare real generated generic and direct calls on the local optimized JIT."""
import os
from pathlib import Path
import re
import shutil
import subprocess
import tempfile

ROOT = Path(__file__).resolve().parents[2]
COUNT = 128
OPERATIONS = [
    ("Bytes", "ReadOnlySpan<byte>", "Deserialize", "Decode"),
    ("Text", "ReadOnlySpan<char>", "Deserialize", "DecodeText"),
    ("Stream", "System.IO.Stream", "Deserialize", "DecodeDocument"),
    ("Items", "System.IO.Stream", "EnumerateArray", "Array"),
]


def run(work, *args, env=None, host="dotnet"):
    return subprocess.run([host, *args], cwd=work, env=env, check=True,
                          stdout=subprocess.PIPE, text=True).stdout


with tempfile.TemporaryDirectory() as tmp:
    work = Path(tmp)
    shutil.copy(ROOT / "global.json", work)
    project = work / "Probe.csproj"
    runtime = ROOT / "src/JsonSlim/JsonSlim.csproj"
    generator = ROOT / "src/JsonSlim.Generator/JsonSlim.Generator.csproj"
    analyzer = f'<ProjectReference Include="{generator}" OutputItemType="Analyzer" ReferenceOutputAssembly="false" />'
    project.write_text(f"""<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup>
      <TargetFramework>net10.0</TargetFramework><OutputType>Exe</OutputType><Nullable>enable</Nullable>
      <EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
      </PropertyGroup><ItemGroup><ProjectReference Include="{runtime}" />{analyzer}</ItemGroup></Project>""")
    models = ["using System;", "using System.Linq;", "using JsonSlim;", "using System.Runtime.CompilerServices;", "namespace Probe;"]
    for i in range(COUNT):
        kind = "readonly record struct" if i % 2 == 0 else "sealed record"
        models.append(f"[JsonSlimSerializable] internal {kind} Root{i:03}(int Value);")
    main = work / "Program.cs"
    main.write_text("\n".join(models + ["class Program { static void Main() {} }"]))
    run(work, "build", "-c", "Release")
    source = next((work / "obj").rglob("JsonSlimParser.g.cs")).read_text(encoding="utf-8-sig")
    # Compile the emitted file verbatim except for exposing the concrete decoder to the control.
    source = re.sub(r"private static (\S+ (?:Decode|DecodeText|DecodeDocument|Array)\d+\()", r"internal static \1", source)
    (work / "Generated.cs").write_text(source)
    project.write_text(project.read_text().replace(analyzer, ""))
    methods, checks = [], []
    for i in range(COUNT):
        root = f"Root{i:03}"
        for op, arg, entry, concrete in OPERATIONS:
            result = root if op != "Items" else f"System.Collections.Generic.IEnumerable<{root}?>"
            if op == "Items" and i % 2 == 0:
                result = f"System.Collections.Generic.IEnumerable<{root}>"
            for kind, target in [("Generic", f"{entry}<{root}>"), ("Direct", f"{concrete}{i}")]:
                name = f"Call{op}{kind}{i}"
                methods.append(f"[MethodImpl(MethodImplOptions.NoInlining)] static {result} {name}"
                               f"({arg} b) => JsonSlimParser.{target}(b, 64)!;")
                json = '"""{"Value":42}"""'
                value = {"Bytes": json + "u8", "Text": json, "Stream": f"new System.IO.MemoryStream({json}u8.ToArray())",
                         "Items": 'new System.IO.MemoryStream("""[{"Value":42}]"""u8.ToArray())'}[op]
                item = ".Single()!" if op == "Items" else ""
                checks.append(f"if ({name}({value}){item}.Value != 42) throw new Exception();")
    # Warm both the stream reader and UTF-16 decode delegate before compiling either control.
    warmup = ('JsonSlimParser.Deserialize<Root000>(new System.IO.MemoryStream("""{"Value":42}"""u8.ToArray()));'
              'JsonSlimParser.Deserialize<Root000>("""{"Value":42}""");')
    main.write_text("\n".join(models + ["class Program {"] + methods + ["static void Main() {", warmup] + checks + ["} }"]))
    run(work, "build", "-c", "Release", "--no-restore")
    output = run(work, "bin/Release/net10.0/Probe.dll", host=os.getenv("JSONSLIM_JIT_HOST", "dotnet"), env=dict(os.environ,
                 DOTNET_TieredCompilation="0", DOTNET_JitDisasm="Probe.Program:Call*"))
    listings = {}
    pattern = r"; Assembly listing for method Probe.Program:Call(\w+?)(Generic|Direct)(\d+)[^\n]*\n(.*?; Total bytes of code \d+)"
    for op, kind, number, body in re.findall(pattern, output, re.S):
        listings[op, kind, int(number)] = [line.strip() for line in body.splitlines() if line[:1].isspace() and line.strip()]
    for op, *_ in OPERATIONS:
        for i in range(COUNT):
            generic, direct = listings[op, "Generic", i], listings[op, "Direct", i]
            if not direct or generic != direct:
                raise SystemExit(f"{op} Root{i:03}: generic {len(generic)}, direct {len(direct)} instructions"
                                 + "\nGeneric:\n" + "\n".join(generic) + "\nDirect:\n" + "\n".join(direct))
        print(f"{op}: {COUNT}/{COUNT} closed generic call sites identical to their direct controls.")
