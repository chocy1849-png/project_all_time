"""Measure the strongest continuous stripe of the Master slider track and its thumb."""
import argparse
import json
from collections import Counter
from pathlib import Path

from PIL import Image


def luminance(rgb):
    def linear(component):
        value = component / 255
        return value / 12.92 if value <= .04045 else ((value + .055) / 1.055) ** 2.4

    return sum(weight * linear(value) for weight, value in zip((.2126, .7152, .0722), rgb))


def measurement(role, foreground, background, criterion):
    first, second = sorted((luminance(foreground["rgb"]), luminance(background["rgb"])))
    ratio = (second + .05) / (first + .05)
    return dict(role=role, foreground=foreground, background=background,
                ratio=ratio, criterion=criterion, passed=ratio >= criterion)


def scan(run):
    for png in sorted(run.glob("settings-audio-min_*.png")):
        if png.name.endswith(".background.png"):
            continue
        frame = json.loads(png.with_suffix(".json").read_text(encoding="utf-8"))
        with Image.open(png) as source:
            image = source.convert("RGB")
        track = next(e["bounds"] for e in frame["elements"] if e["path"].endswith("MasterSlider/M13_Slider_Visual/Track"))
        handle = next(e["bounds"] for e in frame["elements"] if e["path"].endswith("MasterSlider/M13_Slider_Visual/Handle Slide Area/Handle"))
        y = round(image.height - track["y"] - track["height"] / 2)
        x = round(track["x"] + track["width"] / 2)
        half = round(track["width"] * .2)

        def row(at):
            color, count = Counter(image.getpixel((i, at)) for i in range(x - half, x + half)).most_common(1)[0]
            return dict(rgb=color, roi=[x - half, at, x + half, at + 1], matches=count, samples=2 * half)

        stripes = [row(at) for at in range(y - 8, y + 9)]
        background = row(y - 14)
        stripe = max(stripes, key=lambda entry: luminance(entry["rgb"]))
        inner_rail = row(y)
        handle_x = round(handle["x"] + handle["width"] / 2)
        handle_y = round(image.height - handle["y"] - handle["height"] / 2)
        roi = [handle_x - 2, handle_y - 12, handle_x + 3, handle_y - 5]
        color, count = Counter(image.crop(roi).get_flattened_data()).most_common(1)[0]
        thumb = dict(rgb=color, roi=roi, matches=count, samples=35)
        yield dict(file=png.name, width=image.width, method="sRGB screenshot. Track ROI is 40% of rail width. Compare modal group surface, interior rail and brightest continuous rail-boundary row. Thumb uses a solid interior ROI.",
                   measures=[measurement("track boundary on group surface", stripe, background, 3),
                             measurement("thumb on interior rail", thumb, inner_rail, 3),
                             measurement("thumb on group surface", thumb, background, 3)])


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("run", type=Path)
    args = parser.parse_args()
    print(json.dumps(list(scan(args.run)), indent=2))
