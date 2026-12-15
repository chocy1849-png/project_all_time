# M13-07 Title and Menu Validation

Development checkpoint on feat/m13-07-title-ingame-menu-redesign, based on 7ee2cfadfbaeaa228f67c52fbc4817b7a9264aae. Unity 6000.3.21f1, VN_Main. Action bindings remain on VNTitleFlowController. Production art uses bg_family_kitchen_morning.png. The provisional tagline is omitted.

[900p production captures](M13_Evidence/M13_07/README.md) use synthetic inputs and isolated Settings, SaveData and MetaProgress. Return cancellation restored focus to the invoking title button. The repeated scene builder application produced identical SHA-256 A00F1B78EE3E4FB80ED98B011E45571996E039511DA10C29E0FEDA7A1421EAF6.

Focused results: M13-07 1/1, M12 Title Integration 11/11. Fresh full EditMode summary: 618 passed, 0 failed, 0 skipped. Pipeline returned 355 individual records, so this summary is not the complete test inventory.

900p contrast samples use common bright glyph-interior RGB values inside each text crop against a nearby flat background, with sRGB relative luminance. Ivory 237/234/227 on active New Game 64/104/99 measured 5.17:1. On Load 39/42/49 it measured 11.96:1. The Quit and Pause headings on 42/46/50 measured 11.38:1. These are local samples. Additional logo, focus, disabled-state and bright gameplay checks remain.

Remaining developer work includes approved-reference geometry and interaction comparisons, missing state/size captures, complete test export and final build provenance. Physical Player input is pending.

## Windows x64 build

- Implementation commit: b057921c3193e1d940f4f15f652d33de31427aa9
- Unity: 6000.3.21f1
- Production scene SHA-256: A00F1B78EE3E4FB80ED98B011E45571996E039511DA10C29E0FEDA7A1421EAF6
- Executable SHA-256: 48EFAB523AA684C653BD1254A6962D3410127B5C02DC1310F6F16F4810666556
- Executable timestamp UTC: 2026-12-02T06:36:01.5852716Z
- Build result: succeeded, 0 errors, 487 warnings
- Output: Builds/M13_07_TitleMenu/ProjectAllTime.exe
- Package: 203 files in [SHA-256 manifest](M13_Evidence/M13_07/windows-x64-sha256.txt).

The remaining picture and input checks are still open. Any production changes after this commit require a new build and manifest.

## Focus contrast rebuild

Production commit ec3aa2377dcb28dc69239bbc70344b184c5e4729 supersedes the earlier package entry. The corrected focus sample is 3.94:1. The fresh EditMode run completed at 06:41:40 UTC with 618 passed, 0 failed and 0 skipped. [NUnit XML](M13_Evidence/M13_07/editmode-results.xml) contains all 618 cases and redacts the local user-profile path.

Windows build build_627343312cf1 succeeded with 0 errors and 488 warnings. The [updated manifest](M13_Evidence/M13_07/windows-x64-sha256.txt) covers 203 files. Scene SHA-256 2E8ADD240809C0DAE78BEF9C5A2F11E8EE3318C676FA39B833B76EB17A523108. Executable SHA-256 48EFAB523AA684C653BD1254A6962D3410127B5C02DC1310F6F16F4810666556. Output Builds/M13_07_TitleMenu/ProjectAllTime.exe.
