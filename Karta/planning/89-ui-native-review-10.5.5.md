# Patch 10.5.5 - reviewed native UI corrections

2026-12-02. Applied directly over installed10.5.4 in `C:/Users/TAWAB/Downloads/Karta-Unity-test-candidate/Karta`. No ZIP requested. Same open Unity6000.3.29f1 editor, project and scene; UI/UX first.

## Result

Three confirmed visual regressions fixed without new artwork or game-rule changes:

- `RoomIdentity.cs` and `RoomSocial.uss`: render the existing room cover as one background layer, avoiding the nested clipping that produced a white square. Existing selected-photo behavior is retained; fallback uses the approved garden.
- `RoomSocial.uss`: fit the name and Latin ID into the existing toolbar, retaining the 44-unit picture hit target and table geometry.
- `RoomWireframe.cs`: explicitly LTR Quinza numeric formula in Arabic UI; other captions remain unchanged.

## Verification and evidence

PASS: installed Unity API source binding and native editor compilation. The editor-only photo-picker flag has one CS0649 warning because its production assignment is Android-only.

PASS: existing pure specifications, 68 groups, 500 deterministic replay rounds and18000 commands. [Rules report](backend/ronda-practice-test-result.json). Its recorded source hashes match current files; no domain runtime modifications.

PASS: final native run completed with220 captures,311 local checks and zero errors. [Gallery](ui-evidence-runs/20261202-123439-188/index.html), [native report](ui-evidence-runs/20261202-123439-188/unity-ui-review.json), [independent verifier](ui-evidence-runs/20261202-123439-188/verification-result.json), [source review](ui-evidence-runs/20261202-123439-188/source-review.json).

Coverage:23 routes; all seven game tables plus lobby in Darija at360x740,360x800,390x844,430x932. French/English include room, Ronda and drawer samples; this is not a full language/route/viewport cross product. Reviewed table composition, compact room/profile/tools, header identity and numeric direction. Existing640-high stress samples remain additional evidence.

Before/after: [white room cover](ui-evidence-runs/20261202-122101-663/Darija-LiveRoom-390.png) / [correct cover](ui-evidence-runs/20261202-123439-188/Darija-LiveRoom-390.png); [clipped ID](ui-evidence-runs/20261202-122718-278/French-LiveRoom-Review740-360.png) / [fitted ID](ui-evidence-runs/20261202-123439-188/French-LiveRoom-Review740-360.png); [RTL formula](ui-evidence-runs/20261202-122101-663/Darija-Quinza-390.png) / [LTR formula](ui-evidence-runs/20261202-123439-188/Darija-Quinza-390.png).

## Review tooling

`UiSetupRequests.cs` adds `review-existing`: refresh and start on separate persistent ticks without invoking the installer or changing tested settings. `UiReviewCapture.cs` checkpoints partial evidence, records interrupted/failed runs, restores panel state and removes log callbacks. Editor captures exclude private device photos; production photo selection remains unchanged.

Corrected stale test navigation/isolation: self-profile More availability, actual-route table caps, Hez2 state reset, guest mic leave through Mini Profile > More, and an independent room fixture for background permission tests. These did not require changing production permission or seating logic. Earlier failed/interrupted reports remain historical.

`verify_unity_ui.py` now requires an explicit run directory and current markers, checks actual logical viewport coverage, header pixels, image/overflow/footer bounds and local interaction results. It writes its report/gallery within that run, preserving historical evidence.

## Preservation and limits

Baseline hashes confirm no changes to tracked ProjectSettings, Packages, domain runtime or .meta GUID files. Source diff reviewed; no new assets, SDK, engine, Input System, Android toolchain, backend, economy or real audio changes. The baseline does not cover all binary art or scene files; do not interpret it as a whole-repository hash audit.

NOT RUN: fresh Android export/install, actual phone touch/keyboard/safe-area behavior, screen reader, device performance and production services. Editor capture success is separate from these checks. The entire mobile UI prototype is not yet complete.

Next bounded task: Android interaction verification of room scrolling, keyboard/mentions, swipe/card-drag coexistence, footer/safe areas, mini-room lifecycle and invitation/mic states, using the existing toolchain and approved artwork.
