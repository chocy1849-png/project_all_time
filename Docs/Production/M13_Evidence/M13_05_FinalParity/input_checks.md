# Records input checks

| Check | Observed result |
|---|---|
| Title entry and close | The production title Records button opened the Records modal through the convenience controller. Its Close button released modal ownership. |
| Gameplay entry | The production QuickControl Records button opened the modal during the dark first line and the kitchen reveal. |
| Outside pointer shield | An EventSystem raycast at (30, 870) hit the viewer overlay outside the Records panel. The underlying source card was non-interactable while the viewer was open. |
| Nested Cancel and focus | Invoking the production Cancel handler closed the viewer first and restored source-card focus. A second invocation closed Records and preserved the current kitchen dialogue line. |
| Archive wheel | A uGUI wheel event moved the long document. Switching to a real document reset its content anchor. A Windows pointer drag reached line 70, and the wheel moved back up. [Pointer evidence](archive_pointer_input.txt) |
| Keyboard event | With the Editor focused, the first Escape Input System event closed the viewer and restored focus to its Gallery card. The second closed Records, released modal ownership, and restored focus to the title Records button. [Escape evidence](escape_input.txt) |
| User physical acceptance | Pending at 720p, 900p and 1080p in the Windows Player. |

In the Player, open Records from Title and during dialogue. Focus an unlocked Gallery card, open it, and press Escape twice. Confirm that the first press closes the viewer and restores card focus, and that the second closes Records without advancing dialogue. With a long Archive document, use the wheel and scrollbar drag to reach the last line, then switch documents and confirm the new document starts at the top. Compare the three sizes against the linked PNGs.
