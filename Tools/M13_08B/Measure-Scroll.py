"""Verify composited scrollbar thumb contrast in representative production tracks."""
import argparse
import importlib.util
import json
from pathlib import Path

from PIL import Image

helper = importlib.util.spec_from_file_location("slider_metrics", Path(__file__).with_name("Measure-Slider.py"))
metrics = importlib.util.module_from_spec(helper)
helper.loader.exec_module(metrics)


def sample(image, box, vertical_fraction):
    x = round(box["x"] + .5 * box["width"])
    y = round(image.height - box["y"] - vertical_fraction * box["height"])
    return dict(rgb=image.getpixel((x, y)), point=[x, y])


def scan(run):
    routes = [
        ("backlog-last", "ScrollView/Rail/Thumb", "ScrollView/Rail/Track"),
        ("backlog-scrollbar-hover", "ScrollView/Rail/Thumb", "ScrollView/Rail/Track"),
        ("records-timeline-last", "M13_VerticalScrollbar/SlidingArea/Handle", "EntryScroll/M13_VerticalScrollbar"),
        ("records-archive-long-end", "M13_VerticalScrollbar/SlidingArea/Handle", "M13_VerticalScrollbar"),
    ]
    for width in (1280, 1600, 1920):
        for route, handle_path, track_path in routes:
            metadata = run / f"{route}_{width}.json"
            if not metadata.exists():
                continue
            frame = json.loads(metadata.read_text(encoding="utf8"))
            elements = frame["elements"]
            handle = next((e["bounds"] for e in elements if e["path"].endswith(handle_path)), None)
            track = next((e["bounds"] for e in elements if e["path"].endswith(track_path)), None)
            if handle is None or track is None:
                continue
            # At the bottom endpoint the top of the rail remains unoccupied.
            with Image.open(metadata.with_suffix(".png")) as original:
                image = original.convert("RGB")
            foreground = sample(image, handle, .5)
            background = sample(image, track, .96)
            yield dict(capture=metadata.with_suffix(".png").name,
                       method="Direct sRGB screenshot samples at thumb center and unoccupied top of track",
                       measurement=metrics.measurement("scrollbar thumb against track", foreground, background, 3))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("run", type=Path)
    args = parser.parse_args()
    print(json.dumps(list(scan(args.run)),indent=2))
