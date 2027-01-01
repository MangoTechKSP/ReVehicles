"""Read the shipped Unity-space .mu files independently of the catalogue writer."""
from pathlib import Path
import math
import re
import struct
import csv

base = Path(__file__).resolve().parents[1]
mod = base / "GameData/ReVehicles"
with (base / "docs/editor-dimensions.csv").open() as stream:
    dims = {row["model"]: row for row in csv.DictReader(stream)}


def check_mesh(name):
    with (mod / "Models" / (name + ".mu")).open("rb") as f:
        def get(fmt):
            return struct.unpack("<" + fmt, f.read(struct.calcsize("<" + fmt)))

        def string():
            size, = get("B")
            assert size < 128
            return f.read(size).decode()

        assert get("ii") == (76543, 5)
        assert string() == name and string() == "RV" + name
        assert get("10f") == (0, 0, 0, 0, 0, 0, 1, 1, 1, 1)
        assert get("i") == (24,) and string() == "Untagged"
        layer, mesh, start, n, sub, positions = get("6i")
        assert (layer, mesh, start, sub, positions) == (0, 7, 13, 1, 14)
        assert 100 < n < 65535
        vertices = get(f"{n*3}f")
        assert all(map(math.isfinite, vertices))
        limits = [(min(vertices[i::3]), max(vertices[i::3])) for i in range(3)]
        assert get("i") == (15,)
        uv = get(f"{n*2}f")
        assert min(uv) > 0 and max(uv) < 1 and len(set(uv)) > 3
        assert get("i") == (17,) and all(map(math.isfinite, get(f"{n*3}f")))
        code, count = get("ii")
        assert code == 19 and count % 3 == 0 and count > 600
        indices = get(f"{count}i")
        assert min(indices) >= 0 and max(indices) < n
        assert get("iiBBii") == (22, 8, 1, 1, 1, 0)
        assert get("iB") == (28, 0) and min(get("3f")) > 0 and get("3f") == (0, 0, 0)
        assert get("2i") == (10, 1) and string() == "RVPaint" and string() == "KSP/Diffuse"
        assert get("i") == (1,) and string() == "_MainTex"
        assert get("2i4f") == (4, 0, 1, 1, 0, 0)
        assert get("2i") == (12, 1) and string() == "RVPalette.png"
        assert get("i") == (0,) and f.read() == b""
        for (lo, hi), field in zip(limits, ("span", "length", "height")):
            assert abs(hi - lo - float(dims[name][field])) < .003, (name, field, lo, hi)
        return limits


seen = set()
for part in sorted((mod / "Parts").glob("*.cfg")):
    config = part.read_text()
    props = dict(re.findall(r"^\s*(\w+)\s*=\s*(.+)$", config, re.M))
    name = props["model"].split("/")[-1]
    assert name not in seen and props["model"] == "ReVehicles/Models/" + name
    seen.add(name)
    assert name == props.get("variant", "A321Acf" if "acf" in props else "A320Neo" if "airbus" in props
                             else "Max8" if "max8" in props else "Max9")
    assert props["stagingIcon"] == "LIQUID_ENGINE"
    for key in ("stagingEnabled", "stagingToggleEnabledEditor", "stagingToggleEnabledFlight"):
        assert props[key].lower() == "true", (part, key)
    assert props["attachRules"] == "1,1,1,1,1,1,1,1"
    assert props["rescaleFactor"] == "1" and props["scale"] == "1"
    limits = check_mesh(name)
    for key in ("node_stack_cargoFwd", "node_stack_cargoAft", "node_attach"):
        x, y, z, dx, dy, dz, size = map(float, props[key].split(","))
        assert (x, dx, dy, dz) == (0, 0, 0, 1 if key == "node_attach" else -1)
        assert limits[1][0] < y < limits[1][1] and 0 < z < limits[2][1]
        if key != "node_attach":
            assert size in (0, 1)
            front, main = (float(dims[name][k]) for k in ("gearFwd", "gearMain"))
            assert main+2 < y < front-2 if key.endswith("Fwd") else y < main-2, (name, key, y)
assert len(seen) == 32 and seen == set(dims)
print("PASS", len(seen), "stageable root candidates, 64 hold nodes, surface anchors, mesh bounds and material references")
