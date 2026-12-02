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

## Diagnostic follow-up
Incoming source compilation errors fixed in c59071d6. First focused native183311-679 PASS3170checks/326reported frames, but gallery verification correctly FAILS because self Relations and final pinned visitor Relations shared one filename (325unique PNGs). Corrected final variant to pinned-relationships; reset long-copy to Profile tab so long bio is actually exercised. Added12long-ID isolated binding cases, filled edit inputs, exact tier-texture assertions, ID-child containment and capture uniqueness/dimension/hash verification. Preserve earlier reports as diagnostics; final native matrix must supersede them.

First broad183604-007 completed349captures/324checks with one obsolete assertion expecting Room decorations in PersonProfile.109 explicitly replaces them with original profile art. Updated assertion to require the original profile texture and absence of old room-tier-frame; Account/Room assertions unchanged. No actual new app failure hidden by removing a guard.

Actual edit screenshot exposed literal untranslated save. Reused existing roomSave translation without changing save callbacks. Long IDs retain full copy value/tooltip while text flexes/ellipsizes inside existing44-unit target; no art or construction replacement. New final focused/broad runs pending. Existing shared edit-sheet visual style and compact-chip large-value ellipsis are frontend visual-review topics.

Edge regression follow-up:184833-394 and185135-115 confirmed24invisible-text pixel failures while ID overflow already passed. Resolved styles proved text/value/color existed; removing rounded clipping from native input ancestors, scoped only to fp-edit-sheet, restored actual typed glyphs. Edge run185356-992 PASS50captures/737checks/0errors, viewed filled Darija-locale edit and long-ID screenshots. Final full matrix now also types actual Arabic names/bios, retaining ATG and original fonts. No generated pixels changed; square native input outlines are a compatibility correction for frontend visual review.

## Final complete focused matrix
Native190220-010 PASS338unique captures/4049checks/0errors. Gallery/evidence verifier PASS exact48-combination x6states matrix plus48edge captures and2sticky captures; all338PNGs committed. Actual Arabic typed text is visible; pixel checks pass. Sticky threshold239.5, requested/restored offset263.5; actual overlay visible before pinned Relations submission. All15original texture imports, exact appearance tier bindings, metrics/material aspects, non-null missing root, ID44target/child containment, guarded actions and state restoration pass. Source is679dc895. Final broad native regression still in progress; final user visual approval/device tests remain separate.
