"""Build the release ZIP and verify that invalid installation layouts are rejected."""
import io
from pathlib import Path
import runpy
import warnings
import zipfile

root = Path(__file__).resolve().parents[1]
package = runpy.run_path(str(root / "tools" / "package.py"))
public_verify = runpy.run_path(str(root / "tests" / "ReleaseAsset.py"))["verify"]
good = {name: path.read_bytes() for name, path in package["files"].items()}

with io.BytesIO() as repacked:
    package["write_archive"](repacked, dict(reversed(list(package["files"].items()))))
    if repacked.getvalue() != package["out"].read_bytes():
        raise AssertionError("Repacking changed the installation ZIP")
    count = public_verify(root, repacked.getvalue())
    print("PASS reproducible ZIP and clean/upgrade installs,", count, "files")


def check_rejection(mode):
    with io.BytesIO() as archive:
        with zipfile.ZipFile(archive, "w", zipfile.ZIP_DEFLATED) as z:
            for name, content in good.items():
                if mode == "missing-locale" and name.endswith("/Localization/Catalogue.cfg"):
                    continue
                if mode == "missing-model" and name.endswith("/Concorde.mu"):
                    continue
                if mode == "missing" and name.endswith(".cfg"):
                    continue
                if mode == "wrong-root":
                    name = "ReVehicles-version/" + name
                if mode == "double":
                    name = "GameData/" + name
                if mode == "nested-mod":
                    name = name.replace("GameData/", "GameData/ReVehicles/GameData/")
                if mode == "wrong-case":
                    name = name.replace("GameData/", "gamedata/")
                if mode == "second-mod":
                    name = name.replace("ReVehicles/", "AnotherMod/")
                if mode == "wrong-dll" and name.endswith(".dll"):
                    content = b"bad"
                z.writestr(name, content)
            if mode == "extra":
                z.writestr("README.md", "unexpected")
            if mode == "traversal":
                z.writestr("GameData/ReVehicles/../Plugins/unwanted.txt", "")
            if mode == "duplicate":
                with warnings.catch_warnings():
                    warnings.simplefilter("ignore", UserWarning)
                    z.writestr("GameData/ReVehicles/LICENSE", "other")
        for validator in (lambda: package["validate_archive"](archive),
                          lambda: public_verify(root, archive.getvalue())):
            try:
                validator()
            except ValueError:
                pass
            else:
                raise AssertionError("Accepted invalid package " + mode)
        print("Rejected by both install checks", mode)


for case in ("double", "nested-mod", "wrong-case", "second-mod", "extra", "missing", "missing-model", "missing-locale", "wrong-root", "traversal", "wrong-dll", "duplicate"):
    check_rejection(case)
