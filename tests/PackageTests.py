"""Build the release ZIP and verify that invalid installation layouts are rejected."""
import io
from pathlib import Path
import runpy
import warnings
import zipfile

root = Path(__file__).resolve().parents[1]
package = runpy.run_path(str(root / "tools" / "package.py"))
good = {name: path.read_bytes() for name, path in package["files"].items()}


def check_rejection(mode):
    with io.BytesIO() as archive:
        with zipfile.ZipFile(archive, "w", zipfile.ZIP_DEFLATED) as z:
            for name, content in good.items():
                if mode == "missing" and name.endswith(".cfg"):
                    continue
                if mode == "wrong-root":
                    name = "ReVehicles-version/" + name
                if mode == "double":
                    name = "GameData/" + name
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
        try:
            package["validate_archive"](archive)
        except ValueError:
            print("Rejected", mode)
        else:
            raise AssertionError("Accepted invalid package " + mode)


for case in ("double", "extra", "missing", "wrong-root", "traversal", "wrong-dll", "duplicate"):
    check_rejection(case)
