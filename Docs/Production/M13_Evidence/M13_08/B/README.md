# M13-08B evidence

The checkpoint captures are original-size Windows Player PNGs from VN_Main. The index contains each PNG and measured frame record with SHA-256, source implementation, build GUID and original local file name. Local paths are relative to the integration worktree’s parent, which contains the sibling evidence-local directory.

- [Visual matrix](visual_matrix.csv)
- [Capture index](capture_index.json)
- [Geometry](geometry_audit.json), [critical geometry](critical_geometry.json) and [reference anchors](reference_anchors.json)
- [Glyph audit](glyph_audit.json) and [rendered contrast](contrast_audit.json)
- [Failed native run retained](full-editmode-failed-backlog.xml)
- [Focused native XML](focused-editmode.xml) and [unfiltered native XML](full-editmode.xml)
- [Build manifest](qa_build_manifest.json), [package and storage proof](validation.json), and [build warnings](build_warning_summary.json)
- [Slider detail](slider-track-before-after.png), [Timeline detail](timeline-focus-before-after.png), and [Backlog count detail](backlog-count-before-after.png) · [Pressed focus detail](pressed-focus-before-after.png)

The audited package is in evidence-local/b-delivery/M13_08A_QA_Baseline. Run the QA executable through the guarded launcher. The 207 matching text-free frames remain beside the originals and each matched file is indexed by SHA-256.

## Reproduce

From the attached feat/m13-08-integration-qa worktree, close any Editor using that project. Use a fresh sibling run directory. The guarded Visual action uses the same directory as Build and requires an unused Player namespace.

```powershell
$evidence = Join-Path (Split-Path (Get-Location)) 'evidence-local'
$run = Join-Path $evidence 'reproduce-b-visual'
$launcher = './Tools/M13_08A/Invoke-M1308Qa.ps1'
python -B ./Tools/M13_08A/snapshot.py (Join-Path $evidence 'reproduce-owner-before.json')
& $launcher -Action Build -RunDirectory $run
& $launcher -Action Visual -RunDirectory $run
& $launcher -Action EditMode -RunDirectory (Join-Path $evidence 'reproduce-b-full')
python -B ./Tools/M13_08B/Audit-Visual.py $run (git rev-parse HEAD) (Join-Path $run 'audits')
python -B ./Tools/M13_08B/Measure-Containment.py $run | Set-Content -Encoding utf8 (Join-Path $run 'critical_geometry.json')
python -B ./Tools/M13_08B/Measure-Reference.py $run | Set-Content -Encoding utf8 (Join-Path $run 'reference_anchors.json')
python -B ./Tools/M13_08B/Measure-Slider.py $run | Set-Content -Encoding utf8 (Join-Path $run 'slider_contrast.json')
python -B ./Tools/M13_08B/Measure-Scroll.py $run | Set-Content -Encoding utf8 (Join-Path $run 'scroll_contrast.json')
python -B ./Tools/M13_08B/Sample-Composite.py $run | Set-Content -Encoding utf8 (Join-Path $run 'contrast-candidates.json')
python -B ./Tools/M13_08B/Measure-PairedText.py $run | Set-Content -Encoding utf8 (Join-Path $run 'paired_text_contrast.json')
python -B ./Tools/M13_08B/Summarize-Contrast.py $run (Join-Path $run 'audits')
python -B ./Tools/M13_08A/snapshot.py (Join-Path $evidence 'reproduce-owner-after.json')
```

Python image audits use Pillow. The reference tool uses the approved evidence packs from the original checkout by default. Unity captures the actual composition at end of frame. The QA visual runner disables the onscreen developer console for the capture process. Fixture diagnostics remain in the local Player log.
