# M13-05 Records final polish

## Reproduction and build provenance

PR #75 was Draft at `13c446c3c3fad69e089d77a9c3c66d221d26337c`. The isolated Editor's serialized `VN_Main` and builder matched that revision before the correction. `VN_Main` was the sole enabled build scene. The earlier Player folders in the normal checkout and the previously verified Player in the validation checkout had different packaged scene hashes. This makes an earlier Player plausible. The executable behind the reported screenshots remains unidentified. The screenshots were described in the task document and were unavailable as separate image files in this pass.

| Existing packaged scene | SHA-256 of ProjectAllTime_Data/level0 |
|---|---|
| `C:/Dev/project_all_time/Builds/M13_05_Final` | `5CE37C0971C829B40D46A379C369425A3D9974ACA53B6087F6431140217D239C` |
| `C:/Dev/project_all_time/Builds/M13_05_ReferenceParity` | `92A0550B631005E3963F31117AEB836A8774C7E6C903A37E91981C36F269FA12` |
| `C:/Dev/m1305_final_parity_validation/Builds/M13_05_FinalParity` | `A9A823D345170E2C7EA37FE35E9EDA65C9F3687C2EB6173BBD609A974790302A` |

The reviewed scene reproduced the current Memory Archive layout in normal states. Its focus image extended 2.5 normalized units past each side of the row at 900p, so the viewport mask cropped the focus stroke. The correction in `70e1535f49704fdc12198023ac4373143c3967f8` puts the stroke 2 units inside the Timeline chapter, Archive category and Archive entry cards. When focus moves to an offscreen item, the rail scrolls to reveal it. The Timeline chapter uses its existing Korean status and the redundant legacy lock label is gone. The production builder reapplied twice with 340 Records transforms each and subpixel serialization drift. [Builder run](builder_reapply.txt)

## Visual and input checks

- Fresh production Editor captures cover Timeline, Archive, Gallery and viewer, and Achievements at 720p, 900p and 1080p. The matrix also covers locked Archive entries, focused rails, Timeline overflow, long document scrolling, and the document switch to the top. [Capture run](capture_run.txt)
- Checked 193 instantiated chapter, category and entry rows across 51 captures. There were zero horizontal containment or active focus and selection surface violations. JSON records row children, viewport and scrollbar coordinates. A row crossing a top or bottom viewport edge is marked as vertically partial. [Geometry audit](rail_geometry.json)
- The 900p side-by-side crops are unscaled. The reviewed Archive entry crop records selection. The corrected crop additionally shows keyboard focus after the view rebinding. [Chapter](Crop_Timeline_ChapterFocus_900.png) · [Category](Crop_Archive_CategoryFocus_900.png) · [Entry](Crop_Archive_Locked_Focus_900.png)
- The eight-chapter fixture runs through the production binding path in memory. The final focused row is fully visible at 720p and 900p. At the scroll bottom, the final row and guidance are both visible. [900p last focused row](Fixture_Timeline_RailLastFocus_900.png) · [900p bottom and guidance](Fixture_Timeline_RailBottom_900.png)
- The capture driver checks active TMP meshes for the replacement square. Play Mode fixture writes used `C:/Dev/m1305_final_parity_validation/Temp/isolated-progress-polish-release` for Settings, SaveData and MetaProgress. The test runner supplies its own temporary roots. The normal save directories were outside the harness. [Capture driver](capture_matrix.cs)

## Regression, input and Windows delivery

| Check | Result |
|---|---|
| [Focused EditMode](focused_editmode.xml) | 15 passed, 0 failed, 0 skipped |
| [Records regression](records_regression.xml) | 227 passed, 0 failed, 0 skipped |
| [Full unfiltered EditMode](full_editmode.xml) | 611 passed, 0 failed, 0 skipped. XML contains all 611 cases. |
| Windows x64 Player | Unity 6000.3.21f1, 0 errors, 486 warnings, matching the historical count |
| Packaged file integrity | 204 files matched between build output and delivery, including the EXE, UnityPlayer.dll and Player data |
| Standalone Player launch | Pending. The repository isolation override is compiled only for the Editor. |

A Windows click focused the first chapter fixture. A held Input System DownArrow event advanced focus to the eighth row and brought it fully into view. Native scrollbar drag restored the top, and the wheel moved the rail back down. The unfiltered tests cover modal ownership, Replay permission and return, nested Gallery shielding and focus, Archive reset, and Cancel without dialogue advancement. [Editor input log](input_editor.txt)

The full-run result watcher expired before export. The same run subsequently completed and wrote a fresh 611-case XML. The earlier capture request also hit a Pipeline main-thread timeout. After retry, the final capture driver completed, including its glyph and geometry checks.

The owner-facing build is `C:/Dev/project_all_time/Builds/M13_05_FinalPolish/ProjectAllTime.exe`. Verify the executable and packaged scene with the [manifest](build_manifest.json). Warning categories are recorded in [build warnings](build_warning_groups.txt).

For physical acceptance, launch the executable from that exact folder. Open Records, check all edges of the selected and focused Chapter Index and Archive cards, then open a locked Archive entry and verify the lock icon, heading and explanation. Move focus along a rail, scroll with the wheel and drag the thumb where a scroll track appears. In Gallery, press Escape once to close the viewer and once more to close Records. During dialogue, verify that closing Records leaves the current line in place.
