# Shared task board

Updated 2026-12-02. Baseline `290ebfd67e6958aadb33b8217089f7bc3e0bdeff`. No continuous polling; fetch at next task start.

| ID | Owner | Status | Scope / files | Source / next action |
| --- | --- | --- | --- | --- |
| ENG-PROFILE-001 | Codex | READY_FOR_REVIEW | collaboration docs, report102, AGENTS/memory/STATUS; no runtime | Reviewed `290ebfd67e6958aadb33b8217089f7bc3e0bdeff`; delivery is commit containing CODEX_HANDOFF; integrate documentation after checks. |
| FE-PROFILE-002 | ChatGPT | TODO | proposal101 and design states only, frontend handoff | Address PROFILE-01..06; confirm contract/visual scope with user before runtime work. Proposed assignment, not claimed started. |
| ENG-PROFILE-003 | Codex | TODO | future authorized profile diff + targeted native checks | Depends on frontend source SHA and explicit implementation scope. No code ownership claim yet. |
| STUDIO-PAUSED | Unassigned | BLOCKED | Studio10.6.7 | Intentionally paused by user; no automatic dashboard continuation. |

Shared runtime files are reserved for neither agent during this documentation-only batch. Claim precise files here before an implementation turn and inspect both branches for conflicts. Package manifest/lock have pre-existing local modifications; do not stage or reset them.

### Incoming FP-102 at delivery boundary
`f3d8fe711246b44b8b9a6986dc2a58c33d14e6f2` arrived on origin/ai/chatgpt-frontend while ENG-PROFILE-001 was being published. FP-102 is READY_FOR_REVIEW per ChatGPT; ENG-PROFILE-003 is now the exact next assigned task (candidate source/native review and scoped integration). FE-PROFILE-002 requests are review criteria against that candidate, not a claim that frontend work has not started. Incoming ChatGPT handoff must replace the initial placeholder through conflict-aware reconciliation; never choose the entire engineering tree over frontend. Candidate not integrated or compiled here.

## ENG-PROFILE-003 completed engineering review ?2026-12-02
Engineering: APPROVED for develop integration; frontend visual review: READY_FOR_REVIEW. Source stages55dadd1c/a37d7e81/f1097eb1. PASS final78profile/155checks +349app/325checks; source bindings pass, zero final native errors. See latest CODEX_HANDOFF. Next owner ChatGPT: FE-PROFILE-004 (TODO), actual-screenshot visual review/refinements; preserve technical contracts and identify files/SHA before shared edits. ENG-PROFILE-003 is no longer waiting for user permission. Android/device remains separate untested follow-up.

- ENG-PROFILE-003: INTEGRATED to remote develop at `83c497f9dca3fd71f10c9855ce46f57d5e15da89`; FE-PROFILE-004 remains TODO / frontend visual review. Engineering native/source tests complete as reported; actual device test not claimed.


- FE-PROFILE-004 / FP-104: READY_FOR_REVIEW (frontend branch only). User-directed full visual reset; see report104. Scope JalsaFullProfileFrontend.cs, JalsaFullProfile.uss, narrowly scoped unavailable/edit text presentation in FullProfileIntegration.cs. Codex native review pending; no asset deletion.

- FE-PROFILE-005 /105: READY_FOR_REVIEW — ChatGPT static review and two scoped frontend source fixes (JalsaFullProfileFrontend.cs, JalsaFullProfile.uss); parent 4b3ac5d8, develop eb855dfd. Next owner Codex, native review 104+105; no native run, asset deletion or develop integration in this stage. Report105 records exact verification requirements.

- FE-PROFILE-006 /106: CHANGES_REQUESTED on 104/105 final visuals; ChatGPT owns new construction and original transparent asset production/bindings. Codex final visual integration waits for new frontend candidate. Documentation checkpoint only; no source/assets/test changes.

- FE-PROFILE-007 /107: CHANGES_REQUESTED. Codex owns new original artwork generation/preparation/import; ChatGPT owns UX and construction/visual review. User rejected ChatGPT generated candidates; no candidate assets committed. Next: Codex original artwork batch and manifest; coordinate bindings, then native review. Do not merge 104/105 as final.

## ART-PROFILE-108 ? IN_PROGRESS
Codex owns original15asset production in JalsaFullProfileArtV1 + catalog/importer/manifest. ChatGPT owns next construction/visual review; coordinate through handoff, do not bind rejected104/105 as final. Frontend baseline0634b981; brief saved.

## ART-PROFILE-108 completed production
READY_FOR_FRONTEND_REVIEW:15original assets, final native3captures/56checks PASS. See latest CODEX_HANDOFF. Codex namespace reservation ends at delivery; ChatGPT may bind reviewed keys in new construction, report exact SHA/files. Final visual approval and product regression pending.

- FE-PROFILE-109: READY_FOR_REVIEW. New original art construction source in JalsaFullProfileFrontend.cs, JalsaFullProfile.uss and narrowly scoped FullProfileIntegration.cs presentation. Codex next: native profile and broad regression/screenshots. Report109 records exact checks. No native run here.

## ENG-PROFILE-110 IN_PROGRESS
Codex claims Checkpoint109 cc28f1ee integration, FullProfileNativeReview.cs and scoped compatibility fixes after actual native evidence. Original artwork/frontend construction preserved. Full cross-product four sizes x three languages x four tiers x six states, extra edit/Relations/long-copy, sticky guards and broad app/Room regression; screenshots/handoff required.

## ENG-PROFILE-110 completed technical review
APPROVED technical integration; READY_FOR_VISUAL_REVIEW. Incoming109 cc28f1ee; source c59071d6/679dc895, screenshots4bc6110b. PASS338/4049 +349/325; see report110/handoff. FE-PROFILE-111 ownerChatGPT: visual corrections from actual338gallery. Shared UI files released for coordinated frontend changes; no backend/Studio.

## UI-PROFILE-111 COMPLETED /2026-12-03
Codex owns frontend visual review and engineering by new user instruction. Bounded edit-drawer polish in FullProfileIntegration.cs/JalsaFullProfile.uss with focused FullProfileNativeReview guards and actual screenshots. Preserve art and native text clipping fix; no wait for ChatGPT.

PASS50captures/833checks/0errors and source binding. Six actual edit PNGs inspected; gallery/report111 published. Codex owns UI/UX and engineering by user instruction; historical ChatGPT waiting gates superseded. Next: count readability/wide density review, preserving artwork and no backend/Studio. Android/device NOT TESTED.

## UI-PROFILE-112 COMPLETED /2026-12-03
Codex claims JalsaFullProfileFrontend.cs, FullProfileIntegration.cs, JalsaFullProfile.uss and FullProfileNativeReview.cs for exact metric readability/read-only details and native evidence. No assets/domain/packages or Room changes.

PASS final362captures/9899checks/0errors, source binding and actual PNG review. Initial fixture failure corrected/documented; full rerun passed. Next bounded Codex visual review: wide-profile density/ornament balance. User artwork/packages preserved; Android/device not tested.

## UI-PROFILE-113 COMPLETED /2026-12-03
Codex claims JalsaFullProfileFrontend.cs, JalsaFullProfile.uss and FullProfileNativeReview.cs for bounded content/Honor density. Original assets/domain/Room/packages preserved.

PASS final386captures/11723checks/0errors, source binding and seven actual screenshot reviews. Construction/aspect findings corrected without weakening checks; original art/Room/packages preserved. Next Codex task: Android readiness/device audit using existing toolchain, no new SDK/backend/Studio.

## REFERENCE-114 COMPLETED /2026-12-03
Codex found canonical screenshot library, reviewed8originals and current113comparison, added source guide/coverage and standing AGENTS/PROJECT_MEMORY decision. No runtime/art changes. Read-only external Android tool/device inventory recorded, no device attached/build claim. Next configured-toolchain compatibility/local APK using existing tools only.

## UI-PROFILE-115 COMPLETED /2026-12-03
Android/APK continuation cancelled/deferred by user; current screen Full Profile only. Codex claims FullProfileIntegration.cs/JalsaFullProfile.uss plus focused review harness/hooks. No unrelated screen tests, assets/packages or backend.

UI-PROFILE-115 completed: original More drawer consistency,42fresh captures/1210native checks/0errors; editor/player compile PASS. Android deferred; next stays Full Profile. See115 and CODEX_HANDOFF.

## UI-PROFILE-116 COMPLETED /2026-12-03
Local edit validation/counters,36actual captures/1476checks PASS; editor/player compile and preservation PASS. Profile only, original art retained. Next final profile review/consolidation; Android and other screens deferred. See116/CODEX_HANDOFF.

## UI-PROFILE-117 COMPLETED /2026-12-03
Bounded profile tab reuse/no-op and focused performance review.24final actual captures/1080checks PASS; baseline diagnostics documented.90dispatch median90.317ms ->36.476ms (synchronous editor cost only). Original visuals preserved. Next Rooms list only after profile consolidation; Android/services deferred. See117/CODEX_HANDOFF.

## UI-ROOMS-118 COMPLETED /2026-12-03
Directory44unit responsive actions and list-only refresh.72actual captures/2520native checks PASS, source compile/preservation PASS. Only Rooms tested; accepted art retained. Next Join-by-code drawer/local navigation within Rooms. Android and unrelated screens deferred. See118/CODEX_HANDOFF.

## UI-ROOMS-119 COMPLETED / backend transition2026-12-04
84actual captures/816checks PASS. User switches to backend/logic; next application boundary, UI preserved. See119/CODEX_HANDOFF.

## BACKEND-120 COMPLETED /2026-12-04
User changes priority to backend/logic. Pure Ronda application boundary +23application specs PASS;68existing groups/500rounds/18000replays PASS. UI/rules source preserved. No HTTP/auth/DB/durable/server SDK claim. Next host/persistence command contracts then local transport verification. See120/CODEX_HANDOFF.

## SDK-121 COMPLETED /2026-12-04
Project-local SDK10.0.404 installed and usable; real Release builds/23application+68rules groups PASS,500rounds/18000replays. See121/sdk-test-result. UI/domain preserved. Next host/persistence contracts then local transport.

## BACKEND-122 COMPLETED /2026-12-04
Recovery coordinator/atomic-store contract;39application+68rules groups PASS, Roslyn39PASS. Test-double faults/CAS/response-loss/privacy verified; actual durable adapter and HTTP remain next. See122. No UI/domain change.

## BACKEND-123 COMPLETED /2026-12-04
Real local SQLite atomic store;20disk/process/crash/integrity groups+39application+68rules PASS. Locks/audit/license inventory retained, no UI/domain/Unity package change. Next loopback HTTP/test identity integration. See123.

## BACKEND-124 COMPLETED /2026-12-04
Loopback HTTP prototype with synthetic identity;22actual Kestrel/CLI+SQLite tests PASS, locked builds clean. Domain/SQLite/UI preserved. Next typed client/pending-command/reconnect handling before UI integration. See124.

## BACKEND-125 COMPLETED /2026-12-04
Typed local client/pending lifecycle;23real-loopback+injected-fault groups PASS, locked clean build. UI/backend/domain/native dependencies unchanged. Next portable Unity boundary/native transport/editor-local checks. See125.

## BACKEND-126 COMPLETED /2026-12-04
Portable core/single source;25client groups and installed Unity source binding PASS. No Unity transport/runtime integration claim. Next native local adapter plus focused actual editor probe; preserve current practice/UI. See126.

## BACKEND-127 COMPLETED /2026-12-04
Codex: new client-unity runtime/editor package, core adapter friend, explicit local package dependencies, focused protocol/native tooling/evidence.17actual editor +5desktop groups PASS. Existing UI/backend/rules/user package additions preserved. Next opt-in Ronda presentation/command bridge; no scene/player/AOT/Android proof yet. See127.
