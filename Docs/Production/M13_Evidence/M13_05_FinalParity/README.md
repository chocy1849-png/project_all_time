# M13-05 Records visual parity evidence

Captured in the production `VN_Main` scene with Unity 6000.3.21f1. All five standard views use the same authored scene and normal Records projection and binding code. The approved references are the Direction B Memory Archive HTML and original PNG package. The HTML export records stage-relative bounds and computed styles at 1600 × 900. The [runtime delta table](measured_deltas.md) uses the task's shared footer reservation and 1600 × 900 coordinate space.

| Gate | Measured result | 720 / 900 / 1080 | 900 comparison and overlay |
|---|---|---|---|
| Timeline | PASS for normal-state geometry. The chapter card measures 235 × 139 and the spine sits outside the selected surface. | [720](Timeline_720.png) · [900](Timeline_900.png) · [1080](Timeline_1080.png) | [Comparison](Compare_Timeline_900.jpg) · [Overlay](Overlay_Timeline_900.png) |
| Gallery | PASS for normal-state geometry. Six equal cards fit above the footer and locked cards retain their centered lock and generic caption. | [720](Gallery_720.png) · [900](Gallery_900.png) · [1080](Gallery_1080.png) | [Comparison](Compare_Gallery_900.jpg) · [Overlay](Overlay_Gallery_900.png) |
| Gallery viewer | PASS for normal-state geometry. The overlay fills the stage and the centered 880-wide dialog contains the 836 × 470 CG and two close controls. | [720](Gallery_Viewer_720.png) · [900](Gallery_Viewer_900.png) · [1080](Gallery_Viewer_1080.png) | [Comparison](Compare_Gallery_Viewer_900.jpg) · [Overlay](Overlay_Gallery_Viewer_900.png) |
| Archive | PASS for normal-state geometry. Columns measure 250 / 340 / 762 and the reader uses a continuous document flow. | [720](Archive_720.png) · [900](Archive_900.png) · [1080](Archive_1080.png) | [Comparison](Compare_Archive_900.jpg) · [Overlay](Overlay_Archive_900.png) |
| Achievements | PASS for normal-state geometry. The stats and progress bar share the collection panel and all four cards fit within the measured grid. | [720](Achievements_720.png) · [900](Achievements_900.png) · [1080](Achievements_1080.png) | [Comparison](Compare_Achievements_900.jpg) · [Overlay](Overlay_Achievements_900.png) |

## State coverage

- Timeline [discovered selection](Timeline_Discovered_900.png), [focus](Timeline_Focus_900.png), [locked chapter fixture](Fixture_Timeline_Locked_900.png), and [long, empty chapter fixture](Fixture_Timeline_Empty_900.png). The fixture uses a temporary Timeline catalog and the production view. At 720p, [locked](Fixture_Timeline_Locked_720.png) and [empty](Fixture_Timeline_Empty_720.png) were captured with the same binding path. The production catalog has one chapter and its locked visibility flag is off. The first completed scene has no related CG mapping, so the hero uses a neutral memory well.
- Gallery [unlocked filter](Gallery_Unlocked_900.png), [locked filter](Gallery_Locked_900.png), and [empty filter](Gallery_Zero_900.png). Locked activation is N/A under the existing disabled-card policy. More than six Gallery cards are N/A for the current six-entry production catalog. The Gallery uses 210.5-unit cards to keep two rows and the footer visible at 16:9.
- Archive [people](Archive_People_900.png), [locked](Archive_Locked_900.png), and a mixed Korean and Latin fixture [top](Fixture_ArchiveLong_Top_900.png), [wheel](Fixture_ArchiveLong_Wheel_900.png), [middle](Fixture_ArchiveLong_Middle_900.png), [bottom](Fixture_ArchiveLong_Bottom_900.png), and [switch to a real document](Archive_DocumentSwitch_900.png). The fixture uses the production document binder with an isolated synthetic projection. The shorter real document returned to its top content anchor after switching. The long fixture was also captured at 720p [top](Fixture_ArchiveLong_Top_720.png) and [bottom](Fixture_ArchiveLong_Bottom_720.png).
- Achievements [zero progress](Achievements_ZeroProgress_900.png), [ordinary locked detail fixture](Fixture_Achievement_NormalLocked_900.png), and [secret](Achievement_Secret_900.png). The ordinary-locked detail uses the production detail binder with a synthetic safe projection. A zero-entry or extended production collection is N/A for the present four-entry catalog.
- The production QuickControl entry was exercised during gameplay on the [dark opening](Gameplay_Dark_900.png) and [bright kitchen](Gameplay_Bright_900.png). See [input checks](input_checks.md) for the distinction between UI dispatch, controller routing, and physical input.

## Measurement and reproduction

- [Reference geometry](reference_geometry.json), [runtime 720](runtime_geometry_720.json), [runtime 900](runtime_geometry_900.json), [runtime 1080](runtime_geometry_1080.json), [frame log](capture_run.txt), and [contrast samples](contrast.md). The runtime dumps use screen-space world corners after layout and frame advancement.
- The baseline was measured and captured at 1600 × 900 in isolated copies of reviewed commit 9cf527b. The full-resolution capture followed frame 6164 in the reviewed checkout. [Baseline geometry](baseline_timeline_geometry_900.json) · [900p capture](Baseline_Timeline_900.png) · [Earlier downsample](Baseline_Timeline_720.png)
- The [capture driver](capture_matrix.cs) runs in the isolated Editor through Pipeline's `eval_file`. Before opening Play Mode, point `PROJECT_ALL_TIME_TEST_ROOT` to a fresh directory under the isolated checkout's `Temp`. The recorded run used `C:/Dev/m1305_final_parity_validation`. The driver verifies the SaveData root and seeds only the isolated MetaProgress service. The three repositories honor the process-scoped override. The user's data directories were left outside the test harness. No user-data hash was collected.
- Two consecutive editor builder applications produced 341 Records transforms each. The serialized semantic diff contained two subpixel anchored-position changes below 0.00004 Canvas units. [Builder replay and diff](builder_reapply.txt)
- Use the [XML export callback](test_xml_export.cs) in the isolated checkout's Editor assembly to reproduce raw NUnit result export. Its registration survives domain reloads during EditMode tests that enter Play Mode.


## Regression and build

The verified implementation commit is `5d93dd25a4e9a71712980d383d2ee769fb50ad79`. Focused Records EditMode passed 11 of 11. Full unfiltered EditMode passed 607 of 607 with complete result inventory. Windows x64 succeeded with 0 errors and 486 warnings, compared with 488 in the historical build. User visual and physical acceptance remains pending in Draft PR #75.

[Focused XML](focused_editmode.xml) · [Full XML](full_editmode.xml) · [Windows build](build_summary.json) · [Warning groups](build_warning_groups.txt)
