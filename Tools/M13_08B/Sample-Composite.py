"""Sample composited label and focus roles from original Player PNG and bounds."""
import argparse
import json
import re
from collections import Counter
from pathlib import Path

from PIL import Image

import importlib.util
helper = importlib.util.spec_from_file_location("slider_metrics", Path(__file__).with_name("Measure-Slider.py"))
metrics = importlib.util.module_from_spec(helper)
helper.loader.exec_module(metrics)


def box(bounds, height, pad=0):
    x, bottom, width, size = (bounds[key] for key in ("x", "y", "width", "height"))
    return (round(x) - pad, round(height - bottom - size) - pad,
            round(x + width) + pad, round(height - bottom) + pad)


def dominant(image, region):
    pixels = image.crop(region)
    colors = Counter(pixels.get_flattened_data())
    rgb, count = colors.most_common(1)[0]
    return dict(roi=region, rgb=rgb, occurrences=count)


def text_sample(image, entry):
    left, top, right, bottom = box(entry["glyphBounds"], image.height)
    if left < 3 or top < 4 or right > image.width - 3 or bottom > image.height - 4:
        return None
    if right - left < 8 or bottom - top < 6:
        return None
    region = (left, top, right, bottom)
    adjacent = [(left, top - 3, right, top), (left, bottom, right, bottom + 3)]
    neighboring = [dominant(image, r) for r in adjacent]
    # A neighboring bright border can overstate the background. Retain both sampled rows for visual review.
    background = max(neighboring, key=lambda sample: metrics.luminance(sample["rgb"]))
    histogram = Counter(image.crop(region).get_flattened_data())
    minimum = max(4, min(14, int((right - left) * (bottom - top) * .007)))
    colors = [(rgb, count) for rgb, count in histogram.items() if count >= minimum]
    if not colors:
        return None
    rgb, count = max(colors, key=lambda pair: metrics.luminance(pair[0]))
    return dict(measurement=metrics.measurement("text", dict(roi=region, rgb=rgb, occurrences=count),
                                               background, 4.5), adjacent=neighboring)


def focus_sample(image, entry):
    l, t, r, b = box(entry["bounds"], image.height)
    if l < 3 or t < 8 or r > image.width - 3 or b > image.height - 4 or r-l < 36 or b-t < 8:
        return None
    start, stop = round(l+(r-l)*.25), round(r-(r-l)*.25)
    candidates = [dominant(image, (start, y, stop, y + 1)) for y in range(t, t + 6)]
    foreground = max(candidates, key=lambda sample: metrics.luminance(sample["rgb"]))
    adjacent = [dominant(image, roi) for roi in [(start, t-8, stop, t-5), (start, t+9, stop, t+12)]]
    background = max(adjacent, key=lambda sample: metrics.luminance(sample["rgb"]))
    return dict(measurement=metrics.measurement("focus indicator", foreground, background, 3), adjacent=adjacent)


def scan(run):
    for json_path in sorted(run.glob("*_*.json")):
        png = json_path.with_suffix(".png")
        if not png.exists():
            continue
        frame = json.loads(json_path.read_text(encoding="utf8"))
        with Image.open(png) as source:
            image = source.convert("RGB")
        for entry in frame["elements"]:
            path = entry["path"]
            ending = path.rsplit("/", 1)[-1]
            if entry["source"] and re.search(r"Title|Subtitle|Description|Metadata|PageIndicatorText|Value|Speaker|Wordmark|StateText", ending):
                sample = text_sample(image, entry)
            elif ending in ("M13_Focus", "M1307_Focus", "M13_SwitchFocus"):
                sample = focus_sample(image, entry)
            else:
                continue
            if sample is not None:
                yield dict(capture=png.name, path=path, renderedSource=entry["source"],
                           status="REVIEW_CANDIDATE", **sample)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("run", type=Path)
    args = parser.parse_args()
    print(json.dumps(list(scan(args.run)), ensure_ascii=False, indent=2))
