"""Index original Windows Player captures and flag glyph and mask audit candidates."""
import argparse
import hashlib
import json
from collections import Counter
import re
from pathlib import Path

from PIL import Image


def digest(path):
    with path.open("rb") as file:
        return hashlib.file_digest(file, "sha256").hexdigest()


def clipped(outer, inner, slack=1):
    return (
        inner["x"] < outer["x"] - slack
        or inner["y"] < outer["y"] - slack
        or inner["x"] + inner["width"] > outer["x"] + outer["width"] + slack
        or inner["y"] + inner["height"] > outer["y"] + outer["height"] + slack
    )


def intersects(first, second):
    return all(
        first[axis] < second[axis] + second[length] and second[axis] < first[axis] + first[length]
        for axis, length in (("x", "width"), ("y", "height"))
    )


def visible_source(text):
    """TMP formatting tags do not emit literal glyphs."""
    return re.sub(r"</?(?:color|b|i|size|font|material)(?:=[^>]*)?>", "", text, flags=re.IGNORECASE)


def audit(run, source):
    index, geometry, glyphs = [], [], []
    for png in sorted(run.glob("*.png")):
        if png.name.endswith(".background.png"):
            continue
        data = png.with_suffix(".json")
        frame = json.loads(data.read_text(encoding="utf-8"))
        size = frame["width"], frame["height"]
        with Image.open(png) as image:
            assert image.size == size and size[0] in (1280, 1600, 1920)
            assert image.format == "PNG" and size[1] == size[0] * 9 // 16
            sample = image.convert("RGB").resize((128, 72))
            palette = sample.getcolors(128 * 72)
            usable = len(palette) > 32 and max(count for count, _ in palette) < 0.995 * 128 * 72
        assert frame["after"] > frame["before"] and frame["scene"].endswith("/VN_Main.unity")
        elements = frame.pop("elements")
        id_fields = {"id": frame["id"], "width": size[0]}
        index.append({
            **frame, "imageHasVisibleContent": usable, "source": source, "png": png.name, "sha256": digest(png),
            "rawGeometry": data.name, "rawGeometrySha256": digest(data),
        })
        geometry.append({
            **id_fields, "stable": frame["stableGeometry"], "graphics": len(elements),
            "canvasScales": sorted(set(e["scale"] for e in elements)),
            "visibleMaskCrossings": [
                {k: e[k] for k in ("path", "type", "bounds", "mask")}
                for e in elements
                if intersects(e["bounds"], e["mask"]) and clipped(e["mask"], e["bounds"])
            ],
        })
        labels = [e for e in elements if e["source"] and e["glyphBounds"]["width"] > 0
                  and intersects(e["glyphBounds"], e["mask"])]
        glyphs.append({
            **id_fields, "visibleLabelCount": len(labels),
            "observedFontSets": dict(Counter(e["fonts"] for e in labels)),
            "observedMaterialTextureSets": dict(Counter(e.get("materials", "") for e in labels)),
            "resolvedUnicodeMismatches": [
                {k: e.get(k) for k in ("path", "source", "resolved", "fonts", "unicode", "materials")}
                for e in labels
                if e.get("unicode") and any(
                    actual not in (0, ord(character))
                    for character, actual in zip(e["resolved"], e["unicode"])
                    if not character.isspace()
                )
            ],
            "candidateSubstitutions": [
                {k: e[k] for k in ("path", "source", "resolved", "fonts")}
                for e in labels if visible_source(e["source"]) != e["resolved"]
            ],
            "visibleMeshContainmentCandidates": [
                {k: e[k] for k in ("path", "source", "glyphBounds", "bounds", "mask")}
                for e in labels if clipped(e["bounds"], e["glyphBounds"]) or clipped(e["mask"], e["glyphBounds"])
            ],
        })
    return {"capture_index": index, "geometry_audit": geometry, "glyph_audit": glyphs}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("run", type=Path)
    parser.add_argument("source")
    parser.add_argument("output", type=Path)
    args = parser.parse_args()
    args.output.mkdir(exist_ok=True, parents=True)
    for name, data in audit(args.run, args.source).items():
        (args.output / f"{name}.json").write_text(
            json.dumps(data, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
        )
