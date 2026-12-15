# M13-08A evidence

- [QA baseline report](../../../M13_08A_QA_BASELINE_REPORT.md) and [A–H gate ledger](../../../M13_08_EXECUTION_STATE.md)
- [Machine-readable baseline](baseline.json)
- [Clean baseline NUnit XML](baseline-editmode.xml) and [post-harness NUnit XML](post-editmode.xml)
- [Editor and Windows Player storage proof](isolation.json)
- [Windows x64 package manifest](qa_build_manifest.json), [warning groups](build_warning_summary.json) and [observed build settings diff](build-player-settings.diff)
- [Local design reference hashes](reference_inventory.json)

## Windows Player captures

Each original PNG is a composited end-of-frame screenshot from the production VN_Main scene in the QA Development Player. The camera and overlay UI are included. The guard recorded scene identity, exact render sizes and frame progression. A visual review confirmed Title and the Settings modal at each size. A programmatic button event opened Settings. Focus follows the real modal close behavior, so the focused Title action differs between the first and later sizes. The Settings control shows the persisted display preset while the harness temporarily sets the actual render resolution.

| Render size | Title | Settings |
| --- | --- | --- |
| 1280×720 | [Title](title_1280.png) | [Settings](settings_1280.png) |
| 1600×900 | [Title](title_1600.png) | [Settings](settings_1600.png) |
| 1920×1080 | [Title](title_1920.png) | [Settings](settings_1920.png) |

The Player build log records that Unity Pipeline's optional remote runtime server was disabled because the project has no RuntimePipelineConfig. The capture implementation used Unity ScreenCapture.CaptureScreenshotAsTexture at end of frame in the actual running Windows Player. No remote runtime server or desktop event injection was required. The write/read evidence comes from two separate Player processes that each exited 0.

## Local evidence and restart

In the integration worktree, use the [guarded launcher](../../../../../Tools/M13_08A/Invoke-M1308Qa.ps1). Keep the Editor closed in that worktree before batch commands. Use fresh run directories outside the Unity project and outside LocalLow. Keep the same run directory for each write/read pair. QA launches the guarded executable and exits automatically after smoke. Preserve existing evidence directories, and create new run directories for repeats.

```powershell
$launcher = './Tools/M13_08A/Invoke-M1308Qa.ps1'
$evidence = Join-Path (Split-Path (Get-Location)) 'evidence-local'
& $launcher -Action EditMode    -RunDirectory (Join-Path $evidence 'editmode-repeat')
& $launcher -Action Discover    -RunDirectory (Join-Path $evidence 'discovery-repeat')
& $launcher -Action EditorWrite -RunDirectory (Join-Path $evidence 'editor-repeat')
& $launcher -Action EditorRead  -RunDirectory (Join-Path $evidence 'editor-repeat')
& $launcher -Action Build       -RunDirectory (Join-Path $evidence 'windows-repeat')
& $launcher -Action PlayerWrite -RunDirectory (Join-Path $evidence 'windows-repeat')
& $launcher -Action PlayerRead  -RunDirectory (Join-Path $evidence 'windows-repeat')
```

The completed build is in sibling directory evidence-local/windows-qa/M13_08A_QA_Baseline. The package executable is M13_08A_QA.exe. The initial clean EditMode run used production project settings and the native NUnit runner, starting from the merge SHA. Its native TestResults.xml and framework preferences side effects are documented in the report. Repeat QA via the EditMode action to isolate those Unity outputs. The launcher restores ProjectSettings bytes and process-local environment on exit. Confirm the production ProjectSettings hash against the report before using the worktree for further phases. QA fixture files, registry keys and logs are kept locally for review. They can be retired by deleting only the specific QA run folder and its product-suffixed QA namespaces after evidence retention is no longer needed.

Use [snapshot.py](../../../../../Tools/M13_08A/snapshot.py) with a local output file outside Git to compare owner data. This script reads production files and applicable registry keys and writes only lengths and hashes for the snapshot. The sibling evidence-local directory also contains native logs, raw XML, attempt logs and comparison results. Only sanitized results are committed. No game binaries or private snapshots are included.
