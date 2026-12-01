# M13-05 Records validation report

Base: `7b8592710207fd96aceb5e4e5a9cab824e8cd41e` (verified origin/main). The implementation commit is identified by Git history; the final delivery commit includes this report.

## Automated verification

- Focused M13-05: 7 passed, 0 failed. The suite includes production scene wiring and projection-based gallery filtering and viewer shielding. Existing Records-focused run: 104 passed, 0 failed.
- Final unfiltered EditMode: 601 passed, 0 failed, 0 skipped; see [results](M13_Evidence/M13_05/editmode_full.json). This includes the existing Records, replay, MetaProgress, projection and M13 regression tests. It does not substitute for dedicated tests of every requested interaction and layout state.
- Windows x64 Player: succeeded, 0 errors, 488 warnings, `Builds/M13_05_Final/ProjectAllTime.exe`. Warning count matches the recorded M13-04 count; warning categories have not been compared individually.

## Production visual evidence

[Evidence index](M13_Evidence/M13_05/README.md) links the twelve production-scene captures. Actual 1280×720, 1600×900 and 1920×1080 Game View dimensions and advancing frames were checked for each set. All navigation was programmatic. A temporary MetaProgress repository provided limited actual unlocks; screenshots are not concept mockups. The licensed production Pretendard assets are used; representative Korean, Latin, punctuation and numerals are visible without missing glyphs in the captured states. Dynamic font atlas changes were excluded from the commit.

The three-pane structure, charcoal surfaces and teal/gold state treatments follow Direction B. Actual runtime data, a generic achievement badge and an omitted unauthorized scene image replace illustrative concept content. The timeline sequence retains existing row Replay controls and English runtime status labels; it does not reproduce the concept's decorative connected path. The archive baseline captures show the unlocked production document; the additional capture shows a locked selection. A synthetic long document was injected into the production view: its content height was 2123.32 units against a 518.8-unit viewport, and the programmatic bottom position was captured.

Representative rendered pixel pairs in the 1600×900 Achievements capture gave WCAG ratios: main title 11.56:1; card text 6.28:1; text on active tab 5.60:1; gold focused close outline against its adjacent surface 6.05:1. This is sampling, not a complete state-by-state contrast audit.

## Remaining verification and physical input

No standalone physical-input smoke test was performed. The following developer-controlled evidence is also incomplete: locked chapter and discovered-entry variants, physical wheel/keyboard scrolling of long Archive documents, gameplay bright/dark backgrounds, exhaustive selection and focus traversal, and a complete state-by-state contrast audit. The new focused tests do not individually cover every scenario listed in the request. These gaps are not represented as passes.

For physical smoke, use isolated Settings, SaveData and MetaProgress: open Records from Title; traverse all tabs by mouse and keyboard; open and dismiss an unlocked Gallery viewer and check focus; select a Timeline entry, start and cancel an eligible Replay; scroll and switch Archive documents; inspect unlocked, locked and secret Achievements; close to Title. Then open Records in New Game, close it and verify dialogue resumes without an extra advance; check Korean fonts and Save/Load. Confirm long text, wheel, scrollbar boundaries and visible focus at all three resolutions.

## M13-05 correction — interim, not ready for visual acceptance

PR #75 was converted to Draft because material implementation and developer-controlled verification remain. The correction adds visible-projection Timeline node/segment treatments with selected-detail Replay only in production, translates Timeline states, clears failed selection, resets Archive scroll, enlarges Gallery wells, distinguishes generic achievement badge states, and derives a progress fill from projections. A builder reapplication produced identical scene hashes after the badge idempotency correction; later builder edits require repeating that check.

Fresh focused M13-05 run: 10 passed, 0 failed. Fresh full EditMode summary: 604 passed, 0 failed, 0 skipped. The Unity Pipeline `test_status` response contains only 355 individual records despite the 604 summary; it is not a complete export and does not fulfill the inventory gate. Fresh Windows x64 build: succeeded, 0 errors, 488 warnings at `Builds/M13_05_Refined/ProjectAllTime.exe`. One Editor `eval` returned `Main thread operation timed out after 5000ms` during Play startup; inspection showed Editor playing and a bounded retry succeeded. One separate inspection `eval` timed out after 35000ms; status was ready and retry succeeded.

[Interim screenshots and before/after links](M13_Evidence/M13_05_Refined/README.md) show current progress and explicitly list the remaining visual and interaction gates. They use isolated MetaProgress and programmatic events, not physical input. Complete the remaining visual changes, multi-state/layout tests and complete per-test result export before treating this PR as review-ready. Physical standalone smoke remains a user gate and has not been run.

## Reference-parity work in progress

The current production scene incorporates a Timeline spine outside the selected row, neutral scene hero, pane and section headings, icon/tag tabs, cropped Gallery thumbnails, Archive pane insets, and original shield-shaped generic badge sprite. [Reference-parity captures and comparison index](M13_Evidence/M13_05_ReferenceParity/README.md) are from `VN_Main` using isolated temporary MetaProgress and programmatic navigation. No actual user progress repository was used for fixture writes; no before/after user-save hash was recorded. Actual review remains incomplete, including the state matrix, keyboard/wheel interactions, long document behavior, contrast measurements and further visual changes described in the index. Physical standalone input was not tested.

Latest Unity Pipeline summary after production changes: 604 passed, 0 failed, 0 skipped; the Pipeline reports only 355 individual entries, so this is not a complete inventory. Earlier focused run: 10/10 before the final card-position-only builder edit. Windows x64 Player build succeeded, 0 errors and 488 warnings, at `Builds/M13_05_ReferenceParity/ProjectAllTime.exe`. Unity Play startup eval initially reported a five-second main-thread timeout and succeeded on retry after checking the Editor state. PR remains Draft; this is not a complete reference-parity delivery.

## Memory Archive parity verification

Implementation commit `5d93dd25a4e9a71712980d383d2ee769fb50ad79` was verified in the production `VN_Main` scene with Unity 6000.3.21f1. The [final evidence index](M13_Evidence/M13_05_FinalParity/README.md) links the approved comparisons, measured deltas, 720p / 900p / 1080p captures, runtime fixtures and input observations. The five standard views passed the measured geometry gates at the three target sizes.

| Verification | Result |
|---|---|
| Focused Records EditMode | 11 passed, 0 failed, 0 skipped |
| Full unfiltered EditMode | 607 passed, 0 failed, 0 skipped. All 607 test cases were exported. |
| Windows x64 Player | Succeeded, 0 errors, 486 warnings |
| Builder reapplication | 341 Records transforms on each application. Two serialized anchored positions differed by less than 0.00004 Canvas units. |

[Focused NUnit XML](M13_Evidence/M13_05_FinalParity/focused_editmode.xml) · [Full NUnit XML](M13_Evidence/M13_05_FinalParity/full_editmode.xml) · [Windows build summary](M13_Evidence/M13_05_FinalParity/build_summary.json) · [Warning groups](M13_Evidence/M13_05_FinalParity/build_warning_groups.txt)

The build reported two fewer warnings than the historical 488. Its 486 warnings consist of 485 inference shader variant warnings and one Pipeline runtime-configuration warning. No Records compiler warnings appeared in the build report. The local Player is in `C:/Dev/m1305_final_parity_validation/Builds/M13_05_FinalParity`.

Focused Editor Input System Escape events closed the Gallery viewer and then Records in order. Windows pointer input moved the Archive scrollbar to the last line and the wheel moved the document upward. The production gameplay Cancel route preserved the current dialogue line and restored viewer-source focus. The [physical acceptance steps](M13_Evidence/M13_05_FinalParity/input_checks.md) remain for the user in the Windows Player.

## Final polish and Player reconciliation

The reported executable remains unidentified. Existing Player folders contained different packaged scene hashes. In the reviewed `VN_Main`, the standard rail geometry reproduced the approved design. The audit also found focus strokes extending 2.5 normalized units outside the masked row, which cropped their rounded edges.

Implementation `70e1535f49704fdc12198023ac4373143c3967f8` insets the focus strokes on Chapter Index and both Archive rails, reveals offscreen focused rows, and removes the redundant English chapter lock label. Fresh evidence covers 51 captures and 193 instantiated row checks, with no horizontal containment violations. [Final polish evidence](M13_Evidence/M13_05_FinalPolish/README.md)

Focused EditMode passed 15 of 15. Records regression passed 227 of 227. Unfiltered EditMode passed 611 of 611 with no failures or skips, and the raw XML contains all 611 cases. The initial result-file wait expired during the full run. The exporter subsequently completed that same run. [Full XML](M13_Evidence/M13_05_FinalPolish/full_editmode.xml)

The fresh Windows x64 Player is at `C:/Dev/project_all_time/Builds/M13_05_FinalPolish/ProjectAllTime.exe`. Unity reported zero errors and 486 warnings. All 204 copied Player files matched their source hashes. The isolated Editor verified keyboard focus movement, mouse selection, wheel and drag. Standalone Player launch and user acceptance are pending because the project’s path override applies only in the Editor. [Build manifest](M13_Evidence/M13_05_FinalPolish/build_manifest.json)
