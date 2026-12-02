# M13-06 Backlog hardening

The production reader keeps the approved Direction B scene, prefab and fonts. The patch bounds the rendered rows to the viewport plus overscan while preserving the complete session history and existing ScrollRect. It keeps numeric heights and word-break offsets for the history. Visible row views bind on demand. Large-history close releases their text and deactivates the views. Short histories keep one hidden viewport warm while those entries belong to the current session. Session clear immediately discards that cache.

[Build source](https://github.com/chocy1849-png/project_all_time/commit/3e29627300d3d20692c150b36b2936571b7c5829) · [Delivered baseline](https://github.com/chocy1849-png/project_all_time/commit/1634934f9bd6c8216671f5a46eb3775df648631e) · [Draft PR #76](https://github.com/chocy1849-png/project_all_time/pull/76)

## Performance

Unity 6000.3.21f1, production VN_Main, 1600×900 Editor Game View, same machine and isolated verification checkout. The deterministic fixture mixes short and multiline Korean/English, narration, repeated IDs and tall rows at 12, 100, 400 and 1,000 entries. Each row-count benchmark includes five new-pool and expansion trials and ten warm reopens. The session's font assets were restored before starting each Editor revision. The cold-pool trials reuse the running Editor and its dynamic font cache. Values below are synchronous operation times in milliseconds, shown as median / max.

| Operation at 400 entries | Delivered | Hardened |
|---|---:|---:|
| First open with a new pool | 575.46 / 718.86 | 45.49 / 77.80 |
| Expand from 12 | 544.94 / 682.24 | 36.00 / 40.53 |
| Warm reopen | 15.34 / 15.89 | 2.81 / 3.06 |
| Append one and reopen | 19.31 | 2.99 |
| 50 wheel dispatches with synchronous canvas flush | 169.59 | 3.19 |
| Close | 8.81 | 0.73 |
| Closed canvas flush | 3.91 | 0.03 |

Expansion fell by 93.4% and wheel stress by 98.1%. Warm reopen met the 8 ms target. At 12 entries the warm median moved from 0.92 to 0.82 ms and the new-pool median moved from 43.49 to 15.91 ms. At 1,000 entries the final new-pool median was 98.10 ms and warm reopen was 2.87 ms. The first candidate's 12-entry reopen was 5.02 ms. Keeping a single short viewport warm recovered that regression. The 12-entry close sample rose from 0.67 to 1.30 ms. These are Editor measurements. The 50-flush test follows append for each bucket and is separate from regular frame sampling.

At an exact 400 entries, a separate Editor frame trace measured median wheel intervals of 9.38 → 3.83 ms, drag of 9.62 → 6.94 ms and post-close of 7.22 → 2.70 ms. Drag maximum was 17.55 → 9.73 ms. The traces record Unity's canvas, TMP and GC counters. The cold-open allocation frame recorded 64.7 MB versus 38.9 kB on the sampled frames. The post-close managed heap grew about 59.3 MB from idle in the baseline trace versus 0.57 MB in the candidate trace. These are single-run, whole-process observations. Heap usage and GC allocation counters measure different things, and neither isolates all native UI memory. A fresh 1,000-line open can still produce a noticeable Editor hitch while doing its first measurement.

[Benchmark driver](benchmark.cs) · [baseline](benchmark-baseline-storage.json) · [first candidate](benchmark-first-candidate.json) · [final candidate](benchmark-candidate-storage.json) · [median/max and allocation summary](performance-summary.json) · [profiler driver](frame-profiler.cs) · [baseline trace](frames-baseline-storage.json) · [candidate trace](frames-candidate-storage.json)

## Text, lifecycle and parity

The installed TMP `SetTextInternal` used by `GetPreferredValues(string, …)` fills the supplied backing text directly. The delivered row rendered the correct visible glyph sequence on the long → short → different-long probe. The patch keeps exact source text and scopes prepared display text to that source. The test checks rendered glyphs and bounds for explicit breaks, long tokens and long names, repeated IDs and role and width changes. A separate large-history test checks chronological windows, unique indices, append and latest-marker movement.

The 400 → clear → 3 → empty → new-session run retained 11 row views, with zero active views when the 400-entry history closed and zero obsolete inactive row strings at every checkpoint. Clearing while the hidden short-cache was populated removed those rows immediately. The history service still owns occurrence order and session lifetime. There is one inactive measurement view separate from the 11-slot viewport pool.

Twenty-three same-state comparisons use delivered production captures on the left and the hardened reader on the right. Latest, empty, short, intermediate, drag, focus and gameplay viewport samples showed zero pixels changing above the audit's threshold. Long and tall samples showed less than 1% change, with the same wrapping and containment. Both tall-row endpoints remain reachable at 720p, 900p and 1080p. Shell and viewport stayed within 2 normalized pixels of the delivered geometry. The standalone executable was never launched against production storage.

[Text probe](baseline-text.json) · [retention sequence](retention.json) · [raw captures](actual/) · [before/after comparisons](comparison/) · [geometry](geometry/) · [visual audit](visual-checks.json) · [capture source](capture-matrix.cs) · [input driver](input-driver.cs) · [input trace](input-candidate.txt)

Editor input evidence uses Input System key states and EventSystem pointer dispatch. It covers Tab, Shift+Tab, arrows, PageUp/PageDown, Home/End, Enter, Escape, both close controls, reopen at latest, restored Quick Control focus and modal shielding. The input audit also checked that the current dialogue occurrence and option flag stayed unchanged. The delivered Windows build still requires the owner's physical input check. To run it, launch the executable identified below, open Backlog via the dialogue Quick Control, scroll and drag both ways, use both jumps and all listed keyboard controls, then close through Escape, X and Return. Confirm the same line or active choice remains and reopening lands at latest. Use a history long enough to overflow and check a short or empty history for the hidden rail.

## Isolation and reproduction

Each Editor starts with its own fresh `PROJECT_ALL_TIME_TEST_ROOT` inside the task's temporary directory. The drivers verify that the save, settings and MetaProgress repositories resolve under that root before starting New Game or changing the in-memory fixture. The isolated directories had no files after testing. The repository override is Editor-only.

Use the [setup driver](start.cs) to open isolated production gameplay at 1600×900, then run the benchmark and profiler via Unity Pipeline `eval_file`. Begin a fresh Play Mode session for the [real gameplay capture](gameplay-open.cs) and [matrix](capture-matrix.cs). Run the input audit after the overflow fixture. The [retention driver](retention.cs) performs the session-clear sequence. Unity discovered zero PlayMode tests. [Discovery](playmode.json)

The earlier five-case run caught unused pooled views retaining the prefab placeholder. New views now start unbound with empty text. The [original failing NUnit run](focused-first.xml) is retained alongside final results. A Pipeline request timed out during Editor startup. The same setup was retried after the Editor became responsive, with a confirmed dialogue occurrence and 1600×900 Game View before evidence collection. The visual and input runs then completed. A preliminary baseline test command in the owner checkout exited with code 3 before writing XML while Unity scene recovery was pending. The recovery files were preserved. The baseline rendered-text probe and all final suites ran in the isolated verification checkout instead.

## Test gates

| Suite | Passed | Failed, skipped or inconclusive |
|---|---:|---:|
| [Focused Backlog](focused_editmode.xml) | 6 | 0 |
| [Session, modal, quick controls, font, save/load and Records regression](regression_editmode.xml) | 324 | 0 |
| [Complete unfiltered EditMode](full_editmode.xml) | 617 | 0 |

XML totals were verified against individual test cases. The full suite adds two focused cases to the delivered 615-case baseline.

## Windows x64 delivery

Unity 6000.3.21f1 built VN_Main from the pinned clean revision with **0 errors and 486 warnings**, equal to the delivered baseline. The staged and delivered packages matched by relative path, size and SHA-256 for all 205 files. The Windows launcher and engine DLL passed x86-64 PE header checks. Scene and Backlog prefab hashes match the delivered Direction B baseline. The hardened Assembly-CSharp.dll differs from that baseline and matches its manifest.

Launch `C:\Dev\project_all_time\Builds\M13_06_Backlog_Hardening\ProjectAllTime.exe`. The identity JSON beside it identifies `3e29627300d3d20692c150b36b2936571b7c5829`. Owner physical acceptance follows the checklist above.

[BuildReport](build-report.json) · [Package manifest](build_manifest.json) · [Unity CLI provenance](unity_provenance.json)
