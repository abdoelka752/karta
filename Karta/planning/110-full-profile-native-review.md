# 110 - Full Profile109 native engineering review

2026-12-02. ENG-PROFILE-110, IN_PROGRESS. Incoming frontend cc28f1ee (Checkpoint109) fast-forwarded from engineering71921381, retaining both histories and original ART108. Read109, both handoffs, project decisions and source diff. User explicitly authorizes integration/testing and requires actual screenshots for ChatGPT visual corrections.

## Scope and changes
Preserve109 construction, all15 original artwork binaries, approved Room/Mini, domain/state/action guards and existing user package edits. Fix two incoming compilation errors only: make conditional Color32/Color unambiguous and cast Color32 before StyleColor assignment. No palette/design change.

Strengthen editor-only FullProfileNativeReview: complete four sizes360x740/360x800/390x844/430x932 x three locales Darija/French/English x four appearance levels3/6/10/15 x six states self/friend/nonfriend/blocked/Honor/missing (288captures). Add36 edit/Relations/long-copy captures, existing actual compact/Relationships and all original local permission/round-trip checks. Require non-null unavailable root, actual visible/reachable sticky overlay before pinned interaction,15new resource loads, profile bindings and measured3:1/2:1 materials instead of old SVG-only checks. Long-copy fixtures are local isolated tests, not user data.

## Actual verification so far
Installed Unity6000.3.29f1 editor-source compile PASS (three pre-existing warnings: two Studio visible shadowing, RoomPhotoPicker unused flag); player-preprocessor source API binding PASS (one existing RoomPhotoPicker warning). These are not Android/IL2CPP builds. First native run in progress20261202-183311-679; no completion claim until final report. No new production service or SDK.

## Compatibility finding
Version-matched Unity6000.3 docs confirm supported USS aspect-ratio; keep ChatGPT ratios and verify actual native geometry. https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-uss/properties/supported-properties . Recorded in14-engineering-research. No dependency upgrade.

## Delivery gates
Finish focused matrix, inspect actual screenshots, run broad native application/Room regression, review original binaries/GUIDs/fonts/package/settings/domain preservation, publish filterable screenshot gallery and CODEX_HANDOFF with any requested frontend visual corrections. Product visual/user approval remains separate from technical checks. Android/touch/keyboard/cutouts/a11y/device performance NOT RUN. Main unchanged; develop promotion only after technical checks/review, no unresolved regressions.
