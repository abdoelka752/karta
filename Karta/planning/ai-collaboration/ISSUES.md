# Integration and design issues

Date: 2026-12-02. Reviewed source `290ebfd67e6958aadb33b8217089f7bc3e0bdeff`. These are integration requirements for proposed Full Profile, not claims of new regressions. No runtime fixes made.

| ID | Priority / status | Evidence and impact | Requested owner / resolution |
| --- | --- | --- | --- |
| PROFILE-01 | High / TODO | People lacks P1/demo IDs; Contact uses dictionary index. Naive new self/demo routing throws or reads wrong person. | Codex/ChatGPT: explicit profile target resolution; missing/unsupported state, never fallback to unrelated contact. |
| PROFILE-02 | High / TODO | Show resets scroll; generic header Back -> Home. Proposal requires return-to-caller, compact header and pinned tabs. | Both: scoped profile navigation/offset state and one vertical scroll; preserve room/minimized presence, chat drafts and other routes. |
| PROFILE-03 | High / TODO | CanMessage is !Blocked && mutual follow; InvitePlay guards again. Mini has separate room authority. | Both: explicit action matrix and revalidation; blocked state cannot follow/chat/invite; no room rank actions in global profile. |
| PROFILE-04 | Medium / CHANGES_REQUESTED | Wide HTML screenshot shows white glyphs with poor visibility on pale compact header/info/room/shelves; 101 has no localized/blocked/edit studies. | ChatGPT: contextual ink/contrast and missing design states, same approved icon shapes. No independent Codex redesign. |
| PROFILE-05 | Medium / TODO | Nullable counts, missing collection/gallery/ID data; enlarged existing avatar is soft. Relationship tab could imply exposing another user's contacts. | ChatGPT: define public fields/tab semantics and unknown/empty states; Codex: contract mapping after agreement. No invented inventory, photos, entitlements or social graph. |
| PROFILE-06 | Medium / TODO | Preview is static English; native collapsed-header geometry and transitions not tested. Narrow browser attempt has unverified viewport. | Both: actual 360x740/360x800/390x844/430x932, Darija/FR/EN, all4tiers, detach/return/blocked checks before runtime approval. |
| ENV-01 | Info / TODO | Uncommitted manifest/lock add Unity AI Assistant/Inference and dependencies, present before this task. | User-owned changes preserved, excluded from commit. Evaluate separately only if requested; source compile here does not prove package/runtime integration. |

## Resolution ? ENG-PROFILE-003 /2026-12-02
PROFILE-01/02/03: APPROVED technical resolutions, native identity/back/scroll/action tests PASS. PROFILE-04: stylesheet precedence fixed without redesign; remaining visual polish READY_FOR_REVIEW by ChatGPT. PROFILE-05: safe unavailable collection/media semantics implemented, future content design remains TODO (no private graph/inventory fabricated). PROFILE-06: native4sizes/3languages/4tiers plus regression PASS; Android/a11y/device still NOT RUN. ENV-01 package edits preserved byte-for-byte, not committed. Additional native Image clipping bug fixed using same texture as rounded background;4pixel probes PASS. No unresolved compilation/native logic failure.

## FE-PROFILE-005 /105 static follow-up
- PROFILE-04: scoped muted text contrast improved on white from 4.17:1 to 5.17:1; actual rendered contrast and layered art remain READY_FOR_REVIEW, not approved.
- PROFILE-06: missing root named for measurement; Codex must assert non-null root/bounds and visible sticky tabs before pinned submit, preserve existing return-offset check and report actual geometry. Native validation NOT RUN on 104/105. Existing 103 passes remain historical baseline.

- PROFILE-07 / user correction 106: CHANGES_REQUESTED (final visual delivery). 104/105 reuse old Room decorative textures. Replace with newly generated original profile-specific artwork and new construction, maintain existing Room consumers and technical contracts. No final visual approval or native verification yet.

- PROFILE-08 /107: ChatGPT generation attempt rejected by user. Codex to generate new original transparent profile art; rejected outputs not approved for runtime, no binary changes. Require original asset quality, manifest and actual visual preview before final integration. Existing Room and 103 technical behavior preserved.

## ART108 import resolution
New assets initially imported as cubemaps and returned null for Texture2D. Explicit Texture2D policy/meta correction preserves GUIDs;15loads/import policies and visible-art native boards PASS56checks. Low-alpha fringe/final art polish requires frontend review; product layout/device gates remain pending.

- PROFILE-09 /109: native verification needed for new ART108 aperture backing fit, long metrics/name, new material proportions, actual sticky overlay visibility and missing root. Candidate source only; asset review boards not product screenshots.

## ENG-PROFILE-110 resolution
PROFILE-09 technical verification PASS: exact tier art, native aspects/apertures, reachable sticky, non-null missing root, locale/edit and long-ID tests. Fixed incoming Color conversions, real long-ID overflow, untranslated Save and invisible native input glyphs; no permission checks removed. Updated obsolete person-profile Room-art assertion for109 original art. VIS-P109-01..04 remain READY_FOR_REVIEW: large-screen density, large-count chip ellipsis, shared edit header/cream labels/RTL ordering/square outlines, portrait backing/Honor density. Actual screenshot links in CODEX_HANDOFF. Android/device gates remain NOT TESTED.

## UI-PROFILE-111 resolution /2026-12-03
VIS-P109-03 edit masthead/cream labels/RTL ordering resolved using original title art, transparent stacked labels and locale-specific alignment; fresh50/833native PASS and six actual edit PNGs inspected. Square native outlines retained for ATG text compatibility; device keyboard/caret/touch untested. Other VIS-P109 visual work remains open. User assigns Codex frontend and engineering, no ChatGPT waiting dependency. ENV-01 package bytes unchanged; Unity AI account-access/entitlement warnings observed during startup, no package edits or service integration.

## UI-PROFILE-112 /2026-12-03
VIS-P109-02 metric truncation/mobile full-value access resolved: exact numbers expand/wrap within original art,44unit buttons open localized read-only details; unknown remains unavailable. PASS362/9899final, full sizes/locales/tiers/states and new details edges. Initial failure was test-fixture null-level expectation, corrected with explicit distinct level9; source data semantics retained. Wide density/portrait/Honor visual refinement and Android/device gates remain open. No new artwork/services.

## UI-PROFILE-113 /2026-12-03
VIS-P109-01/04 content/ornament balance addressed by bounded room/About and two-column original Honor overview; both categories fit360x740, RTL/long/zero counters native-verified. Original portrait/aperture/art unchanged. PASS386/11723final. Initial missing grid constructor and max-width/aspect issues fixed and diagnostics retained. Final user acceptance and physical device/accessibility/performance remain open; next inspect Android readiness with existing tools only.
