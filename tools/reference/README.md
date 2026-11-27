# JsonSkim projection conformance

From the repository root, run the check with Python 3 and the .NET 10 SDK.

```sh
python3 tools/reference/verify.py
```

The runner wraps each required JSONTestSuite case in an ignored field between two selected integers. It verifies that JsonSkim reads both integers in all 95 valid cases and rejects all 188 invalid cases, through both a byte span and a stream capped at three bytes per read. For 81 fixtures with a compatible scalar or array root it also compares the selected values with System.Text.Json, then checks that appending a second root fails. It repeats both paths with hardware intrinsics disabled. The first run downloads the pinned fixture archive and checks its SHA-256 digest. Later runs reuse the archive in `artifacts/reference/deps`. [Fixture archive](https://github.com/simdjson/simdjson-data/tree/351949906abde446f0314bf79606fb5d884f5be7/jsonchecker/minefield)
