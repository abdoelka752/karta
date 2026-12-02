# Reference V2 applied to native UI

2026-11-30. User explicitly requested "apply this ui" after the reference-led sheet. Bounded deliverable: replace icons/button art in the current compact social UI with this sheet, retaining existing native labels and navigation. No gameplay or services.

## Assets and integration

[Preparation script](artwork/reference-icons-v2/prepare_unity.py) checks the source hash, discovers alpha128 components, groups them by inspected semantic positions, removes exterior specks with two-pixel support and isolates each object.36 icons plus6 buttons are exported with two-pixel transparent padding and no resampling or recoloring. Every retained visible RGBA pixel matches the source. Master remains unchanged. [Coordinates/hashes](artwork/reference-icons-v2/unity-manifest.json) and [light/dark plus24/32/48px review](artwork/reference-icons-v2/prepared-review.png). Speaker's separated sound arcs stay grouped with the speaker.

New versioned runtime folder: `Assets/JalsaFamily/Resources/JalsaReferenceV2`. Previous painted assets and rejected studies remain archived. `SymbolElement` loads the new semantic resources, maps Cup to Trophy, keeps original colors and mirrors Back for RTL. Existing Painted USS now selects the new button skins with the previously supported9-slice values, live localized labels and state tints. No background/layout redesign or new entitlement accompanies the art swap.

The scoped texture importer and setup repair cover the new folder: native NPOT dimensions, max256, bilinear, clamp, alpha, uncompressed, no mipmaps/readback. Existing checks reject missing painted icons and missing action-button textures. Report theme marker: `Jalsa reference icons V2 on compact social UI`, so previous screenshots cannot pass as new evidence.

Research reuse: [prior version-matched Unity/Pillow decisions](29-painted-art-integration.md) and [engineering research](14-engineering-research.md). No new API, SDK, service or engine decision; the same verified pipeline applies to a new asset revision.

## Validation

PASS:42 isolated runtime images; source hash and retained-pixel checks; desktop asset review on light/dark and at small sizes; C# binding against installed Unity6000.3.29f1. [Actual import configuration](artwork/reference-icons-v2/unity-import-verification.json) passes for all42 textures, including active platform settings.

PASS: fresh [renderer report](ui-evidence/unity-ui-review.json) is marked Reference V2 and contains83 captures/23 routes, Darija plus French/English samples,360/390/430 logical widths and59 successful local event checks. No missing symbol/skin errors, no detected horizontal button overflow or clipped fixed footer. [Gallery](ui-evidence/index.html) and [16-frame review sheet](ui-evidence/reference-v2-integration-review.png). Full-size Home, Profile and interaction invitations were reviewed for actual art, proportions and button labels; contact review covers all seven tables, room tools, Rooms/Messages, French account and English Home. No visible silhouette flattening or clipped labels was found in this sample. This is renderer/integration evidence, not a claim of final production art quality.

NOT TESTED: mobile export, touch, phone readability/performance, accessibility certification, real audio or services. Desktop rendered evidence cannot establish these.
