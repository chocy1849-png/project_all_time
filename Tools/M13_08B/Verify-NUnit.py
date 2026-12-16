"""Validate NUnit exports and retain original per-case XML with profile paths redacted."""
import argparse
import json
import os
import re
import xml.etree.ElementTree as ET
from pathlib import Path


def inventory(root):
    cases = root.findall(".//test-case")
    names = [case.attrib["fullname"] for case in cases]
    assert len(names) == len(set(names)) == int(root.attrib["total"])
    return {case.attrib["fullname"]: (case.attrib["id"], case.attrib["result"]) for case in cases}


def save_xml(source, target):
    original = source.read_text(encoding="utf-8-sig")
    profile = re.compile(re.escape(os.environ["USERPROFILE"]).replace(r"\\", r"[\\/]"), re.I)
    cleaned = profile.sub("&lt;USERPROFILE&gt;", original)
    root = ET.fromstring(original)
    new_root = ET.fromstring(cleaned)
    assert root.attrib == new_root.attrib and inventory(root) == inventory(new_root)
    target.write_text(cleaned, encoding="utf-8")
    return root


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("full", type=Path)
    parser.add_argument("focused", type=Path)
    parser.add_argument("out", type=Path)
    args = parser.parse_args()
    a = ET.parse(args.out.parent / "A" / "post-editmode.xml").getroot()
    baseline = inventory(a)
    full = save_xml(args.full, args.out / "full-editmode.xml")
    focused = save_xml(args.focused, args.out / "focused-editmode.xml")
    tested = inventory(full)
    regressions = sorted(name for name in baseline if name not in tested or tested[name][1] != "Passed")
    additions = sorted(tested.keys() - baseline.keys())
    assert not regressions
    print(json.dumps({
        "baseline": len(baseline), "full": full.attrib, "focused": focused.attrib,
        "retained": len(baseline), "additions": additions,
        "changedCaseIds": sum(baseline[name][0] != tested[name][0] for name in baseline),
    }, indent=2, ensure_ascii=False))
