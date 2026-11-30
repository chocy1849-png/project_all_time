# M13-04 Save/Load — Direction B Concept (Draft 01)

This is a **visual / interactive HTML mockup**, not a Unity production scene, prefab, or game save operation. All displayed records are sample data based on the user-provided visual references and technical checkpoint examples. The screenshots are rendered from the HTML concept at the labeled dimensions, not Unity Game View captures. The decorative background and image thumbnails are extracted/cropped from screenshots supplied for design review.

## Visual direction

- Shared material: muted charcoal base, restrained warm gold accent, teal selected state, thin warm-grey borders.
- 2 columns × 3 rows per concept page, with a consistent card-height and thumbnail/metadata alignment.
- Full opaque modal with its own header and footer; the underlying dialogue and quick-control bar are not allowed to overlap the readable content.
- Distinct selected slot, focus outline (gold), empty, normal, corrupted, and incompatible states.
- Explicit pagination at the foot of the modal. No scroll bar is required for the six-card composition.
- Separate Save / Load concept modes; manual, auto and quick categories. Auto is read-only when previewing Save mode. The prototype never writes saves.
- Existing VNSaveLoadController and VNSaveSlotItem responsibilities remain an architectural constraint for a future implementation.

## Key concept colors (approximate)

- Shell: `#272c30`
- Card: `#2c383b` → `#273135`
- Section: `#202a2d`
- Text: `#eceae6`
- Secondary text: `#b9c4c2`
- Selection: `#85b7ae`
- Selected fill: `#314a4a`
- Focus ring: `#d8b98d`
- Destructive: `#674137`

## Interaction walkthrough

Open `M13_04_SaveLoad_Concept.html` in a desktop browser. Click Save / Load, switch among manual/auto/quick tabs, choose slots, use pagination, and select the primary action to preview a confirmation. For Save mode on an occupied manual slot, the primary action shows the overwrite confirmation. Nothing is written to disk or transmitted to a server.

## Files

- `M13_04_SaveLoad_Concept.html`: standalone interactive prototype with imagery embedded.
- `M13_04_Save_720.png`, `_900.png`, `_1080.png`: default Save mode mockup.
- `M13_04_Load_900.png`: Load mode example.
- `M13_04_Overwrite_900.png`: overwrite confirmation.
- `M13_04_States_900.png`: corrupted/unsupported state samples.
- Thumbnail/background JPGs are source crops used to produce this mockup, not final game assets.

## Constraints / uncertainties

- Card text and dates are concept samples; not a claim about current save contents or slot totals.
- HTML uses available browser CJK fonts as fallbacks; the intended Unity typography is the project's verified Pretendard TMP family.
- Responsive images are layout mockups only. Full keyboard, glyph, contrast, input arbitration, safe-area and actual resolution verification are for the Unity implementation, not claimed here.
