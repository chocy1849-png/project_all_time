"""Check measured critical bounds and line counts from rendered B captures."""
import argparse
import json
import re
from pathlib import Path


def insets(outer, inner):
    return [
        inner["x"] - outer["x"],
        inner["y"] - outer["y"],
        outer["x"] + outer["width"] - inner["x"] - inner["width"],
        outer["y"] + outer["height"] - inner["y"] - inner["height"],
    ]


def scan(root):
    for path in sorted(root.glob("*_*.json")):
        if not path.with_suffix(".png").exists():
            continue
        frame = json.loads(path.read_text(encoding="utf8"))
        if not re.match(r"^(load|save|records|backlog|settings)", frame["id"]):
            continue
        for item in frame["elements"]:
            name = item["path"].rsplit("/",1)[-1]
            if name == "PageIndicatorText":
                clearance = insets(item["bounds"], item["glyphBounds"])
                lines = item.get("lines")
                yield dict(capture=path.stem, check="Save/Load single-line page indicator",
                           hierarchy=item["path"], text=item["source"], lines=lines,
                           clearanceLTRB=clearance, passed=lines==1 and min(clearance)>=-1)
            elif "Focus" in name and any(s in frame["id"] for s in ("timeline-focus","timeline-last","archive-detail","archive-category-focus")):
                if item["bounds"]["width"] < 2 or item["bounds"]["height"] < 2:
                    continue
                clearance = insets(item["mask"], item["bounds"])
                yield dict(capture=path.stem,check="Records focus stroke viewport clearance",
                           hierarchy=item["path"], clearanceLTRB=clearance,passed=min(clearance)>=-1)


if __name__ == "__main__":
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("run",type=Path)
    args=parser.parse_args()
    print(json.dumps(list(scan(args.run)),ensure_ascii=False,indent=2))
