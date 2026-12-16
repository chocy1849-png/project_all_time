"""Compare panel envelope coordinates with accepted production references."""
import argparse
import json
from pathlib import Path

from PIL import Image


def panel(path):
    with Image.open(path) as source:
        pixels = source.convert("RGB")
    # Centerlines avoid rounded corners. The first sustained panel-level brightness
    # separates the modal from the surrounding dark backdrop on these routes.
    def first_sustained(values):
        return next(i for i in range(len(values) - 7) if all(v > 34 for v in values[i:i+8]))

    row = [sum(pixels.getpixel((x, pixels.height // 2))) / 3 for x in range(pixels.width)]
    col = [sum(pixels.getpixel((pixels.width // 2, y))) / 3 for y in range(pixels.height)]
    return [
        first_sustained(row) * 1920 / pixels.width, first_sustained(col) * 1080 / pixels.height,
        (pixels.width - first_sustained(row[::-1])) * 1920 / pixels.width,
        (pixels.height - first_sustained(col[::-1])) * 1080 / pixels.height,
    ]


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("run", type=Path)
    args = parser.parse_args()
    root = Path("Docs/Production/M13_Evidence")
    entries = []
    for w,h in [(1280,720),(1600,900),(1920,1080)]:
        pairs = [
            ("Settings Audio", f"M13_03_Refined/refined_Audio_{h}.png", "settings-audio"),
            ("Title Load manual", f"M13_04/load_manual_{h}.png", "load-manual-first"),
            ("Records Timeline", f"M13_05_FinalPolish/Timeline_{h}.png", "records-timeline-focus"),
            ("Records Archive", f"M13_05_FinalPolish/Archive_{h}.png", "records-archive-detail"),
            ("Records Achievements", f"M13_05_FinalPolish/Achievements_{h}.png", "records-achievements"),
        ]
        for role, ref, capture in pairs:
            actual = args.run / f"{capture}_{w}.png"
            if not actual.exists() or not (root/ref).exists():
                continue
            reference, production = panel(root/ref), panel(actual)
            entries.append(dict(role=role, reference=ref, capture=actual.name,
                                referenceLTRB=reference, playerLTRB=production,
                                deltaLTRB=[b-a for a,b in zip(reference,production)]))
    print(json.dumps(entries, indent=2))
