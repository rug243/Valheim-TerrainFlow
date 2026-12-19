"""Package only explicit release files. Run after the Release build."""
from pathlib import Path
from hashlib import sha256
import json, struct, zipfile

root = Path(__file__).resolve().parent
dest = root / "dist"
dest.mkdir(exist_ok=True)
meta = json.loads((root / "manifest.json").read_text())
version = meta["version_number"]
assert meta["name"] == "TerrainFlow" and version == "0.3.0"
assert len(meta["description"]) <= 250
icon = (root / "icon.png").read_bytes()
assert icon[:8] == b"\x89PNG\r\n\x1a\n" and struct.unpack(">II", icon[16:24]) == (256, 256)
dll = (root / "bin/Release/netstandard2.1/TerrainFlow.dll").read_bytes()
assert dll[:2] == b"MZ"
for word in ("bench110", "frames.csv", "TerrainFlowPerf", "SetLookDir", "TEST CHARACTER", "WearNTear", "Chain", "Steamworks"):
    assert word.encode() not in dll and word.encode("utf-16-le") not in dll, word
files = {n: (root / n).read_bytes() for n in
         ("README.md", "CHANGELOG.md", "LICENSE", "manifest.json", "icon.png")}
hashes = []
def package(name, entries):
    path = dest / name
    with zipfile.ZipFile(path, "w") as z:
        for key, data in sorted(entries.items()):
            z.writestr(zipfile.ZipInfo(key), data, compress_type=zipfile.ZIP_DEFLATED)
    with zipfile.ZipFile(path) as z:
        assert z.testzip() is None and sorted(z.namelist()) == sorted(entries)
        assert all(z.read(k) == v for k, v in entries.items())
    hashes.append(sha256(path.read_bytes()).hexdigest()+"  "+name)
package(f"TerrainFlow-{version}.zip", {**files, "plugins/TerrainFlow/TerrainFlow.dll": dll})
for name in ("TerrainFlow.csproj", "src/Plugin.cs", "src/Paint.cs", "src/Smooth.cs",
             "tests/Checks.csproj", "tests/Checks.cs", "tests/Doubles.cs",
             ".gitignore", "BUILD.md", "Artwork.png", "pack.py"):
    files[name] = (root / name).read_bytes()
prefix = f"Valheim-TerrainFlow-{version}"
package(prefix+"-source.zip", {prefix+"/"+k: v for k, v in files.items()})
(dest / "SHA256.txt").write_text("\n".join(hashes)+"\n")
print(*hashes, sep="\n")
