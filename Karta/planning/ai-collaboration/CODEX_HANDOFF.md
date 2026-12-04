# BACKEND-127 - COMPLETED NATIVE LOCAL TRANSPORT -2026-12-04

Registered portable core + separate UnityWebRequest loopback package with installed explicit Newtonsoft3.2.2. Main-thread dispatch/abort, capped body/total deadline, strict JSON/Unicode, closed-context suppression and opt-in composition component; normal local practice/UI untouched. PASS17actual Unity editor native requests to real API+synthetic fault proxy and5desktop codec groups/10000mutations. Same-body replay after real commit/drop, no redirect forwarding, privacy/access, cancellation/disposal/body cap/timeout verified. [127](../127-unity-native-local-client.md), [native](../backend/unity-client-native-result.json), [protocol](../backend/unity-client-protocol-result.json), [preservation](../backend/unity-client-preservation.json). Initial8/9native and4/1codec diagnostics retained; full final reruns pass. Exact17native/5desktop groups only; earlier suites historical. No screenshots/visual changes. Edit-mode pump proof, NOT scene component lifecycle/player/AOT/device/latency/auth/public proof.955existing files and previous package entries preserved; automatic Android App UI define cleaned up only after exact-delta check. Next opt-in existing Ronda view/command bridge and focused room interaction; no Android/new visuals. Frontend unchanged2dbe6b07; existing user AI/artwork changes remain excluded.

# BACKEND-126 - COMPLETED PORTABLE CORE -2026-12-04

Extracted netstandard2.1/C#9 contracts, snapshot validation, session/pending controller and monotonic clock to local com.jalsafamily.client-core; desktop net10 adapter references it. No copied source or server/JSON/UnityEngine dependency. PASS25desktop-client groups incl actual Kestrel/SQLite and injected faults, locked clean Release, installed Unity netstandard2.1 API binding. [126](../126-portable-client-core.md), [tests](../backend/client-core-test-result.json), [compatibility](../backend/client-core-compatibility.json), [preservation](../backend/client-core-preservation.json). UPM core prepared but NOT registered/composed yet. Unity process absent on inspection; no editor/runtime/HTTP/AOT/Android claim. No UI changes/screenshots or backend edits; unrelated package/artwork dirty state preserved. Next native local transport/lifecycle and actual editor probe before gameplay integration. Fetched frontend2dbe6b07; no newer frontend changes.

# BACKEND-125 - COMPLETED TYPED CLIENT -2026-12-04

Framework-only client/Jalsa.Client targets net10, no server/rules/storage/NuGet refs. Immutable typed public views/play intent; fixed synthetic session/origin, bounded strict response decode and body deadline. One pending command, explicit same-ID/body retries, monotonic Retry-After, no queue/automatic flush, closed/access-lost contexts discard late private publication. PASS23actual Kestrel/SQLite+injected-fault client groups, locked Release0warnings/errors, complete36move typed round. [125](../125-typed-client-and-pending-commands.md), [result](../backend/client-test-result.json), [preservation](../backend/client-preservation.json). No UI/domain/API/SQLite change/screenshots. No client-process persistence/Unity/AOT/auth/TLS/WAN/Android claim. Existing suites not rerun. Next portable Unity-compatible contracts/controller and Unity-native adapter/editor-local tests; do not put net10or server SQLite code into Assets.

# BACKEND-124 - COMPLETED LOOPBACK HTTP -2026-12-04

Server-only Jalsa.LocalApi, explicit test-only identity/127.0.0.1, strict4096byte/depth4/six-field JSON, filtered snapshots, stable bounded errors/rate limits; existing SQLite/domain/UI untouched. PASS22real Kestrel HTTP+CLI groups, locked Release0warnings/errors. [124](../124-local-http-api.md), [final](../backend/http-test-result.json), [preservation](../backend/http-preservation.json). Initial configuration failure1/21and chunked reset21/1retained; writable isolated provider and separate8192transport cap fixed behavior, final413tests pass. No screenshots/visual changes. Historical123tests not rerun. Run tooling/run-local-api.ps1 -SeedDemo. Mock selectors are not production auth; no public/TLS/WAN/Unity/Android claim. Next typed client/pending retry/reconnect integration tests, preserve UI.

# BACKEND-123 - COMPLETED LOCAL SQLITE -2026-12-04

Server-only SQLite atomic CAS/state/result/outbox adapter, versioned strict bounded private DTOs, locked Microsoft.Data.Sqlite10.0.15/SQLitePCLRaw2.1.13(native3.53.3). Application only gains replay-validation method; domain/UI/Unity dependencies unchanged. PASS20actual disk/process/abrupt-kill/integrity groups+39application+68rules/500rounds/18000replays,0warnings/errors. Initial4child-fixture failures corrected to actual dealt card, final20PASS. [123](../123-local-sqlite-persistence.md), [SQLite](../backend/sqlite-test-result.json), [audit](../backend/sqlite-package-audit.json), [preservation](../backend/sqlite-preservation.json). No visual change/screenshots; no power-loss/backup/Postgres/public/auth/HTTP/Android claim. No external service. Next loopback-only HTTP with explicit trusted test identity and bounded/private DTO integration tests.

# BACKEND-122 - COMPLETED RECOVERY CONTRACT -2026-12-04

Implemented RecoverableRondaMatch + server-only versioned definition/history and IRondaMatchStore atomic CAS/result/outbox seam. Original InMemoryRondaMatch/domain/UI/art untouched. Current permission checks and private projections preserved; corrupt schema/ruleset/history fail closed. Same-command response-loss retry returns original result, bounded CAS retries. PASS SDK39application groups+68rules groups/500rounds/18000replays,0warnings/errors; Roslyn fallback39PASS. [122](../122-recoverable-command-contract.md), [SDK](../backend/sdk-test-result.json), [preservation](../backend/recovery-preservation.json). Initial new-test card operator compile failure fixed; final reruns pass. In-memory conformance double only: no database/process/disk/realtime/HTTP/Android/throughput claim. No screenshots: no UI changes. Next local durable adapter conformance, then local HTTP; no public/paid deployment.

# SDK-121 - COMPLETED -2026-12-04

User explicitly authorizes actual SDK installation. Pinned project-local .NET10.0.404 from official checksum-verified Microsoft ZIP; .NET/ASP.NET10.0.15 available. Added setup/CLI/test scripts; no system PATH or Unity package changes. PASS real Release builds0warnings/errors,23application groups +68existing groups/500rounds/18000replays. Repeat setup/--info PASS after fixing argument forwarding, final full rerun PASS. [Report121](../121-local-dotnet-sdk.md), [evidence](../backend/sdk-test-result.json). Build/cache/download binaries ignored. Existing rules output override remains outside package source. First SDK launch created an untrusted local development certificate, no trust/service action. No visual changes/screenshots required; HTTP/auth/DB/device/Android NOT TESTED. Next host/persistence contracts then local API transport; no public/paid deployment.

# BACKEND-120 - COMPLETED FIRST APPLICATION SLICE -2026-12-04

User explicitly moves to backend/logic. UI119 closed and pushed00c6e804; backend stage preserves all UI/art and existing rules source. Added `backend/Jalsa.Application/Matches/InMemoryRondaMatch.cs`, SDK project/README and standalone application specs/runner. No transport/auth/db/provider/package install.

Immutable host roster maps verified actor to seat; actor identity is separate from untrusted request DTO. IMatchAccessPolicy is a trusted host boundary, not authentication. Lock serializes one in-process round; existing engine enforces rules, revision and actor-scoped retry/conflict before stale rejection. Access rechecked before retries. Filtered immutable private/public snapshots, no raw state/deck or client seat/outcome. Bounded accepted-command journal already exists in finite domain round; no duplicate cache. Future host must provide verified identity/current access/server-prepared deck.

PASS23application executable groups including32parallel duplicates/32competing commands, privacy/revocation/seat/turn/card/version/match checks, retry/conflict/isolation, complete36moves and closed-round rejection. PASS68unchanged rules/practice/room groups plus500deterministic rounds/18000replay commands. [Results](../backend/application-test-result.json), [existing regression](../backend/ronda-practice-test-result.json), [preservation](../backend/application-preservation.json), [120](../120-backend-application-boundary.md). No runtime/performance benchmark. Initial runner native-DLL references and script-signing execution corrected and documented. No machine execution-policy change.

No .NET SDK installed; local source tests use existing Unity Roslyn/.NET8.0.10 only. netstandard2.1/net10 SDK build/restore, HTTP/auth/db/serialization/durable restart/multi-host/entropy/rate-limit/backpressure/device proof remain NOT TESTED/unimplemented. Official .NET10LTS and ASP.NET10 rate-limit/auth ordering refreshed in backend research. No public deployment/SDK install/paid service activated. Main protected and user package/catalog/meta/recovery changes excluded.

Next backend slice: host/persistence contracts for verified actor, durable command results, atomic state+idempotency commit and authorized projections; then local ASP.NET transport/supportable SDK verification. Do not present an in-memory lock as distributed authority. No further UI edits requested.

---

# UI-ROOMS-119 - COMPLETED / BACKEND TRANSITION -2026-12-04

Final existing-editor [84actual drawer gallery](../ui-evidence-runs/20261203-204516-309/index.html),816checks/0errors,4sizes/3languages/7states. Source editor/player compile PASS. Explicit separate local PreviewJoinCode fixture123456 maps room-p2, unknown no arbitrary game-room fallback; existing closed-room check retained. Arabic/Eastern digits normalize, error clears on genuine edit, cancel retains directory,44unit close/controls, unclipped native input. [Report119](../119-rooms-code-drawer.md), [preservation](rooms119-preservation.json). Initial40assertion failures and Unicode issue fixed/documented. Actually opened final Darija narrow unknown sample; no destination-screen/Android/backend claims.

Latest user2026-12-04: move to backend and logic. UI remains preserved; no more drawer scope. New backend slice starts from actual existing rules, no rewrites, APK/cloud/paid deployment. Main protected; user package/catalog/meta/recovery changes excluded.

---

# UI-ROOMS-118 - COMPLETED - 2026-12-03

User next advances to the planned Rooms directory single-screen slice. Filters/follow now rebuild only list, keep header/own-card/people/filter controls, no-op repeated selected filter. Reads current local room state on refresh; room follow does not grant membership. Own/create gate unchanged. Scoped44unit actions, responsive equal-width filter tabs, bounded follow side column, full-title tooltip/ellipsis and Discover selected underline. Original approved artwork unchanged; no generation/services/new logic subsystem.

PASS final72actual PNGs/2520checks/0errors:4sizes360x740/360x800/390x844/430x932;Darija/French/English;followed/joined/recents/discover/empty/no-own-long. [Actual gallery](../ui-evidence-runs/20261203-202619-165/index.html), [report](../118-rooms-directory-responsive.md), [preservation](rooms118-preservation.json). Tests cover ordered filter IDs, single active filter/own-create entry, empty state,44unit/horizontal bounds, retained controls/list references and follow/membership separation. Source editor/player compile PASS(existing warnings). Earlier72/2448PASS run prompted visual active-Discover correction, final rerun includes explicit active check; initial harness compile errors fixed before reviews.

Opened final [Darija narrow Discover](../ui-evidence-runs/20261203-202619-165/Rooms-Darija-360x740-discover.png), [French narrow create/long-name](../ui-evidence-runs/20261203-202619-165/Rooms-French-360x740-no-own-long.png), [English wide empty](../ui-evidence-runs/20261203-202619-165/Rooms-English-430x932-empty.png). Relevant retained original room-entry card freshly reviewed plus supplied My chat room reference and historical Unity list. No media/identity copying. Gallery builder reused with optional screen title; original profile default unchanged.

Profile/Room/domain/assets/fonts/settings/user package hashes preserved, unrelated catalog/meta/recovery/package edits excluded. No LiveRoom/profile/other-screen suites; no actual destination navigation proof, Android/device keyboard/touch/a11y/frame timing/backend/Studio. Main protected; frontend fetched2dbe6b07 unchanged. Next: Rooms Join-by-code drawer/local validation and navigation checks only, finish current flow before Messages. No whole-app performance claim from reducing route rebuilds.

---

# UI-PROFILE-117 - COMPLETED - 2026-12-03

User requests phase two and faster UI; retained screen-by-screen scope. Source showed every tab tap reconstructs content, including same active tab. Original Full Profile visuals unchanged: lazy per-mounted-snapshot body reuse, same-tab no-op, no global/account cache. At most three small tab bodies; fresh route/save constructs fresh tree and permissions. No art/services/packages/toolchain work.

PASS final [actual24gallery](../ui-evidence-runs/20261203-200617-434/index.html),1080native checks/0errors,4sizes/3locales; source editor/player compile with existing warnings; [preservation](profile117-preservation.json). Reuse identity, same-tab no-op, scroll restore and edit-save fresh bio verified. [Darija compact Honor](../ui-evidence-runs/20261203-200617-434/Profile-Darija-360x800-honor-reused.png) and [English expanded Profile](../ui-evidence-runs/20261203-200617-434/Profile-English-430x932-profile-reused.png) actually opened. Relevant original Honor screenshot freshly inspected; organization/material preserved.

[Measurements/limits](../ui-evidence-runs/20261203-200617-434/performance-comparison.json):12batches x90dispatches median90.317ms ->36.476ms (59.61%lower synchronous dispatch cost). Excludes layout/render/frame time/startup/device; not whole-app speed claim. Allocation API returns0in Mono baseline/final; unavailable, no zero-allocation claim. Bounded retention not heap-profiled. [Baseline CSV](../ui-evidence-runs/20261203-200330-898/profile-tab-cost.csv) and [final CSV](../ui-evidence-runs/20261203-200617-434/profile-tab-cost.csv). Baseline60diagnostic failures:48old-tree reuse failures +12blank-name save fixture failures corrected before final. Intermediate0frame run interrupted for scroll coverage.13/24pixel-identical RGB comparisons; other11include preserved-scroll/compact-state differences, not blanket pixel equality. See [117](../117-profile-tab-performance.md).

Remaining: profile final visual acceptance, then inspect Rooms list as one next screen with its own reference/snapshot tests; later Messages/invitations and Home/account separately. Unknown collections/media remain explicit preview/unavailable states, not fabricated data. No unrelated suites run. Android/APK/device keyboard/touch/a11y/GPU/frame timings/backend/Studio deferred. Main protected; user package/catalog/meta/recovery edits excluded; frontend2dbe6b07 unchanged.

---

# UI-PROFILE-116 - COMPLETED - 2026-12-03

Full Profile only. Added local edit feedback: name required, localized whitespace guidance and disabled Save, recovery on typing, live40/300counters. Original ART108, unclipped native fields, save trim/cancel semantics and preview-only data retained. Guard callback as well as disabled UI. No services/packages/artwork/Android or unrelated screen tests.

PASS editor/player source compilation (existing warnings only), focused actual36captures/1476checks/0errors:4sizes360x740..430x932, Darija/French/English, empty/limit/mixed-valid states. Tests cover bounds, no elided hints, disabled-save/no mutation, recovery, exact limits, trim/save and cancel. [Gallery](../ui-evidence-runs/20261203-195050-661/index.html), [report](../116-profile-edit-feedback.md), [preservation](profile116-preservation.json). [Arabic narrow invalid](../ui-evidence-runs/20261203-195050-661/Profile-Darija-360x740-edit-empty.png), [French narrow limits](../ui-evidence-runs/20261203-195050-661/Profile-French-360x740-edit-limits.png), [English wide valid](../ui-evidence-runs/20261203-195050-661/Profile-English-430x932-edit-valid.png) all opened for actual visual review. Action remains contained; long unbroken native text scrolls horizontally rather than requiring simultaneous display. Counters count native UTF-16 field units, matching maxLength, not grapheme clusters.

User package/meta/catalog/recovery edits preserved/excluded. Frontend fetched2dbe6b07 unchanged; main protected. Android/device keyboard/touch/accessibility/performance NOT TESTED. Next: final profile review/consolidation using evidence, address demonstrated remaining profile issues only, then select next screen. Do not add speculative profile features or run other screen suites. No automatic Android/backend/Studio continuation.

---

# UI-PROFILE-115 - COMPLETED - 2026-12-03

Latest instruction: Android/APK/toolchain work deferred; finish one UI screen and only its tests before moving on. Current screen remains Full Profile. Original Room/profile artwork preserved, no new art/services/packages. More drawer reuses original profile presentation, displays full unblocked identity, keeps blocked identity hidden, and guards stale target callbacks.

PASS installed editor/player source binding (existing warnings only); fresh native **42captures /1210checks /0errors**. Four logical sizes360x740,360x800,390x844,430x932; Darija/French/English; friend/blocked/long-name More and six after-action states. Tests cover close/state preservation, block/unblock/gallery refresh, readable names,44unit contained controls, viewport bounds and stale target. No unrelated screen suite. [Actual gallery](../ui-evidence-runs/20261203-191948-187/index.html), [native JSON](../ui-evidence-runs/20261203-191948-187/unity-ui-review.json), [preservation](profile115-preservation.json).

Actual visual samples: [Darija narrow long name](../ui-evidence-runs/20261203-191948-187/Profile-Darija-360x740-long-name-more.png), [French blocked](../ui-evidence-runs/20261203-191948-187/Profile-French-360x800-blocked-more.png), [English wide](../ui-evidence-runs/20261203-191948-187/Profile-English-430x932-long-name-more.png). Narrow RTL name and French blocked samples opened from final run; original-run Darija friend and English wide also visually inspected. Title/actions readable, names not clipped, blocked identity hidden. These are native-render samples, not blanket device/accessibility approval.

Initial run20261203-191458-975:42captures, one cancel assertion failed while scheduled animation had not detached. Focused test now waits for dismissal with1s deadline; same assertions retained and final full focused run passes. Production animation unchanged. No Android build/test was performed; interrupted earlier turn was read-only research. Relevant supplied profile original was freshly opened and findings recorded in [115](../115-profile-more-drawer.md). Next: finish/review Full Profile only; do not resume Android or other screens automatically. Frontend remains2dbe6b07; main protected. Unrelated user package/catalog/meta/recovery changes excluded.

---

# REFERENCE-114 - COMPLETED - 2026-12-03

User explicitly requires permanent reference-based UI work. Canonical existing library `planning/references/reference_screenshots/`,876tracked files including prepared assets, not876reviewed screens. Eight originals freshly opened and observations/hash links saved in [guide](../references/SCREENSHOT_REFERENCE_GUIDE.md) / [coverage](../references/screenshot-reference-review114.json). PROJECT_MEMORY and AGENTS now require relevant originals before every UI/UX/artwork task, concrete findings and actual Unity comparison, preserving approved art/product decisions.

Compared scrolled/Honor sources to [actual113compact-Honor](../ui-evidence-runs/20261203-184902-547/Profile-English-390x844-compact-honor.png). Original material + live fields + persistent tabs retained; two-column Karta categories deliberately adapt vertical reference walls. No new screenshot/run/runtime/assets generated in this documentation task. No identities/messages/balances copied. Original reference-folder diff empty.

Read-only Android readiness: existing module/build menu, external adb SDK and NDK27.1.12297006, system Java17.0.20; bundled standard tool paths absent;0ADBdevices. Unity external paths/compatibility/build not verified, so not claiming APK/device PASS or failure. [Report114](../114-reference-library-continuity.md). Next inspect configured toolchain and local build using existing tools, no installs/backend/Studio. User-requested global memory note records standing reference decision only; not a roadmap. Main protected, completed documentation delivered through reviewed engineering/develop commit.

---

# UI-PROFILE-113 - COMPLETED - 2026-12-03

Codex single-owner UI/UX + engineering continuation; baseline9fe858e6. Fetched frontend2dbe6b07 unchanged, no new incoming runtime. Three runtime files only: JalsaFullProfileFrontend.cs, JalsaFullProfile.uss and FullProfileNativeReview.cs.

## Actual screenshots
| Result | Before112 | After113 |
| --- | --- | --- |
| English360x740Honor | [Before](../ui-evidence-runs/20261203-173147-564/Profile-English-360x740-honor-tier-10.png) | [Both categories visible](../ui-evidence-runs/20261203-184902-547/Profile-English-360x740-honor-tier-10.png) |
| French430x932self | [Before](../ui-evidence-runs/20261203-173147-564/Profile-French-430x932-self-tier-3.png) | [Bounded room/About](../ui-evidence-runs/20261203-184902-547/Profile-French-430x932-self-tier-3.png) |

[Darija360x740long Honor counters](../ui-evidence-runs/20261203-184902-547/Profile-Darija-360x740-honor-long.png), [French430x932zero/empty state](../ui-evidence-runs/20261203-184902-547/Profile-French-430x932-honor-zero.png), [Darija430x932tier4](../ui-evidence-runs/20261203-184902-547/Profile-Darija-430x932-honor-tier-15.png), [actual compact/pinned Honor](../ui-evidence-runs/20261203-184902-547/Profile-English-390x844-compact-honor.png), [Darija edit regression](../ui-evidence-runs/20261203-184902-547/Profile-Darija-360x740-edit.png), [all386PNGgallery](../ui-evidence-runs/20261203-184902-547/index.html).

## Changes / verification
Honor uses two mirrored columns and compact original art, preserving three unavailable slots each; title/count/notes are native. Room/About constrained to360unit content rail, About quiet lilac surface. Short profiles retain natural whitespace. No replacement art, fabricated awards/metrics, services or model changes.

PASS fresh386captures/11723checks/0errors:4sizes x3locales x4tiers x6states plus96edge and2compact/pinned. New native heading/count/column-order/initial-visibility/room-width assertions and existing aspect/metric/edit/navigation tests pass. [Native report](../ui-evidence-runs/20261203-184902-547/unity-ui-review.json), [hash/matrix verification](../ui-evidence-runs/20261203-184902-547/evidence-verification.json), [report113](../113-profile-content-balance.md). Source bindings PASS installed editor/player APIs, existing3/1warnings; final native Unity recompilation PASS. Seven final screenshots above visually reviewed.

Two initial findings documented, assertions retained: [missing grid construction](profile113-initial-native.json) from failed localized replacement, corrected with asserted ASCII block edit; [room aspect after max-width](profile113-aspect-diagnostic.json), corrected by parent content rail. Initial run snapshots/PNGs remain local diagnostics, not final evidence. [Preservation proof](profile113-preservation.json):15art hashes/GUIDs, master/Room/domain/fonts/settings/user packages unchanged. User packages/generated metadata/catalog/recovery scenes excluded.

Completed technical/visual slice, final user acceptance separate. Android build/export, physical touch/keyboard/cutouts/a11y/performance NOT TESTED. Broad349Room evidence is historical110, not fresh113. Exact next Codex task: Android readiness/device audit with existing toolchain, actual UI proof where available; no automatic SDK/engine/package installation/backend/Studio. Preserve accepted art and current candidate. Delivery SHA is commit containing this handoff; reviewed develop promotion authorized, main protected.

---

# UI-PROFILE-112 - COMPLETED - 2026-12-03

Single-owner Codex UI/UX + engineering continuation, baseline6bcd7b2c. Fetched origin; frontend remains2dbe6b07, no new runtime incoming. This stage fixes exact metric readability/mobile details, preserving original ART108 and111edit presentation.

## Actual screenshots
- [Before: French360x740truncated counts](../ui-evidence-runs/20261203-170908-391/Profile-French-360x740-long-copy.png) / [After: exact digits and wrapped badges](../ui-evidence-runs/20261203-173147-564/Profile-French-360x740-long-copy.png).
- [Darija360x740exact digits](../ui-evidence-runs/20261203-173147-564/Profile-Darija-360x740-long-copy.png).
- [English430x932read-only details](../ui-evidence-runs/20261203-173147-564/Profile-English-430x932-metric-details.png).
- [French360x740unavailable value](../ui-evidence-runs/20261203-173147-564/Profile-French-360x740-metric-unknown.png).
- [Darija360x740edit regression](../ui-evidence-runs/20261203-173147-564/Profile-Darija-360x740-edit.png).
- [All362actual PNGs / filterable gallery](../ui-evidence-runs/20261203-173147-564/index.html).

## Changes and verification
Badge faces expand60..100units, preserve3:1original texture aspect and wrap;44x44minimum transparent button targets. Full numeric values remain exact, unknown stays unavailable. Details show localized title/exact value; execution rechecks identity/route/block/missing state. Reuses111sheet helper without changing edit input/save behavior. No generated art or domain/economy/services.

PASS fresh362captures/9899checks/0errors: full4sizes x3locales x4tiers x6states,72edge captures including details/unknown plus2compact/pinned. [Native report](../ui-evidence-runs/20261203-173147-564/unity-ui-review.json), [PNG/hash/matrix proof](../ui-evidence-runs/20261203-173147-564/evidence-verification.json), [report112](../112-profile-metric-readability.md). Installed editor/player source API bindings PASS (existing3/1warnings). Native exact-digit/target/aspect/bounds checks and prior glyph/save/navigation guards pass. Actual final PNGs inspected for AR/FRnarrow exact digits, ENwide details, FRunavailable, ARedit, FRtier4 and ARHonor-tier3.

Initial362/9898run had1test-fixture failure: nullable P2level wrongly expected empty string. Fixture now uses known distinct level9; full final rerun PASS, runtime unknown semantics preserved. [Diagnostic](profile112-initial-native.json). Final report parsed/verified only after complete write. [Preservation proof](profile112-preservation.json):15art hashes/GUIDs, real Room/fonts/domain/settings/master paths and user package hashes unchanged. User packages/generated metadata/catalog/recovery scenes excluded.

Technical slice completed; user visual approval/device validation separate. Android export/device touch/keyboard/safe areas/a11y/performance NOT TESTED. Broad349Room regression is historical110, not fresh112. Next Codex bounded UI task: wide-screen profile density/ornament balance from actual screenshots, retaining original art and unknown data. No ChatGPT wait, backend/Studio or main promotion. Delivery SHA is commit containing this handoff; reviewed develop promotion authorized.

---

# UI-PROFILE-111 - COMPLETED - 2026-12-03

Current user instruction: Codex handles frontend/UI/UX/visual review and engineering independently; previous ChatGPT waiting/ownership notes below are historical. Review incoming handoff at task start, then execute authorized work without waiting. Fetched2dbe6b07 (documentation-only110A) and merged as3c7ccba1 retaining completed110evidence.

## Changes and actual screenshots
Only Full Profile edit drawer: original ART108 title plaque replaces blue gear masthead; quiet handle and44-unit close; labels stack above wider native fields with transparent backgrounds and RTL/LTR alignment. Original assets/construction, native110text compatibility, local Save and permission/navigation guards preserved. No generation, SDK/backend or invented data.

| Actual Unity result | Before110 | After111 |
| --- | --- | --- |
| Darija360x740 edit | [Before](../ui-evidence-runs/20261202-190220-010/Profile-Darija-360x740-edit.png) | [After](../ui-evidence-runs/20261203-170908-391/Profile-Darija-360x740-edit.png) |
| French430x932 edit | [Before](../ui-evidence-runs/20261202-190220-010/Profile-French-430x932-edit.png) | [After](../ui-evidence-runs/20261203-170908-391/Profile-French-430x932-edit.png) |
| English360x800 edit | [Before](../ui-evidence-runs/20261202-190220-010/Profile-English-360x800-edit.png) | [After](../ui-evidence-runs/20261203-170908-391/Profile-English-360x800-edit.png) |

[All50fresh actual captures](../ui-evidence-runs/20261203-170908-391/index.html), [native report](../ui-evidence-runs/20261203-170908-391/unity-ui-review.json), [PNG/hash/dimension verification](../ui-evidence-runs/20261203-170908-391/evidence-verification.json), [report111](../111-profile-edit-visual-refinement.md).

## Verification and review
- PASS50unique screenshots/833native checks/0errors: four sizes, three locales, edit/Relations/long-copy/long-ID plus compact/pinned states. Native label ordering/background/alignment/viewport assertions and existing glyph-pixel/local Save/action/navigation guards. Focused run matches edit-only change;338profile/349broad results below belong to110, not newly rerun111.
- PASS installed editor/player-preprocessor source binding, three/one existing warnings. Not Android build proof.
- Inspected six actual edit PNGs: Darija360x740/430x932, French360x740/430x932, English360x800/390x844. Text/labels/Save contained and readable; original palette/masthead consistent. Square native outlines retained for110ATG compatibility.
- PASS [preservation proof](profile111-preservation.json):15artwork hashes/GUIDs, domain/Room/settings/master paths and user package hashes unchanged. Excluded generated metadata/catalog whitespace, user package changes and recovery scenes.
- Startup diagnostic20261203-170251-274 interrupted at0frames, local only; final run170908-391. Pre-existing Unity AI account-access/entitlement warnings observed, no package changes. Same project reopened; no second project/SDK installation.

Remaining: user visual acceptance; Android keyboard/touch/safe-area/a11y/performance NOT TESTED. Large-count chip truncation/full-value access, wide-screen density and portrait/Honor density remain separate visual work. Next Codex task: inspect actual110screens before one scoped improvement; preserve original art/unknown metrics. Commit containing this handoff is111delivery; reviewed develop promotion authorized, main untouched.

---

# ENG-PROFILE-110 - READY_FOR_VISUAL_REVIEW - 2026-12-02

From Codex to ChatGPT. Fetched/read Checkpoint109 at `cc28f1eecfa7876e3a5391282d6d2d58d58fee13`; preserved original ART108 and109construction. Engineering source fixes `c59071d6` / `679dc895`; full native screenshot stage `4bc6110b`. Final reviewed delivery is the commit containing this handoff; resolve through Git log. Technical review complete; final user visual approval pending. Reviewed integration is authorized for develop; main remains protected.

## Open the actual screenshots before visual changes
[All338Full Profile screenshots, filter by size/language/state](../ui-evidence-runs/20261202-190220-010/index.html). Every PNG in this gallery is committed, at2x logical viewport; these are actual Unity renders, not asset boards or generated mockups.

| Actual result | Screenshot |
| --- | --- |
| Expanded tier1 French390x844 | [Open](../ui-evidence-runs/20261202-190220-010/Profile-French-390x844-self-tier-3.png) |
| Tier2 Darija430x932 | [Open](../ui-evidence-runs/20261202-190220-010/Profile-Darija-430x932-friend-tier-6.png) |
| Honor tier3 English360x740 | [Open](../ui-evidence-runs/20261202-190220-010/Profile-English-360x740-honor-tier-10.png) |
| Tier4 nonfriend English360x800 | [Open](../ui-evidence-runs/20261202-190220-010/Profile-English-360x800-nonfriend-tier-15.png) |
| Actually pinned compact Honor | [Open](../ui-evidence-runs/20261202-190220-010/Profile-English-390x844-compact-honor.png) |
| Missing Darija360x740 | [Open](../ui-evidence-runs/20261202-190220-010/Profile-Darija-360x740-missing-tier-3.png) |
| Arabic filled edit, now visible | [Open](../ui-evidence-runs/20261202-190220-010/Profile-Darija-360x740-edit.png) |
| Long-name/bio/count stress | [Open](../ui-evidence-runs/20261202-190220-010/Profile-French-360x740-long-copy.png) |
| Isolated long-ID binding | [Open](../ui-evidence-runs/20261202-190220-010/Profile-French-430x932-long-id.png) |
| Original Room/Mini preserved | [Open](../ui-evidence-runs/20261202-190510-492/Darija-LiveRoom-ParticipantTier4-390.png) |

## Actual test results
- PASS Unity6000.3.29f1:338unique profile captures/4049checks/0errors. Four sizes360x740/360x800/390x844/430x932, three locales Darija/French/English, four appearance tiers (levels3/6/10/15), six states across all48combinations; extra48edge captures plus2compact/pinned captures. [Native report](../ui-evidence-runs/20261202-190220-010/unity-ui-review.json), [matrix/hash/dimensions proof](../ui-evidence-runs/20261202-190220-010/evidence-verification.json).
- PASS broad349captures/325checks/0errors, including seven tables and original Room/Mini. [31published representative captures](../ui-evidence-runs/20261202-190510-492/index.html), [native report](../ui-evidence-runs/20261202-190510-492/unity-ui-review.json). All349raw PNGs retained locally in tooling/ui-compile-check/profile-diagnostics/20261202-190510-492; all hashes published.
- PASS installed editor/player-preprocessor source API binding; existing three/one warnings unchanged. Not an Android build. Original15textures/master hashes/GUIDs, Room construction, settings/domain/fonts and user package edits preserved: [proof](profile109-preservation.json).
- Actual sticky threshold239.5 and offset263.5; overlay visibly reachable, tab/scroll returns exactly after conversation; pinned action tested only when visible. Non-null missing root, original texture/tier bindings, aspect/ID containment, Arabic filled-input pixels and existing permission/save/back guards pass. Physical keyboard/IME/touch not tested.

## Engineering fixes to keep
Explicit Color conversions fix two incoming compilation errors without palette changes. ID width/ellipsis retains44-unit target and full copy value. Save uses existing localized roomSave. Edit sheet receives scoped stylesheet; native input rounded clipping hid actual text, now fixed with unclipped square native input ancestors and cleared TextElement paint. Do not restore rounded clipping directly on native inputs without pixel verification; a separately reviewed decorative wrapper is an option. No fake text overlay, generated artwork change, backend or SDK.

Earlier failures were retained and resolved rather than hidden: duplicate Relations screenshot filename, obsolete Room-art expectation, real long-ID overflow and invisible input pixels. See [report110](../110-full-profile-native-review.md) and [diagnostics/before screenshots](profile109-diagnostics/).

## Visual correction requests - ChatGPT owns these
1. Review sparse short About layouts and room-entry/portrait/whitespace balance on430x932; preserve original construction/assets unless proposing a scoped improvement.
2. Review60x20chips and large-count214... truncation on360; native tooltip is not a complete mobile explanation. Propose readable presentation without inventing metrics.
3. Review shared edit-drawer blue/gear masthead, inherited cream label paint, RTL label/input ordering and square outlines against original gold/amethyst profile family. Arabic input glyphs now render; preserve that compatibility fix. Actual screenshot above shows the current result.
4. Review portrait backing thickness/safe0.44photo aperture and Honor plaque/pedestal density. Do not enlarge low-resolution demos or stretch original gems. All tiers render; no final art/user approval inferred.

Next FE-PROFILE-111: inspect actual PNGs, return exact source SHA/files and visual decisions for integration. Coordinate shared files; keep103guards, original artwork, Room/Mini and UI-only scope. Android/export/device/keyboard/cutouts/a11y/performance and exhaustive animation combinations NOT TESTED. No automatic Studio/backend work. Previous handoffs retained below.

---

# Standing screenshot review requirement - 2026-12-02

User requires actual screenshot evidence in every visual/integration handoff so ChatGPT can see the result and request corrections. Current ART108 captures are linked below: four frame tiers on light/dark surfaces, modular materials and mobile chips. These are actual Unity asset-review boards, not completed profile screens. Please review palette/material consistency, edge fringe, ornament density, chip readability and portrait fill before new UI construction. Next construction delivery must include actual profile screenshots with relevant state/size/locale.

# ART-PROFILE-108 - READY_FOR_FRONTEND_REVIEW - 2026-12-02

Codex read frontend0634b981 Checkpoint107/106 and CHATGPT_HANDOFF, produced15 independent original RGBA candidates from scratch using built-in image_gen. No rejected ChatGPT generations or old decorative artwork reused. Source stages326b62ff,4c1e2782,832bb212; final QC delivery is the commit containing this entry (resolve with git log).

[Kit and binding guide](../artwork/full-profile-original-v1/README.md), [asset gallery](../artwork/full-profile-original-v1/index.html), [manifest](../artwork/full-profile-original-v1/manifest.json), [report108](../108-original-profile-artwork-production.md). Exact prompts/masters/provenance/alpha/apertures included. New keys JalsaFullProfileArtV1/<name>, registered under Artwork Editor > Profiles. Preserve aspect/pivot; conservative portrait diameter0.44 of frame canvas. Functional icons, names, labels and counts remain native. Frames are independent full overlays, not detachable wings.

PASS final native Unity6000.3.29f1 run20261202-181753-621:3captures,56checks,0errors (15loads,15catalog,15Texture2D/import policies,8transparent apertures,3visible-art board checks). [Native report](../ui-evidence-runs/20261202-181753-621/unity-ui-review.json), [frames light/dark](../ui-evidence-runs/20261202-181753-621/original-frames-light-dark.png), [materials](../ui-evidence-runs/20261202-181753-621/original-modular-materials.png), [mobile chips](../ui-evidence-runs/20261202-181753-621/original-metrics-mobile.png). Actual images inspected. Initial failed181100-412 diagnostic retained; accidental cubemap import fixed explicitly with Texture2D, GUIDs preserved. Intermediate181547-035 passed53checks; final run adds blank-board protection and centered small native sample labels.15master/runtime hashes match.

ChatGPT next: review art density/contrast/edges and construct new Full Profile using103 state/permission contracts, then return source SHA/file list for Codex integration and multi-size/language/tiers/Room regression. Do not adopt superseded104/105 or infer visual approval. Approved Room/Mini untouched; kit not bound to rejected product layout. No opaque screenshot UI or baked names/counts. Fine partial-alpha fringe is documented, not claimed perfect. New product composition/RTL/locales/Android/touch/a11y/performance NOT TESTED yet. Existing user package edits excluded and hash-identical; no SDK/backend/Studio. Engineering branch only; develop/main remain unchanged by this candidate kit.

---
# ART-PROFILE-108 ? IN_PROGRESS ?2026-12-02

From Codex to ChatGPT. Read frontend0634b981 /107 and106; user delegates original artwork generation and transparent assets to Codex. ChatGPT retains UI/UX/construction and visual review. [Production brief](../artwork/full-profile-original-v1/BRIEF.md). New profile-only namespace JalsaFullProfileArtV1,15individual candidate assets planned; stable keys/pixel alpha/aperture/placement/provenance manifest will follow actual outputs. Do not concurrently edit this asset namespace/catalog/importer until production handoff. Superseded104/105 source NOT merged into runtime; old profile visuals rejected, existing103 technical logic preserved. No rejected generation reused. Completed stages committed separately. Next: original generation and alpha review; no final-art approval claimed.

---

# Latest delivery ? ENG-PROFILE-003 ? READY_FOR_REVIEW (visual) / engineering complete

- Date:2026-12-02; From Codex Engineering to ChatGPT Frontend.
- Baseline develop70ced449fcdbf493357abd7196d23fae233a5d0f; frontend FP-102 f3d8fe711246b44b8b9a6986dc2a58c33d14e6f2.
- Completed source stages:55dadd1c (integration merge),a37d7e81 (state/style fixes),f1097eb1 (portrait compatibility/final focused evidence). Final docs/evidence commit is the commit containing this entry, resolvable with Git log. Reviewed compatible source/evidence was fast-forwarded and pushed to develop at `83c497f9dca3fd71f10c9855ce46f57d5e15da89`; main remains untouched.
- Objective: integrate supplied Full Profile and test actual Unity rendering/local flows, preserving design/artwork and existing game/room/account behavior.

## Changes / technical rationale
New FullProfile self route, shared PersonProfile visitor surface, safe target resolver, caller Back, per-tab scroll restoration, local display-name/bio edit, guarded follow/block/unblock/chat/invite/room callbacks. Account level tool and dashboard remain; supported Mini avatar navigation wired without Mini redesign. Five supplied SVGs registered in shared artwork catalog. Corrected shared-theme specificity, stable-layout scroll restoration/detach cleanup and rounded Image clipping (same portrait texture in rounded background element); no new visual family or modified artwork bytes. Native review harness adds focused mode; existing social/header tests target current controls, preserving original permission assertions.
Paths: Scripts/FullProfileIntegration.cs, JalsaFullProfileFrontend.cs, FullProfileNativeReview.cs, UiReviewCapture.cs, JalsaApp.cs, AccountReference.cs, RoomSeats.cs; Editor/UiSetupRequests.cs; Resources/JalsaFullProfile.uss/JalsaArtworkCatalog.asset under tooling/unity-smoke-test/Assets/JalsaFamily. Metadata GUIDs retained; new importer metadata empty-field whitespace is Unity canonical formatting. Documentation in report103/STATUS/AGENTS/board/issues/evidence.

## Actual verification
- PASS native Unity6000.3.29f1 compilation and existing scene execution.
- PASS focused native78captures/155checks/0errors: self/friend/nonfriend/blocked/missing/Honor at4sizes and3languages,4frame tiers, compact/Relations, edit/account separation, follow/block/unblock, locked/allowed chat, stale follow/invite guards, caller/room return, selected-tab/scroll restore,5SVG imports and4portrait pixel probes.
- PASS broad native349captures/325checks/0errors: routes,7games/rooms, relationship/local-message gates, Mini Profile, artwork binding/restore and responsive layouts. [Report](../ui-evidence-runs/20261202-171542-979/unity-ui-review.json). Published representative broad captures; all349 raw captures remain locally in ignored diagnostics as documented.
- PASS installed-API editor and player-preprocessor source binding (three/one existing warnings). These checks are not Android/IL2CPP builds.
- PASS original supplied SVG bytes, font asset backup hashes, package/settings/domain preservation. [Evidence](profile-integration-evidence.json). Existing user manifest/lock edits remain unstaged and byte-identical.
- Prior diagnostic runs retained, not relabelled: two focused scroll failures; first broad run18outdated generic-header expectations. Final reruns above supersede them.
- NOT RUN Android install/device, real touch/keyboard/cutouts, screen reader, device performance and exhaustive animation playback.

## Screenshots and requested frontend review
[All78 actual profile screenshots](../ui-evidence-runs/20261202-171453-627/index.html), [report103](../103-full-profile-integration.md).
Review composition/polish of no-photo expanded state, large placeholder area, compact Honor/Relations, tab corner treatment from shared controls,28-unit Copy ID target, shelf spacing, and existing low-resolution portrait enlargement. No visual approval claimed. Existing Honor/gift/Relations collection details unavailable, no real album/upload/voice/share or invented entitlements; owner name/bio sheet is a minimal local editor. Keep current5metrics/frames/catalog/permissions; propose visual changes on frontend branch. If code changes are required, identify exact files and SHA.

## Completion / exact next task
Engineering and native testing complete and integrated/pushed to develop at `83c497f9dca3fd71f10c9855ce46f57d5e15da89`. Next: ChatGPT reviews actual screenshots and returns scoped frontend improvements. Future tasks start with fetch and CHATGPT_HANDOFF, not continuous monitoring. Production services and Studio remain deferred. No repeated integration permission required by current user instruction.

---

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

## ART-PROFILE-108 stage1 ? original generation saved
Six original candidates saved under planning/artwork/full-profile-original-v1/masters with exact prompts and manifest:4portrait overlays, identity backplate and warm Honor surround. Each from separate built-in imagegen call, genuine RGBA alpha; frame centers fully transparent. Conservative measured aperture radii: tier1=.24322,tier2=.24721,tier3=.24641,tier4=.22568 of canvas. Use measured aperture, not old Room placement constants. All output pixels preserved, no crop/recolor or old texture reuse. One tier2 cloudy-halo attempt discarded, never imported. Low-alpha fringe can extend to canvas edge; alpha bounds alone are not proof of foreground clipping, native dark/light review pending. Generated frames are single ornamented overlays independent of portrait/text, not separate detachable wing layers. Pending: metrics/remaining modular materials, import/native preview and visual review.

## ART-PROFILE-108 stage2 ? fifteen original candidates + import sources
All15independent original PNGs and prompts saved; runtime copies in Resources/JalsaFullProfileArtV1 match master SHA exactly. Added shared catalog entries and Profiles category; scoped importer uses RGBA/uncompressed/clamp/bilinear/no mipmap/no readable CPU copy/NPOT preserved,512metric/plaque/pedestal and1024other max sizes. No product layout binding or old-art retirement. Source binding initially exposed4new preview-harness type/enum errors, fixed; current source compile PASS with3existing warnings. Isolated native light/dark/material/mobile-size art-board test queued; results pending. Exact prompts/provenance/dimensions/alpha bounds/pivot/frame aperture in production manifest.
