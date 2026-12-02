# M13-06 Backlog evidence

The Windows x64 Player was built from [1634934](https://github.com/chocy1849-png/project_all_time/commit/1634934f9bd6c8216671f5a46eb3775df648631e) with Unity 6000.3.21f1. The evidence commit follows that build revision.

| Check | Evidence |
|---|---|
| Validation report | [Design mapping, inputs, performance and release status](../../M13_BACKLOG_UI_VALIDATION_REPORT.md) |
| Reference authority | [Approved package](../../../DesignReferences/M13_06_Backlog_Concept/DESIGN_OVERVIEW.md) · [HTML](../../../DesignReferences/M13_06_Backlog_Concept/M13_06_Backlog_Concept.html) · [browser checks](reference_browser.json) |
| Actual Game View | [Raw captures](actual/) · [Legacy at 900p](actual/Legacy_Backlog_900.png) · [Real dialogue Quick Control](actual/Gameplay_Open_900.png) |
| Parity | [Same-size pairs](comparison/) · [1:1 details](crops/) · [capture run](capture_run.txt). Reference left, production Game View right. |
| Geometry and fonts | [32 state files](geometry/) · [containment, glyph and contrast audit](geometry_audit.json) |
| Tests | [Clean baseline, 611 passes](baseline_editmode.xml) · [four focused passes](focused_editmode.xml) · [324 regression passes](regression_editmode.xml) · [615 full passes](full_editmode.xml) |
| Initial full run | [Superseded M11 layout assertion and 614 passing cases](first_full_editmode.xml) |
| Input and isolation | [Windows mouse and keyboard attempt](desktop_input.txt) · [Input System and EventSystem actions](input_editor.txt) · [storage audit](isolation_audit.md) |
| Reproduction | [Editor matrix](capture_matrix.cs) · [input driver](input_driver.cs) · [stress driver](stress_driver.cs) · [browser driver](reference_driver.mjs) · [comparison and geometry audit](collect_evidence.py) · [builder reapply](builder_reapply.txt) |
| Windows package | [Unity BuildReport](build_report.json) · [warning groups](build_warning_groups.txt) · [Unity CLI provenance](unity_provenance.json) · [205-file SHA-256 manifest](build_manifest.json) |

The test harness uses `VN_Main` in Play Mode with the production Backlog hierarchy and session owner. The captures named Latest, Top, Short, Empty, Long and Dark use the approved fixture copy and original production background assets. Tall, Focus, Hover, Rail Drag and Intermediate extend that fixture. Gameplay Open, Closed and Reopened use unseeded story history. ScreenCapture writes the composited Game View at the requested resolution after frame progression. The browser comparison left sides are supplied PNGs or supplemental renders of the supplied HTML.

To reproduce, set `PROJECT_ALL_TIME_TEST_ROOT` to a fresh temporary directory in the Editor process before entering Play Mode. Select the production `VN_Main` as the play-start scene and open a New Game. At 1600×900, open Backlog through the Quick Control to capture the real first occurrence, then run `capture_matrix.cs` with the Unity Pipeline `eval_file` command. Run the input driver on the matrix's overflow fixture and then run the stress driver. The fixture only changes the in-memory Backlog. Run `collect_evidence.py <implementation-sha>` from the project root after rendering supplementary HTML states. Use an independent Edge profile at the development-tools address in the reference driver.

## Owner acceptance

Launch `C:\Dev\project_all_time\Builds\M13_06_Backlog\ProjectAllTime.exe`. Confirm the build identity JSON in the same folder names commit `1634934f9bd6c8216671f5a46eb3775df648631e`. Progress through enough dialogue to overflow the log. Open Backlog from the dialogue Quick Control. Check that it shows the newest line, wheel and drag reach both ends, First and Latest update their availability, and Korean/English lines and speaker names remain readable. Check keyboard focus, PageUp/PageDown, Escape, X and Return. Confirm that the same line or choice remains active after close and that reopen starts at the latest occurrence. When a short or empty history is available, confirm that it stays the same width without the rail. The PR stays Draft for this acceptance.
