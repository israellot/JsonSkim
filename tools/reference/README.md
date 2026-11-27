# Native conformance check

Run the following from the repository root on Linux or macOS with the .NET 10 SDK, Python 3.8 or newer, and a C++17 compiler.

```sh
python3 tools/reference/verify.py
```

On a Mac with standalone Command Line Tools, you can select that installation for the check.

```sh
DEVELOPER_DIR=/Library/Developer/CommandLineTools python3 tools/reference/verify.py
```

The first run downloads the simdjson v5.3.0 amalgamation and its matching simdjson-data archive. Downloads are pinned by revision and checked with SHA-256. The script caches them under `artifacts/reference/deps`. Use `--prepare-only` to fetch the fixtures for benchmarks, or `--native-only` to build the C++ reference and check its acceptance decisions. Set `CXX` to select the compiler executable. Subsequent runs can use the cache offline with a restored .NET SDK and projects. [Upstream release](https://github.com/simdjson/simdjson/releases/tag/v5.3.0) · [Pinned upstream data](https://github.com/simdjson/simdjson-data/tree/351949906abde446f0314bf79606fb5d884f5be7)

The suite exercises 318 JSONTestSuite parsing cases from the upstream minefield collection, 108 upstream jsonchecker files, the Twitter, CITM and Canada documents, and 256 reproducibly generated inputs. It checks expected acceptance for required and implementation-defined cases. Three checker files marked `EXCLUDE` upstream are compared only for agreement. The runner evaluates both owned and borrowed DOMs with automatic managed dispatch and again with hardware intrinsics disabled. Compare the files in `artifacts/reference` to inspect a failure. Each output line records the result for the corresponding path in `manifest.txt`. [JSONTestSuite case conventions](https://github.com/nst/JSONTestSuite#test_parsing) · [Upstream checker](https://github.com/simdjson/simdjson/blob/v5.3.0/tests/dom/jsoncheck.cpp)

A rejected input emits `!`. For an accepted input the reference and managed executables independently emit the complete ordered traversal, including container boundaries, distinct property-name and string events encoded as UTF-8 hex, booleans, null, signed or unsigned integers, and the exact 64-bit IEEE representation of doubles. Object keys retain their order and duplicates. The executables and fixtures are development tools outside the NuGet package.

For generated POCOs the same command wraps each required JSONTestSuite case in an unknown property between two selected integers. It checks all 95 required accepts and 188 required rejections with normal and scalar dispatch. A valid skipped number can exceed the numeric ranges of the DOM because the POCO does not request a numeric conversion for that property.
