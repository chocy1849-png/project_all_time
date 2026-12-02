# M13-07 production visual evidence

These captures are from VN_Main in Unity 6000.3.21f1. The actual Game View was 1600 × 900, and frames advanced between captures. The Editor used the existing PROJECT_ALL_TIME_TEST_ROOT override for Settings, SaveData and MetaProgress. Button events and the cancel handler were invoked programmatically.

| State | Game View | Controller state | Frame |
| --- | --- | --- | --- |
| Title without compatible save | [Title](title_900.png) | Title | 4305 |
| Title quit confirmation | [Quit](quit_900.png) | ConfirmQuit | 7699 |
| Pause at the dark opening dialogue | [Pause](pause_900.png) | Menu | 12113 |
| Return-to-title confirmation | [Return](return_900.png) | ConfirmTitle | 15494 |

Cancel on the Return dialog restored focus from CancelButton to TitleButton. Startup briefly returned a five-second main-thread timeout and the already-running Editor responded on retry. This initial set covers the dark opening dialogue. Further states are indexed below. Physical input remains pending.

The approved reference is the local M13_07_Echoes_of_Time_Approved_Reference_V4.zip. See the extracted title_900.png, dark_900.png, return_900.png and quit_900.png in Docs/DesignReferences/M13_07_TitleMenu_Concept_V4.

Additional production captures from the same isolated routes:

| State | 720p | 1080p |
| --- | --- | --- |
| Title without compatible save | [720p](title_720.png) | [1080p](title_1080.png) |
| Dark opening pause | [720p](pause_720.png) | [1080p](pause_1080.png) |
| Return confirmation | [720p](return_720.png) | [1080p](return_1080.png) |
| Title exit confirmation | [720p](quit_720.png) | [1080p](quit_1080.png) |

[In-game exit confirmation at 900p](gamequit_900.png) reached ConfirmQuit at frame 46626. The initial 720p pass was stale because the Editor stopped updating in the background. Those files were recaptured after frames advanced. The Return confirmation action reloaded VN_Main and displayed Title during the isolated 720p run.


A successful production QuickSave in the isolated root enabled Continue after a scene reload. The enabled action was selected programmatically for [720p](continue_720.png), [900p](continue_900.png) and [1080p](continue_1080.png). The [bright pause](pause_bright_900.png) uses a synthetic presentation fixture that calls the production SetBackground API with the actual kitchen asset. [Unavailable](unavailable_900.png) was induced by removing the gate reference on the Play Mode instance and invoking the real readiness refresh. Exiting Play Mode discarded that injected failure.


## V4 comparison notes

| Production view | Compared with | Matches | Remaining differences |
| --- | --- | --- | --- |
| Title | Approved title_900.png | Sloped rail, three bilingual rows, two utility tiles, localized brand scrim and orbit | Wider kitchen framing, simpler ornament and control surfaces. No provisional tagline or keyboard hint strip. |
| Continue | Approved continue_900.png | Production-compatible save enables the intended action. Selection is visible. | Existing initial selection policy preserved. Focus was moved programmatically for the capture. |
| Game menu | Approved pause_900.png and dark_900.png | Straight rail, three actions, actual dialogue retained behind dimming | Dim-only gameplay treatment. The bright image uses an injected production background rather than the exact reference story moment. |
| Confirmations | Approved return_900.png, quit_900.png and gamequit_900.png | Parent route visible behind scrim, contextual heading and action, cancel focus and return | Panel and control treatment are simpler than the reference. |

[Loading at 900p](loading_900.png) was captured at frame 6406 after invoking the production OnLoadState callback in isolation. Title controls and raycasts were disabled. This reproduces the loading presentation without timing a real asynchronous load. The current contrast measurements sample text only and do not establish all focus or state boundaries. No physical Player input was exercised.

[Corrected focus at 900p](focus_corrected_900.png) supersedes the earlier title capture for focus color. Sampling the solid stroke at (1370, 156) and adjacent active fill at (1370, 166) gave 2.47:1 before and 3.94:1 after removing the extra sprite tint. Earlier captures retain the prior tint and still document the layout and controller states.
