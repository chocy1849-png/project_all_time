# M13-08A QA baseline

## Source and tools

The integration worktree started at the fetched tip of origin/main, PR #77 merge f7d62f1343fc16e819cd54d9ef67d6929ebd4bb0. The original checkout was on the M13-07 branch with four changed font assets and untracked recovery scenes, screenshots and V4 design references. The QA worktree was created separately. The [reference inventory](M13_Evidence/M13_08/A/reference_inventory.json) hashes the local Settings, Save/Load, Records, Backlog and V4 Title/Menu packs. Paths are relative to the named local location. The packs remain local.

| Input | Identity |
| --- | --- |
| Engine | Unity 6000.3.21f1, revision c02631ffc030, Windows 11 Pro x64 |
| Target and scene | StandaloneWindows64, VN_Main is the only enabled build scene |
| VN_Main SHA-256 | 2E8ADD240809C0DAE78BEF9C5A2F11E8EE3318C676FA39B833B76EB17A523108 |
| Package manifest SHA-256 | E9FE731E18F20E90461A4568083C4C68E187D178DBE3828B2F78E84CB14CF819 |
| Package lock SHA-256 | C06CB741BBB6126C2A44076C12609676732834BE5487A4451CAA0FF9E693DCBB |
| Production ProjectSettings SHA-256 | 0445CB149A4DBACDC686EB1E142BE9B23D5A0450571481061AF886FEE5DFAAEF |
| EditorBuildSettings SHA-256 | C588E4C13ADCA448FD5BE71F4304C99081D5064957D223B2A7797E9CF3D0B81D |
| Production identity | DefaultCompany / My project / com.DefaultCompany.2D-URP |
| Packages | Test Framework 1.4.5 requested, 1.6.0 built-in resolved. Pipeline 0.7.0-exp.1, Yarn Spinner 3.2.7, Input System 1.20.0, URP 17.0.3 requested and 17.3.0 resolved. |
| Tools | Git 2.53.0.windows.2, PowerShell 7.6.9, installed Unity CLI 1.0.0-beta.17. Native Unity Test Framework runner and scripted BuildReport. |

Git LFS reported no tracked LFS payloads. The clean Editor imported and compiled the project. The baseline generated three tracked Pretendard atlas cache deltas and one package-managed Sentis analytics define delta in the disposable worktree. Those generated deltas were restored from the verified source before the QA build. No scene or package changes were needed.

## Storage audit

The three independent repository constructors select their directory before opening files. Each uses PROJECT_ALL_TIME_TEST_ROOT only inside UNITY_EDITOR. The build uses a one-off company/product identity so that Windows Player data and engine preferences get a fresh namespace. The Editor uses both a unique company/product identity and its existing three-directory override. The Standalone identifier and production repository implementations are unchanged.

| Authority | Normal location and timing | Editor QA | Windows Player QA |
| --- | --- | --- | --- |
| SaveData | LocalLow/DefaultCompany/My project/SaveData. VNSaveLoadController constructs its repository in Awake. Quick, auto and manual paths use slot JSON and thumbnail sidecars. Per-file temporary siblings are replaced atomically and stale owned temporaries are cleaned within the same directory. | Run storage/SaveData | QA LocalLow/SaveData |
| Settings and bindings | Same LocalLow product, Settings/settings.json. VNSettingsRuntimeBootstrap loads and applies input bindings and preferences in Start. Writes use a temporary sibling. Corrupt settings can be quarantined on read in the same directory. | Run storage/Settings | QA LocalLow/Settings |
| MetaProgress | Same LocalLow product, MetaProgress/meta_progress.json. VNMetaProgressRuntimeBootstrap loads in Start. Atomic temporary siblings and corrupt-file quarantine stay in MetaProgress. | Run storage/MetaProgress | QA LocalLow/MetaProgress |
| Preferences and engine display/session state | HKCU/Software/Unity/UnityEditor/DefaultCompany/My project in Editor and HKCU/Software/DefaultCompany/My project in Windows Player. Project scripts have no existing PlayerPrefs calls. Unity can initialize its own preferences independently of scene Awake. | Unique QA Editor preference key, including a synthetic test key | Unique QA Player preference key, including a synthetic test key |
| Yarn Spinner | Optional SaveStateToPersistentStorage and LoadStateFromPersistentStorage helpers resolve from the Unity persistent root. No production scene or project call wired those helper methods. The project SaveData coordinator is authoritative. | Unique QA engine root | Unique QA engine root |
| Logs, diagnostics and plug-in state | Unity logs use -logFile in the harness. Shared Unity cache and tooling directories are separate from game state. The Pipeline runtime descriptor, when enabled, is transient beside the QA executable. Unity crash reports are diagnostic output under the engine temp area. | Explicit run log, worktree Library/Temp | Explicit run log, QA package transient descriptor, if any |

Before running the clean baseline, a read-only local snapshot recorded file lengths and SHA-256 under the production LocalLow root and a deterministic digest of every value in the two production preference keys. The first native EditMode session wrote Unity's default TestResults.xml in addition to the explicit XML export, and updated five Unity Editor framework/session preferences. The production SaveData, Settings, MetaProgress and Player registry hashes matched across that session. Production values and snapshots stay local.

## Tests

The [native clean EditMode XML](M13_Evidence/M13_08/A/baseline-editmode.xml) has 618 individual cases, all passed, exit 0. NUnit run ID 2, 2026-12-15 01:16:08–01:16:31 UTC, PID 32116. Comparing full test names against the later M13-07 XML found zero additions and removals. M13-07's earlier Pipeline report exported 355 details. The later 618-case XML and 488-warning build are the historical comparators.

The baseline ran unfiltered with -batchmode -runTests -testPlatform EditMode -testResults and no -quit. The runner ended the process itself. The pre-existing M12 integration fixture's recovery lifecycle and scoped run-in-background behavior were preserved.

## Issue register

| ID | Screen or system | Severity | Reproduction | Observed evidence | Expected | Phase | Blocking |
| --- | --- | --- | --- | --- | --- | --- | --- |
| M13-08-01 | Windows Player | High | Launch the verified package and exercise normal input routes through Title and gameplay. | Historical M13-06/07 left actual Player acceptance open. The A smoke measures the process and synthetic route separately from physical interaction. | Owner can complete Title, Settings, story, and load with physical input. | C/F | Blocks later acceptance |
| M13-08-02 | Backlog | Medium | Reopen and scroll a 400-row production history after cold expansion. | M13-06 measured 569 ms expansion versus 248 ms legacy in Editor and warm reopen 16.5–19.6 ms versus 2.1–2.8 ms. | Controlled measurements on the Player and agreed budgets. | E | Open historical |
| M13-08-03 | Evidence provenance | Medium | Compare PR #77 body, original M13-07 report and focus correction. | 355 exported details and 487 warnings in the initial record versus 618 cases and 488 warnings in the update. M13-05 also identified a stale/different Player scene. | Single documented package/test provenance for release. | G | Open historical |
| M13-08-04 | M13 menus | Medium | Inspect all focus, active, disabled, contrast, clipped and long-text states at the three target resolutions. | M13-07 documented a corrected 3.94:1 example and outstanding visual-state coverage. | Complete state matrix with scenario-specific evidence. | B | Open historical |
| M13-08-05 | Korean fonts | Medium | Render long and diverse Korean text in all production screens and the Player. | M13-03 fixed runtime Noto dynamic atlas exhaustion with a bootstrap. M13-04–07 only covered selected routes and strings. | No missing glyphs or clipped text across the matrix. | B/F | Open historical |

The [post-harness NUnit XML](M13_Evidence/M13_08/A/post-editmode.xml) passed all 618 tests, exit 0. NUnit run ID 2, 2026-12-15 01:25:29–01:25:52 UTC, PID 14632. Every full case name and NUnit ID matched both the clean and historical exports. Native TestRunnerApi discovery separately found 0 registered PlayMode cases, exit 0. Runtime coverage here comes from the isolated Editor and Windows Player processes.

## Isolated smoke and capture

The launcher validated a fresh QA product marker, canonical Windows paths and non-overlap with LocalLow before starting Editor Play or enabling the Player smoke. It refused a mismatched Player package manifest before starting the executable. It checked app.info and all 340 packaged file lengths and hashes before both launches. The original Editor smoke attempt stopped before Play because the guard compared slash styles directly. The successful retry normalized paths before comparison. The initial Player launcher also stopped before start when it detected the QA Editor preference key created during the build. The corrected preflight checks the relevant Windows Player key, which was fresh.

Both isolated contexts booted VN_Main and used the live Settings service to persist master volume 0.375, the MetaProgress service to record its synthetic read marker, and the production New Game button and QuickSave controller to save the first line. Each new process read all three through the runtime services and verified the QuickSave was compatible from Title. A PlayerPrefs DWORD marker of 1308 was verified both in process and at the correct QA registry key. Both Editor and Player wrote slot JSON. The Windows Player also wrote the corresponding JPEG thumbnail. The Editor probe verified the slot in batch mode and exited before requiring a thumbnail. The complete owner file and registry digest is identical immediately before and after the guarded smoke runs. [Storage evidence](M13_Evidence/M13_08/A/isolation.json)

Unity's batch Editor Search indexer logged an ArgumentOutOfRangeException on the write probe. Its stack is in UnityEditor.Search initialization, outside the scene smoke. The probe proceeded through the persistence assertions and exited 0. The Player logged a ComputeBuffer disposal warning on cleanup and exited 0 on both runs. These diagnostics are recorded for future tool and profiling work.

All six live PNGs passed dimension, frame progression and distinct-pixel checks and were visually reviewed. The runs used composited end-of-frame captures in the focused Windows Player with temporary background ticking. Settings opened through programmatic button events and the production modal coordinator. [Capture index](M13_Evidence/M13_08/A/README.md)

## QA build

Unity BuildReport recorded success, 0 errors and 486 warnings. The 485 Sentis D3D11 shader diagnostics match the seven M13-06 warning group counts. The remaining warning reports no optional RuntimePipelineConfig, so the Unity Pipeline remote runtime server was disabled. The capture harness used Unity's in-process ScreenCapture instead. The later M13-07 build recorded 488 warnings. Its evidence has no equivalent group export to attribute the two-count difference.

The Development x64 package used the Mono2x backend and VN_Main from c66018cd10db295c1f2b311e876cc6db7bc52c9e. That commit immediately descends from the verified main and adds the guarded QA harness. Subsequent Editor and PowerShell fixes normalize paths and scope preflight to the active context. The runtime Player probe and production scene hash are identical at handoff. A QA product and company plus transient Input System preloaded asset registration appear in the [captured build-time settings diff](M13_Evidence/M13_08/A/build-player-settings.diff). Original ProjectSettings bytes were restored. The unfiltered post-harness suite ran with a separate temporary QA identity to keep Unity's native test defaults and engine settings out of the production namespace.

The executable and UnityPlayer.dll both have AMD64 PE headers. The same package passed complete independent verification again after both runs. The manifest contains all 340 relative paths, sizes and SHA-256 digests. [Build manifest](M13_Evidence/M13_08/A/qa_build_manifest.json) · [Warning groups](M13_Evidence/M13_08/A/build_warning_summary.json)

## Handoff

Use the [evidence index and commands](M13_Evidence/M13_08/A/README.md) on feat/m13-08-integration-qa. Phase B is pending owner direction. The [execution ledger](M13_08_EXECUTION_STATE.md) carries A–H.


## Phase B issue dispositions

| Historical item | Phase B outcome | Follow-through |
| --- | --- | --- |
| M13-08-04 | Visual coverage passed at all three target sizes. B-01 through B-05 record the defects, remediation and final verification. | C retains physical interaction acceptance. |
| M13-08-05 | The isolated Windows QA Player glyph and containment audit passed. | F retains final production Player verification. |

[Phase B issue details and evidence](M13_08B_VISUAL_QA_REPORT.md)
