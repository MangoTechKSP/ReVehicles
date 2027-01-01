"""Verify an already published install ZIP against the staged release build.

Run from a matching release checkout after building the plugin and local ZIP.
This anonymous check never reads Git credentials or uploads any material.
"""
from hashlib import sha256
from io import BytesIO
import json
from pathlib import Path
from tempfile import TemporaryDirectory
import time
from urllib.error import HTTPError, URLError
from urllib.request import Request, urlopen
from xml.etree import ElementTree
from zipfile import ZipFile


def download(url):
    for attempt in range(5):
        try:
            with urlopen(Request(url, headers={"User-Agent": "ReVehicles-install-check"}), timeout=45) as response:
                return response.read()
        except (URLError, TimeoutError, ConnectionError) as exc:
            if isinstance(exc, HTTPError) and exc.code not in {404, 408, 429, 500, 502, 503, 504}:
                raise
            if attempt == 4:
                raise
            time.sleep(2 + 2 * attempt)


def verify(root, payload):
    mod = Path("GameData/ReVehicles")
    expected = {p.relative_to(root).as_posix(): p for p in (root / mod / "Parts").glob("*.cfg")}
    expected[(mod / "Localization/Catalogue.cfg").as_posix()] = root / mod / "Localization/Catalogue.cfg"
    models = root / mod / "Models"
    expected.update({p.relative_to(root).as_posix(): p for p in models.glob("*.mu")})
    expected[(mod / "Models/RVPalette.png").as_posix()] = models / "RVPalette.png"
    expected[(mod / "Plugins/ReVehicles.dll").as_posix()] = root / mod / "Plugins/ReVehicles.dll"
    expected[(mod / "LICENSE").as_posix()] = root / "LICENSE"
    with ZipFile(BytesIO(payload)) as archive, TemporaryDirectory() as tmp:
        # Compare every path before extracting anything, including duplicates.
        if sorted(archive.namelist()) != sorted(expected) or archive.testzip() is not None:
            raise ValueError("The ZIP does not match the installation manifest")
        archive.extractall(tmp)
        base = Path(tmp)
        if list(base.iterdir()) != [base / "GameData"] or list((base / "GameData").iterdir()) != [base / mod]:
            raise ValueError("Expected exactly one GameData directory containing only ReVehicles")
        # Reinstall into a populated KSP root. Exercise the same merge that
        # players perform when updating an existing mod alongside stock files.
        stock = base / "GameData" / "Squad" / "sentinel"
        stock.parent.mkdir()
        stock.write_bytes(b"stock")
        (base / mod / "Plugins/ReVehicles.dll").write_bytes(b"outdated")
        archive.extractall(tmp)
        if stock.read_bytes() != b"stock" or (base / "GameData" / "GameData").exists():
            raise ValueError("GameData merge failed")
        for path, source in expected.items():
            if (base / path).read_bytes() != source.read_bytes():
                raise ValueError("Mismatched file: " + path)
    return len(expected)


def main():
    root = Path(__file__).resolve().parents[1]
    version = ElementTree.parse(root / "ReVehicles.csproj").findtext("PropertyGroup/Version")
    tag = "v" + version
    name = "ReVehicles-" + version + ".zip"
    local = (root / name).read_bytes()
    count = verify(root, local)
    url = "https://github.com/MangoTechKSP/ReVehicles/releases/download/" + tag + "/" + name
    try:
        release = json.loads(download("https://api.github.com/repos/MangoTechKSP/ReVehicles/releases/tags/" + tag))
    except HTTPError as error:
        # Public downloads have a separate quota from anonymous metadata.
        if error.code != 403 or error.headers.get("X-RateLimit-Remaining") != "0":
            raise
        print("GitHub metadata rate limited. Verifying the public release URL directly.")
        asset = None
    else:
        files = [a for a in release["assets"] if a["name"] == name]
        if (len(files) != 1 or len(release["assets"]) != 1 or release["tag_name"] != tag
                or files[0]["browser_download_url"] != url):
            raise ValueError("Missing or ambiguous release asset")
        asset = files[0]
    remote = download(url)
    digest = sha256(remote).hexdigest()
    if remote != local:
        raise ValueError("Public download differs from the local installation ZIP")
    if asset and (len(remote) != asset["size"] or asset.get("digest") not in (None, "sha256:" + digest)):
        raise ValueError("Public download differs from GitHub metadata")
    if verify(root, remote) != count:
        raise ValueError("Inconsistent extraction")
    print("PASS", tag, name, "bytes", len(remote), "SHA-256", digest)
    print("GameData/ReVehicles verified,", count, "files")


if __name__ == "__main__":
    main()
