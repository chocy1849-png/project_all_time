# M13-06 Backlog UI validation

M13-06 Direction B is installed in production `VN_Main` and has a verified Windows x64 package. Owner visual and physical Player acceptance is pending. The implementation and binary revision is [1634934](https://github.com/chocy1849-png/project_all_time/commit/1634934f9bd6c8216671f5a46eb3775df648631e).

## Baseline and references

`origin/main` was verified at [6a3cc89](https://github.com/chocy1849-png/project_all_time/commit/6a3cc89d63ff6f43432299fe02b8018bd066321c), including the [PR #75 merge](https://github.com/chocy1849-png/project_all_time/commit/14dc97cd1dc6842eb401fd692d5ac522c31d0cf0). The legacy reader was captured at 1600×900 through the production Quick Control after New Game, using the 12-entry fixture in isolated Editor storage. The baseline had 611 passing EditMode tests. [Legacy capture](M13_Evidence/M13_06/actual/Legacy_Backlog_900.png) · [Baseline NUnit XML](M13_Evidence/M13_06/baseline_editmode.xml)

The approved design package is in `Docs/DesignReferences/M13_06_Backlog_Concept/`. The original ZIP SHA-256 is `a35a390167af1fdea0b80b91a05e982347e36b23c8e3a3db5b29f53277990fe9`. The first 900p production review found square edges, an overly bright backdrop and a short latest row. The final pair records the rounded surfaces, darker production backdrop, and corrected height. [Concept overview](../DesignReferences/M13_06_Backlog_Concept/DESIGN_OVERVIEW.md) · [Canonical HTML](../DesignReferences/M13_06_Backlog_Concept/M13_06_Backlog_Concept.html) · [900p comparison](M13_Evidence/M13_06/comparison/Latest_900.png)

## Design mapping

| Feature | Result |
|---|---|
| Shell and header | PASS. Normalized shell bounds are 78, 38, 1444, 823. The fine gold rim, gradient matte, teal speech mark, eyebrow, title, subtitle and 44px close target follow the approved composition. [Header detail](M13_Evidence/M13_06/crops/header.png) |
| Reader and columns | PASS. Reader bounds are 111, 171, 1378, 594. The labels align at x=144 and x=342. The true occurrence count includes narration and repeated IDs. [Latest comparison](M13_Evidence/M13_06/comparison/Latest_900.png) |
| Row hierarchy | PASS. Gold speaker and short rule, muted narration, readable body, subtle dividers and no row input targets. The final occurrence alone uses the bordered teal surface, accent stripe and tag. [Columns](M13_Evidence/M13_06/crops/speaker_body.png) · [Latest tag](M13_Evidence/M13_06/crops/latest_tag.png) |
| Long and mixed-script text | PASS. The 900p fixture measures 1,192px of scroll content against the 1,193px reference. The sampled production line baselines are approximately 38px apart. Word boundaries are preserved for Korean text when they fit, explicit newlines survive, and the source remains unchanged. The tall-row captures show both endpoints at all three resolutions. [Long wrap](M13_Evidence/M13_06/crops/long_wrap.png) · [Tall start](M13_Evidence/M13_06/actual/Tall_Top_900.png) · [Tall end](M13_Evidence/M13_06/actual/Tall_Bottom_900.png) |
| Scroll lane and state | PASS. Viewport is 1286px wide at all three normalized resolutions, including hidden rail cases. The independent 36px lane contains the 8px track and 16px thumb. Focused test covers the 48px minimum at 400 rows and both endpoints. Latest fixture content is 964px and its last tag reaches the viewport bottom. [Rail](M13_Evidence/M13_06/crops/rail_thumb.png) · [Last row](M13_Evidence/M13_06/crops/last_row.png) |
| Footer and controls | PASS. The status reflects true position. The jump controls have direction marks, endpoint availability and inset focus. Return and X route through the modal owner. [Status and buttons](M13_Evidence/M13_06/crops/footer.png) · [Focused button](M13_Evidence/M13_06/crops/footer_focus.png) |
| Short and empty states | PASS. Header, columns, scroll reserve and footer stay fixed. Empty state uses the centered speech mark and authored copy. Both jumps are disabled when the log fits. [Short](M13_Evidence/M13_06/comparison/Short_900.png) · [Empty](M13_Evidence/M13_06/comparison/Empty_900.png) |
| Bright and dark art | PASS. The fixtures use the authored kitchen and storage backgrounds through the production presenter. The transparent dimmer preserves the scene beneath the opaque reading surfaces. The source package's reconstructed background crops are documentation assets. [Dark](M13_Evidence/M13_06/comparison/Dark_900.png) |
| Geometry and contrast | PASS for the sampled targets. Thirty-two matrix captures cover 236 row instances and 498 rendered row-label bounds. The audit found zero containment failures. Sampled body contrast is 11.62:1, speaker 7.38:1, latest tag 6.81:1, return copy 5.03:1, thumb/track 3.49:1 in the standard bright state and inset gold focus 7.19:1 against the footer. [Audit](M13_Evidence/M13_06/geometry_audit.json) |

The comparison set contains all ten supplied PNG matches and eight supplemental same-size HTML pairs. Production reports the real scene background and removes the HTML state selector and mock copy. Unity's Pretendard meshes and the browser's platform text rasterization produce small glyph-shape and antialiasing differences. Geometry JSON records actual glyph bounds, font and line positions.

## Input and session behavior

Windows desktop input reached the real Editor Game View. Mouse clicks opened the real story Backlog, selected the reading viewport, moved between endpoints via First and Latest, closed via X and Return, and reopened at latest. Wheel and native pointer drag moved the overflow fixture. After close the same dialogue occurrence remained active and Quick Control focus was restored. The desktop automation helper's short PageDown and Escape presses were inconclusive. Input System key states held across frames passed PageUp, PageDown, Home, End, Tab, Up, Enter, and Escape, including correct focus after a jump. Underlying Save, Load, Auto, Skip and Next were blocked, and Settings and Records ownership requests were rejected. The existing quick-control regression covers opening and closing Backlog during an active option state. [Desktop input](M13_Evidence/M13_06/desktop_input.txt) · [Input System trace](M13_Evidence/M13_06/input_editor.txt) · [Storage isolation](M13_Evidence/M13_06/isolation_audit.md)

The 400-row Editor stress fixture retained one pooled row per occurrence. After caching stable row measurements, the final run took 569ms to expand an existing pool to 400, 16.5–19.6ms to reopen, and 160ms for 50 wheel dispatches with synchronous canvas flushes. A legacy Editor run measured 248ms, 2.1–2.8ms and 12.8ms respectively. These are material Editor regressions on extreme histories. The runs were not a controlled Player benchmark. The final cold expansion increased process managed heap use by 60.6MB. Warm reopens changed managed heap use by 0–4KiB each. Heap deltas are a separate measure from per-operation allocation. [Production stress](M13_Evidence/M13_06/stress_production.json) · [Legacy stress](M13_Evidence/M13_06/stress_legacy.json)

## Tests

| Run | Passed | Failed | Skipped | Inconclusive |
|---|---:|---:|---:|---:|
| [Clean baseline](M13_Evidence/M13_06/baseline_editmode.xml) | 611 | 0 | 0 | 0 |
| [Focused M13-06](M13_Evidence/M13_06/focused_editmode.xml) | 4 | 0 | 0 | 0 |
| [Session, modal, shared controls, fonts, Save/Load and Records regression](M13_Evidence/M13_06/regression_editmode.xml) | 324 | 0 | 0 | 0 |
| [Full unfiltered final EditMode](M13_Evidence/M13_06/full_editmode.xml) | 615 | 0 | 0 | 0 |

The first full run passed 614 of 615. The remaining M11 case asserted a superseded Backlog transform path and its old fill and text colors. Its Quick Control and dialogue-marker assertions stayed intact. The Backlog assertions now check production viewport and rail composition, stable clearance, clipping, and the approved rim and speaker style. The full rerun passed with all 615 NUnit cases present. Unity discovered zero PlayMode tests. The capture and input harnesses ran in Editor Play Mode. [First run](M13_Evidence/M13_06/first_full_editmode.xml) · [PlayMode discovery](M13_Evidence/M13_06/playmode_discovery.json)

## Windows x64 delivery

Unity 6000.3.21f1 built the only enabled scene, `VN_Main`, from the identified clean Git checkout. Unity BuildReport recorded 0 errors and 486 warnings, equal to the historical M13-05 BuildReport total. The compiler and shader warning groups and CLI licensing notices are recorded separately. All 205 staged files matched at delivery by relative path, byte size and SHA-256. Both executable and engine DLL are x86-64 PE binaries. [Build report](M13_Evidence/M13_06/build_report.json) · [Warning groups](M13_Evidence/M13_06/build_warning_groups.txt) · [Manifest](M13_Evidence/M13_06/build_manifest.json)

Owner-facing executable is `C:\Dev\project_all_time\Builds\M13_06_Backlog\ProjectAllTime.exe`. The Player launch and physical acceptance are pending because the storage override is compiled only for Editor. Owner steps are in the evidence index. [Evidence index and acceptance steps](M13_Evidence/M13_06/README.md)
