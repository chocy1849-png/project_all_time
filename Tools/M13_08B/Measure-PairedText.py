"""Measure actual text composites against matched text-free frame pixels."""
import argparse
import importlib.util
import json
import math
from collections import Counter
from pathlib import Path

from PIL import Image

helper = importlib.util.spec_from_file_location("slider_metrics", Path(__file__).with_name("Measure-Slider.py"))
metrics = importlib.util.module_from_spec(helper)
helper.loader.exec_module(metrics)


def text_layer(scenario, path):
    if scenario.startswith("settings"): return "/SettingsModal/" in path
    if scenario.startswith("records-gallery-viewer"): return "/M13_ViewerCard/" in path
    if scenario.startswith("records"): return "/RecordsModal/" in path
    if scenario.startswith("save-overwrite"): return "/ConfirmBox/" in path
    if scenario.startswith(("save","load")): return "/SaveLoadModal/" in path
    if scenario.startswith("backlog"): return "/BacklogModal/" in path
    if scenario.startswith(("gameplay-menu","common-pressed")): return "/InGameMenu/" in path
    if scenario.startswith(("title-quit","gameplay-return")): return "/Confirm" in path
    return True


def region(rect, mask, width, height):
    l=max(0, int(math.ceil(max(rect['x'],mask['x']))))
    r=min(width, int(math.floor(min(rect['x']+rect['width'],mask['x']+mask['width']))))
    t=max(0, int(math.ceil(height-min(rect['y']+rect['height'],mask['y']+mask['height']))))
    b=min(height,int(math.floor(height-max(rect['y'],mask['y']))))
    return l,t,r,b


def scan(run):
    for bg_path in sorted(run.glob("*.background.png")):
        base=bg_path.name.removesuffix(".background.png")
        frame=json.loads((run/(base+".json")).read_text(encoding="utf-8"))
        with Image.open(bg_path) as bg_file, Image.open(run/(base+".png")) as fg_file:
            bg,fg=bg_file.convert('RGB'),fg_file.convert('RGB')
        for element in frame["elements"]:
            if not element["source"] or not text_layer(frame["id"],element["path"]):
                continue
            roi=region(element["glyphBounds"],element["mask"],*fg.size)
            if roi[2]<=roi[0] or roi[3]<=roi[1]:
                continue
            old=fg.crop(roi).get_flattened_data()
            new=bg.crop(roi).get_flattened_data()
            pairs=Counter((a,b) for a,b in zip(old,new) if max(abs(x-y) for x,y in zip(a,b)) >= 18)
            if not pairs:
                continue
            repeated=[(a,b,n) for (a,b),n in pairs.items() if n>=3]
            candidates=repeated or [(a,b,n) for (a,b),n in pairs.items()]
            def measure(triple):
                first, second = sorted(metrics.luminance(color) for color in triple[:2])
                return (second+.05)/(first+.05)
            color=element.get("color", {})
            nominal=tuple(round(color.get(channel,1)*255) for channel in "rgb")
            solid=[pair for pair in candidates if max(abs(a-b) for a,b in zip(pair[0],nominal)) <= 10]
            fg_rgb,bg_rgb,count=min(solid,key=measure) if solid else max(candidates,key=measure)
            observed=measure((fg_rgb,bg_rgb,count))
            yield dict(capture=base+".png", pairedBackground=bg_path.name, path=element["path"],
                       source=element["source"], roi=roi, textRGB=fg_rgb, backgroundRGB=bg_rgb,
                       repeats=count, ratio=observed, floor=4.5,
                       authoredColor=element.get("color"), inheritedAlpha=element.get("inheritedAlpha"),
                       actionable=not element.get("hasSelectable") or element.get("interactable"),
                       result="SOURCE_COLOR_INTERIOR" if solid else "THIN_OR_TINTED_TEXT_REVIEW")


if __name__=="__main__":
    arg=argparse.ArgumentParser(description=__doc__)
    arg.add_argument("run",type=Path)
    args=arg.parse_args()
    print(json.dumps(list(scan(args.run)),indent=2,ensure_ascii=False))
