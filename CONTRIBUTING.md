# Contributing to JsonSkim

JsonSkim uses a C# source generator to read selected JSON fields into .NET types. The [API guide](src/JsonSkim/README.md) documents the behavior callers rely on, including duplicate keys, constructor binding, and stream ownership.

## Build and test

Install the .NET 10 SDK selected by [global.json](global.json). From the repository root, run:

```sh
dotnet test -c Release
bash tools/test-jsonskim-package.sh
```

The first command builds the solution and runs its unit tests. The second packs JsonSkim, restores a sample from a temporary local feed, and runs it. This catches errors that a project reference can hide, such as a missing generator in the package. Use Bash for the script (Git Bash works on Windows).

The runtime's public API baseline includes the reader types referenced by compiled consumers. Add new signatures to `src/JsonSkim/PublicAPI.Unshipped.txt` and document their behavior in XML comments. New generator diagnostics have stable IDs tracked in `src/JsonSkim.Generator/AnalyzerReleases.Unshipped.md`.

When changing a parser or generator, add a regression case covering the affected entry point. For changes to vectorized code, rerun the tests with hardware intrinsics disabled:

```sh
DOTNET_EnableHWIntrinsic=0 dotnet test -c Release --no-build
```

For changes to the generator pipeline, use the [incremental generation benchmark](tools/benchmarks/GeneratorEdits/README.md) to measure emitter runs, elapsed time, and allocations.

For allocation-sensitive changes, run `dotnet run -c Release --project benchmarks/RequestKey -- --verify`. For changes affecting trimming or generated code, CI also runs `bash tools/test-jsonskim-package.sh --native-aot` on Linux with the native build toolchain installed.

## Report an issue or open a pull request

For a bug, include the SDK version, the target C# type, the parser method and input format, and a small JSON example with the expected and observed results. For a suspected vulnerability, use the [private reporting instructions](SECURITY.md).

Open a pull request against `main`. Explain what changes for callers and which checks you ran. If a performance claim motivates the change, include the workload, runtime, architecture, timings, and allocations. The [benchmark guide](benchmarks/PublicFixtures/README.md) gives the commands and fixtures for comparisons.
