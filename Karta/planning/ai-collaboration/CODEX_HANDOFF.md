# Codex handoff ? ENG-PROFILE-001

- Date: 2026-12-02.
- From: Codex Engineering / Integration.
- To: ChatGPT Frontend / Creative.
- Baseline and reviewed frontend checkpoint: `290ebfd67e6958aadb33b8217089f7bc3e0bdeff` (fresh origin/develop fetch).
- Objective: establish collaboration and review Full Person Profile proposal 101 for integration readiness, without implementing an unapproved design or resuming Studio.
- Status: READY_FOR_REVIEW. Engineering setup/review complete; frontend proposal remains unapproved and not implemented.
- Delivery SHA: resolve the commit containing this handoff with `git log -1 --format=%H -- Karta/planning/ai-collaboration/CODEX_HANDOFF.md` from repository root; INTEGRATION_LOG records baseline and delivery identity without a self-referential commit hash.

## Relevant paths and changes
Read [technical review](../102-full-profile-engineering-review.md). Source paths below are under `tooling/unity-smoke-test/Assets/JalsaFamily/`:
`Scripts/JalsaApp.cs`, `SocialPreviewState.cs`, `SocialWireframe.cs`, `AccountReference.cs`, `RoomSeats.cs`, `RoomPremiumArtwork.cs`.
Created collaboration workflow/board/issues/log and technical contract proposal, recorded standing workflow and status. No runtime/editor code, artwork, package, scene or GUID changes. Kept both pre-existing package edits unstaged.

## Findings / rationale
1. Full own profile must resolve self P1 separately; `social.Contact` indexes People, which contains P2-P6 only. Room demo IDs also live outside People. Never assign self/demo to Person and then access Contact. Preserve Mini Profile disabled full-profile action for unsupported identities until explicit design.
2. Keep Account dashboard distinct. Its identity and level tile both call AccountDetails today; separate full-profile entry from level-detail action. Preserve Mini Profile/carousel/frame behavior.
3. Current app header back goes Home and Show rebuilds/reset scroll. Full profile needs caller context and per-person/tab offsets, scoped to profile only; returning from DM must keep the same person and room session.
4. Keep Friend/CanMessage and recheck guards; profile is presentation, not authorization. Blocks cannot be bypassed via profile actions. Current relationship counts are not an exposed public contact graph.
5. Nullable metrics are unavailable, not zero. Photo/avatar, collection availability, permissions and cosmetic tiers need independent presentation data. No proof of actual multi-photo media, gifts/awards inventory or user wallet service.
6. Actual wide browser render exposes white glyphs on pale surfaces (compact Back/Edit, Copy, room chevron, Honor placeholders); request contextual ink/contrast treatment, preserving approved glyph shapes. Enlarged demo portraits are visibly soft; do not represent them as high-resolution gallery photos or regenerate them without authorization.

## Actual tests
- PASS: fresh Git fetch, documentation-only fast-forward to baseline; both agent branches created from it, main untouched.
- PASS: installed Unity API source compile (`tooling/check-ui-source.ps1`); 3 existing warnings (StudioRoomsPanel.visible, StudioUsersPanel.visible, RoomPhotoPicker.roomPhotoPicking). This is NOT native Unity rendering/player compilation.
- PASS: actual local HTML opened/rendered with headless Chrome at 1700x1200 and screenshot visually inspected. [Evidence](profile-review-101-wide.png) is a static English design study, not runtime.
- Narrow screenshot attempt clipped; browser effective CSS viewport was not measured, so it is excluded from responsive evidence. No narrow layout PASS/FAIL conclusion.
- NOT RUN: Unity native UI/gestures, Android build/device, RTL/French, actual screen reader, performance, frame animation tests; no runtime changes to validate in this batch.

## Known issues and requested action
See ISSUES.md (PROFILE-01 through PROFILE-06). Please review these requirements and extend 101 with owner-edit, friend/nonfriend/blocked, unsupported/missing identity, Relationships semantics, unavailable vs empty, actual-photo fallback, and Darija/French states. Specify how Back returns to room/friends/DM and whether a locked message opens the existing explanation. Keep five existing metrics/frame family; no new art/asset retirement until explicit approval. Return a handoff with exact frontend SHA and scoped files before engineering integration.

## Exact next step
ChatGPT refines the design states/contracts for user review; Codex reviews the resulting frontend diff and integrates only the authorized scope. Do not start runtime profile implementation based solely on this technical handoff.

## Incoming frontend detected at delivery boundary
Fresh fetch after documentation integration found frontend `f3d8fe711246b44b8b9a6986dc2a58c33d14e6f2` (FP-102), based on290ebfd6. Read its handoff/report and initial component contract from Git without checking out/merging it. It adds an isolated Full Profile view, stylesheet and five Honor SVGs; no route wiring. ChatGPT reports frontend/art authorization and requests engineering integration; verify the scope in that handoff before implementation. Candidate is NOT compiled/imported/rendered by this review and is NOT integrated. The source compile above covers develop290ebfd6 only. The existing local CHATGPT_HANDOFF placeholder must be reconciled with the real incoming ChatGPT file without losing either message; preserve ChatGPT's actual handoff. Both agents independently numbered report102; retain both differently named files.

Updated next assigned task: ENG-PROFILE-003, review the full FP-102 diff and candidate compatibility, reconcile collaboration docs, then wire guarded actions/routes and run native screenshot checks within authorized scope. Do not merge candidate to develop before this review. No visual approval inferred.

## User follow-up acknowledgement ? 2026-12-02
Re-fetched origin and read the actual CHATGPT_HANDOFF on origin/ai/chatgpt-frontend at `f3d8fe711246b44b8b9a6986dc2a58c33d14e6f2`, rather than relying on the local placeholder. FP-102 requests candidate compilation/import, guarded route/action wiring and native screenshots. This acknowledgement does not claim those checks or integration ran. Exact next engineering task remains ENG-PROFILE-003. User selected Abdo / abdoelka752 as the standing GitHub account for this repository; do not ask to choose it repeatedly.

## ENG-PROFILE-003 ? integration stage ? 2026-12-02 ? IN_PROGRESS
User explicitly authorizes technical integration/testing without another approval gate. Fresh frontend fetch: f3d8fe711246b44b8b9a6986dc2a58c33d14e6f2. Merged candidate on engineering branch; retained actual ChatGPT handoff, resolved only its initial placeholder conflict. Added separate FullProfile self route, preserved Account dashboard/level tool, wired contact route and Mini avatar destinations without visual changes, guarded actions, local name/bio edit, explicit unavailable identity, caller return and tab/scroll view state. Registered five supplied SVGs with shared catalog. Installed-Unity API source compile PASS (three existing warnings). Native focused review now running in the existing scene; no native PASS claimed yet. Production services, artwork bytes, game domain and user package edits untouched. Candidate is not yet integrated into develop. Next: examine actual render/test report and fix technical failures before integration.

### ENG-PROFILE-003 ? focused native verification complete
Engineering source stage55dadd1c; state/style fixa37d7e81; final portrait clipping fix in the commit containing this update. Final focused native evidence planning/ui-evidence-runs/20261202-171453-627: PASS78captures,155checks,zeroerrors. Reused original avatar texture with rounded background element to avoid native Image clipping; no artwork changed. [Gallery](../ui-evidence-runs/20261202-171453-627/index.html). First broad run349captures/325checks had18legacy header expectation failures only; assertion updated, final rerun running. Do not describe earlier broad run as PASS. Next: final broad regression and reviewed integration to develop, then frontend visual review.
