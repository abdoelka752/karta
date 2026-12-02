> **ART-PROFILE-108 /2026-12-02: READY_FOR_FRONTEND_REVIEW.**15 original RGBA assets generated/imported/registered; exact prompts, hashes, alpha/apertures in [kit](artwork/full-profile-original-v1/README.md). PASS final native20261202-181753-621:3captures/56checks/0errors, actual artwork inspected. Initial cubemap import failure corrected; diagnostics retained. [Report108](108-original-profile-artwork-production.md), [handoff](ai-collaboration/CODEX_HANDOFF.md). ChatGPT next: visual review/new construction using103 contracts; then Codex integration/RTL/multi-size regression. Product layout/Android/device untested. Room/Mini/package edits preserved. Candidate kit engineering-only, no visual approval/backend/Studio.

> **Full Profile integrated engineering /2026-12-02:** FP-102 frontend f3d8fe71 integrated on engineering branch through55dadd1c/a37d7e81/f1097eb1, technically reviewed for develop. Self/contact routing, local edit/actions, back/tab/scroll persistence, shared catalog and native clipping/style compatibility fixed. **PASS native78profile captures/155checks and349app captures/325checks, zero errors**, plus editor/player-preprocessor source binding. [Report103](103-full-profile-integration.md), [actual profile gallery](ui-evidence-runs/20261202-171453-627/index.html), [Codex handoff](ai-collaboration/CODEX_HANDOFF.md), [preservation proof](ai-collaboration/profile-integration-evidence.json). Approved artwork bytes/fonts/domain/settings preserved; user package edits excluded. Native SVG metadata whitespace normalized, GUIDs unchanged. Android/device/a11y/performance NOT RUN. **Next:** ChatGPT visual review/refinement from actual screenshots; engineering reviews next incoming handoff. Studio/backend deferred. This supersedes historical implementation-wait and next-task notes below; technical integration/testing is explicitly authorized without another approval gate.

> **Incoming frontend FP-102:** `ai/chatgpt-frontend` advanced during delivery to `f3d8fe711246b44b8b9a6986dc2a58c33d14e6f2`. Its handoff and initial component contract were inspected; candidate NOT integrated, compiled or native-tested here. Documentation setup20b702a5 is integrated/pushed to develop. **Exact next assigned task:** ENG-PROFILE-003: full candidate diff/contract review, reconcile ChatGPT handoff, then authorized local route/action integration and native screenshots. The source compile below applies only to baseline290ebfd6, not FP-102.

> **Engineering collaboration checkpoint102 (2026-12-02):** ENG-PROFILE-001 reviewed fresh develop `290ebfd67e6958aadb33b8217089f7bc3e0bdeff`, safely synchronized existing Downloads checkout and established agent branches/handoffs. [Technical review](102-full-profile-engineering-review.md), [Codex handoff](ai-collaboration/CODEX_HANDOFF.md), [task board](ai-collaboration/TASK_BOARD.md). PASS installed-Unity API source binding (3 existing warnings) and actual wide HTML101 render/review; native Unity/Android NOT RUN. Documentation/evidence only; no runtime/assets/packages changed. Two pre-existing package edits remain unstaged. Studio paused. **Next:** ChatGPT addresses design states/identity/navigation/contrast issues PROFILE-01..06; user design gate before runtime implementation. This supersedes prior next-task notes below, not approved visuals.

> **Latest full profile design checkpoint (2026-12-02):** [101-full-profile-design-proposal.md](101-full-profile-design-proposal.md) + [static visual study](101-profile-design-preview.html). Inspected current source, four Karta frame examples, three SUGO VIP comparison sheets and Unity 6.3 documentation. Proposed shared full profile expanded/compact, self/visitor, Honor, three first-scope tabs. Next: user design review, missing states/RTL and targeted art inspection; explicit authorization before runtime implementation or generation. Browser and native tests NOT RUN; no runtime/assets changed, Studio paused, main untouched.

> **Latest profile checkpoint (2026-12-02):** [100-full-profile-research-checkpoint.md](100-full-profile-research-checkpoint.md). Confirmed repository and baseline; reopened all nine actual SUGO Me/profile JPEGs and recorded design implications and durable handoff agreement. Next: targeted VIP/frame/chip/honor artwork and actual Karta source inspection, version-matched UI Toolkit research, then consolidated self/visitor profile visual proposal. No runtime changes, art generation/deletion or native tests. Studio remains paused; main unchanged.

> **Current checkpoint (2026-12-02):** user temporarily paused Karta Studio at 10.6.7 source commit `b4931111236f0fa15a22a478d629425e4782dac9` (runtime 10.6). Dashboard full native review remains pending; do not resume without request. Current focus: runtime personal/profile UX research; [Profile reference audit and handoff](99-profile-reference-audit-and-handoff.md). No runtime or asset change in this documentation-only batch.

> **GitHub collaboration, 2026-12-02:** development uses `develop`; `main` remains stable pending user approval. Authoring candidate 10.6.7 / runtime 10.6. [Integrated Studio polish](98-studio-design-system-polish.md) is the current source candidate; 10.6.6 user screenshots verify wide display of eight routes. Native 10.6.7 verification pending. Prior: [Full Studio dashboard](97-full-studio-dashboard.md) implemented as source candidate. User screenshots of 10.6.5 confirm wide compact navigation, Rooms directory/details and Users columns, not all interactions. Native verification pending.

> **Continuity update,2026-12-02:** [PROJECT_MEMORY.md](../PROJECT_MEMORY.md) is the mandatory project-memory entry point. It records only agreements, accepted design/assets, standing decisions and recurring reminders. Implementation, evidence, pending work and next steps remain in STATUS and planning files. Linked from AGENTS.md. Documentation-only update; runtime/artwork unchanged.

# Current development priority - UI/UX first

Updated 2026-12-02 by explicit user instruction. This priority supersedes older backend/logic-first continuation notes and automatic roadmap progression below.

**Goal:** a complete, polished, interactive Android-testable mobile UI prototype before production backend integration.

**Current scope:** complete and refine every screen, drawer, popup, list, navigation path, input, button and interaction state; visual consistency, typography, spacing, responsiveness, accessibility and smooth animations. Preserve approved designs, artwork, existing functionality and domain logic. Reuse approved components/assets; generate no artwork unless explicitly requested.

**Local behavior:** use existing local simulation and mock data separated from UI components. Implement only the minimum local logic necessary to demonstrate and test interactions. Keep clean service boundaries/data contracts for future integration without rebuilding the UI.

**Deferred unless explicitly authorized:** production databases, authentication, multiplayer networking, real voice, cloud services, payments and complex game logic. Preserve working systems. Room Level/business rules, persistence and online roadmap entries are not automatic next tasks.

**Workflow:** inspect -> analyze references -> review visual hierarchy/proportions/type/spacing -> identify duplicates -> reuse approved system -> implement authorized UI -> verify responsive layouts and interaction states -> document -> deliver one reviewed GitHub commit on `develop` for user Git Pull (ZIP only if requested). Avoid unrelated changes, unnecessary refactoring and excessive research.

**Latest authoring candidate:** [10.6.7 integrated Studio polish](98-studio-design-system-polish.md). Grouped navigation, equal cards, shared split panes, moderation rows, translation table and compact controls; native verification NOT RUN. **Previous candidate:** [10.6.6 full Studio preview](97-full-studio-dashboard.md). All ten planned editor modules present; six new modules with scoped local interactions; native verification NOT RUN. **Previous candidate:** [10.6.5 Voice Rooms and Users table](96-voice-rooms-and-users-table.md). Fictional room directory, background, activity/admission, roles, ten mic slots, owner-scoped local admission and history; responsive user table. Native verification NOT RUN. **Previous candidate:** [10.6.4 Users and Store polish](95-users-management-and-store-polish.md). Mock user directory, filters, details, balances, inventory and session moderation history; Store visual picker and compact inspector polish. Native verification NOT RUN. **Previous candidate:** [10.6.3 mock Store](94-store-management-preview.md). Independent local catalog, create/edit/preview, price/duration validation, draft/active/archived demo states, artwork grid polish. Native tests NOT RUN. **Previous candidate:** [10.6.2 responsive Studio shell](93-responsive-dashboard-shell.md). Existing artwork module retained; compact navigation and narrow inspector flow; Store/Users are planned routes only. Native verification NOT RUN. **Previous authoring patch:** [10.6.1 UI Artwork Editor dashboard](91-ui-artwork-editor-dashboard.md). Simple category tabs, responsive thumbnail grid/names, review/replace/reset, legacy/changed filters, collapsed advanced details and safe unique import of chosen external images. Existing shared catalog/Undo/C#/USS behavior retained. Application runtime baseline remains10.6 in the same Downloads Unity project.

**Historical 10.6.1 editor evidence (not a new 10.6.2 run):** PASS20 native dashboard checks +6 native authoring/Undo/restore checks; source API binding.840x640 gives3columns,1280x800 gives6columns; native bounds pass. [Dashboard report](editor-dashboard-10.6.1/dashboard-native-review.json), [source review](editor-dashboard-10.6.1/source-review.json). Game/domain source,330 original images, source fonts, game styles, packages/settings/GUIDs unchanged. Two serialized FontAsset files changed incidentally during native refresh; the source review records this limit. Manual desktop/file-dialog/visual walkthrough and Android NOT RUN.

**Artwork:**330 originals inventoried and unchanged; zero blocking missing assets,10 optional future items documented, no generation. Open **Jalsa Family > UI Artwork Editor** to replace shared images/vector assets across C# and USS consumers, reset or Undo/Redo. [Guide](UI-ARTWORK-EDITOR.md), [inventory](ui-artwork-audit-10.6.json), [optional generation plan](ui-artwork-generation-plan-10.6.json).

**PASS:**340 fresh native captures across23 routes,325 local checks,zero errors;6 separate native authoring/Undo/restore checks; editor/player preprocessor source binding. All15 non-room pages have all3 languages at360x740 and430x932 plus390x844 samples. All7 tables retain prior viewport/language coverage. Existing68-group domain report matches current source; no domain rerun. [Gallery](ui-evidence-runs/20261202-130830-633/index.html), [overview](ui-evidence-runs/20261202-130830-633/application-overview.png), [native report](ui-evidence-runs/20261202-130830-633/unity-ui-review.json), [verifier](ui-evidence-runs/20261202-130830-633/verification-result.json), [source preservation](ui-evidence-runs/20261202-130830-633/source-review.json). Tracked settings/packages/domain, existing GUIDs and330 original asset binaries unchanged.

**NOT RUN:** fresh Android export/install, actual phone touch/keyboard/cutouts, screen reader, device performance, every manual editor-control interaction and every drawer/state across all locale/size combinations. No claim of completed device approval or production services.

**Exact next task (2026-12-02):** review Profile research and agree on a single coherent runtime profile UI and artwork plan (self Me, full self/other profile, shared mini-profile contracts). Continue targeted SUGO reference inspection where coverage is incomplete. No runtime implementation, new generation, or asset deletion until design scope is agreed. Dashboard 10.6.7 paused; resume native regression review only on request.


## Historical delivery log

> **Latest candidate — Patch 10.5.4:** [Room visual system](88-room-visual-system-10.5.4.md). Apply over 10.5.3. Consistent room typography, smaller plus and cover, compact lobby, separated rules/welcome notes, cancellable opacity and drawer motion. Preserve active game geometry/logic and approved assets. Native compile/runtime/Android NOT RUN.

> **Latest candidate — Patch 10.5.3:** [Compact room chrome and purple tools](87-compact-room-chrome-10.5.3.md). Apply over 10.5.2. Smaller functional glyphs and mic dots, compact composer, same purple tool artwork for both tabs and active states; no logic or assets changed. Native compile/runtime NOT RUN.

> **Latest candidate — Patch 10.5.2:** [Compact room settings, tools and Lucide integration](86-lucide-room-tools-10.5.2.md). Apply over 10.5.1. Copy room ID, native fields without duplicate labels, lock and welcome moved to Tools, staff/basic tabs, no duplicate settings/share, unchanged admission. Lucide one-click Editor import not executed here; fallback remains. Native compile/runtime/Android NOT RUN.

> **Latest candidate — Patch 10.5.1:** [Independent room and admission](85-independent-room-10.5.1.md). Supersedes unapplied 10.5; apply directly over 10.4.5. Local open/closed entry checks and delegated management independent of owner presence; existing sessions remain admitted. Native tests NOT RUN.

> **Latest candidate — Patch 10.5:** [Room lifecycle](84-room-lifecycle-10.5.md). User accepted 10.4.5. Existing floating card/exit path strengthened: explicit room presence release, invitation separation, checked room switch, same model restore and app pause, independent card layout. Source candidate; C# and Unity/device tests NOT RUN. Apply over 10.4.5. Room progression next after approval.

> **Latest candidate — Patch 10.4.5:** [Flush background gallery and role gate](83-flush-background-gallery.md). User screenshot shows inset previews. Native 9:20 auto-height cards, three columns, no padding; explicit Owner/SuperAdmin allow-list and stale click guard. Source candidate; native tests NOT RUN. Apply over 10.4.4.

> **Latest candidate — Patch 10.4.4:** [Compact background gallery](82-compact-background-gallery.md). Three matching tools, three columns, no captions, five plain colors until final art, original garden preserved. Native tests NOT RUN. Apply over 10.4.3.

> **Latest candidate — Patch 10.4.3:** [Room background gallery](81-room-background-gallery.md). Tools duplicate mic drawer removed, direct mic/hold preserved; six options with provisional room-level gating, flat scrollable gallery and live selection. Session-only preview. Unity tests NOT RUN. Apply over 10.4.2.1.

> **Latest candidate — Patch 10.4.2.1:** [Shared drawer layout hotfix](80-shared-drawer-layout-hotfix.md). Source candidate only; repeated layout errors reported in settings. All shared management scroll paths independent of child geometry. Native verification NOT RUN. Apply over 10.4.2.

> **Latest candidate — Patch 10.4.2:** [Compact room UI and device photos](79-compact-room-ui-and-device-photos.md). Source candidate only; native/Android compile/runtime NOT RUN. Apply over 10.4.1.

# Jalsa Family - current status

> **Latest candidate — Patch 10.4.1:** [Compact mention and room action audit](78-compact-mention-room-action-audit.md). Profile-only mention, stable ID, yellow native-prefix/link, no reply UI; deduplicated visible room routes, seat-owned lock and single Tools. Preserve accepted art and settings. Native and pure C# tests NOT RUN. Apply over 10.4.

> **Latest candidate — Patch 10.4:** [Room communication](77-room-communication-10.4.md). User accepted proceeding after 10.3.1. Local bounded room chat, inline reply and @ mentions, send/mute without room rebuild, independent listener mute, stable invite and notification rows. Existing design, permissions and Android untouched. No real delivery, voice or persistence; C# and Unity tests NOT RUN. Apply over 10.3.1.

> **Latest candidate — Patch 10.3.1:** [compact person role actions](76-compact-person-role-actions.md). User rejects extra management navigation; roles handled in existing Mini Profile > More. Member-first promotion workflow, recipient acceptance, single pending row, direct rank-specific revocation, hidden center entries; existing UI/logic unchanged otherwise. Native and C# tests NOT RUN. Apply over 10.3.

> **Latest candidate — Patch 10.3:** [room management](75-room-management-10.3.md). User reports successful 10.2.7 APK/phone appearance. Staff directory/search/filter, counts/capacity, pending role invites, typed bounded session audit, demo invitations and guards; no design/input/Android settings changes. Source candidate, native and pure C# tests NOT RUN. Apply over 10.2.7.

> **Latest candidate — Patch 10.2.7:** [bounded details layout and progressive profile art](74-details-layout-and-tier-progression.md). User native report: repeated UI Toolkit layout errors when details open, other 10.2.6 visuals accepted. Registered member preview, independent details/member list scroll sizing, three distinct tier header/edge art sets. Native compilation/runtime NOT RUN. Apply over 10.2.6.

> **Latest candidate — Patch 10.2.6:** [compact unified room artwork](73-compact-unified-room-art.md). New material derivatives, 64-unit scrollable mic/game invitation rows, shared details and tools surfaces. User screenshots verified prior appearance; native import/compile/render of this candidate NOT RUN. Apply over 10.2.5.1.

> **Latest candidate — Patch 10.2.5.1:** [USS slice-scale unit hotfix](72-uss-slice-scale-hotfix.md). Seven unitless declarations corrected; numeric scale preserved. User screenshot showed seven warnings and zero errors before fix. Native import/render NOT RUN. Apply over 10.2.5.

> **Latest candidate — Patch 10.2.5:** [Compact social drawer consistency](71-social-drawer-consistency.md). Based on user native 10.2.4.1 screenshots and three supplied SUGO reference screenshots. Same tier frames, soft identity backdrop, thin edge, unpainted More, regular name, shared mic control artwork. No native compile/render tests run.

> **Latest candidate — Patch 10.2.4.1:** [StyleColor compile hotfix](70-profile-stylecolor-compile-hotfix.md). User-reported CS0029 fixed at RoomPremiumArtwork.cs:84; preserve all 10.2.4 artwork, layout, animation, rules and local Input System. Native compile/runtime NOT RUN.

> **Latest candidate — Patch 10.2.4:** [Layered profile artwork and shared drawers](69-layered-profile-art-and-shared-drawers.md). Four display-level tiers with isolated transparent registered layers, compact profile, own-room demo spectators, shared room drawer art, raised mic crest/no visible grip. Preserve all original functions, 10.2.3 lock callback, and local Input System. Static art/source checks only; native compile/runtime/render/gesture tests NOT RUN.

> **Latest candidate — Patch 10.2.3:** [One-tap mic and stable switch](68-mic-one-tap-and-stable-switch.md). User requests no redundant join row or room redraw on lock. Short tap directly joins open mic; staff hold or explicit Tools gear for settings; preserve premium artwork, new aligned crest/header. Native compile, rendering, pointer and regression checks NOT RUN. Install over 10.2.2, keep local Input System.

> **Latest candidate — Patch 10.2.2:** [Premium mic artwork](67-mic-premium-artwork.md). User tested 10.2.1 and requested actual artwork integration. Cropped 16 PNGs and metadata, scoped mic drawer/picker styles, dynamic text, prior flow and guards preserved. Static review only; native Unity import/compile/render/runtime NOT RUN.

> **Latest candidate — Patch 10.2.1:** [Mic social settings and invitation picker](66-mic-social-picker.md). User approved design mockup; two-step settings/list, white social cards with purple Invite action, no empty-chair text, same lock and invitation policy. Source candidate; native compilation/runtime/captures NOT RUN. Install on top of 10.2; keep all other approved assets and Input System unchanged.

> **Latest source candidate — Patch 10.2 (2026-12-01):** [Room implementation](65-room-system-patch-10.2.md), [static review](65-room-system-static-review.json). User confirmed 10.1 interactions locally; exact input backend setting unconfirmed and preserved. Implemented local rank hierarchy, delegated room moderation, competitive no-TTL mic invitations, role notifications with configurable 300s default and caps 4/6, focused chat, personal mic visibility. No Room Level system, network/audio/OS push/durable persistence. Native compilation/runtime/device and added pure C# tests NOT RUN. Await user Unity test; no Home or asset redesign.

> **Room system design study (2026-12-01; planning only):** [permissions, mic admission and focused chat](64-room-system-permissions-and-composer.md). User reports successful local interaction checks after 10.1; screenshot shows 0 errors/warnings, final backend setting unconfirmed. Documented proposed role/action matrix, edge cases, implementation and acceptance criteria. No new runtime patch, source/settings changes or native tests.

> **Patch 10.1 candidate (2026-12-01):** [Input System migration](63-input-system-migration.md). Input System 1.20.1 pinned; new-only backend selected. No runtime source, scene, artwork, font, layout or rules changes. Screenshot of prior version shows 0 errors / 1 legacy-input warning, not proof of Play Mode. Static checks only; local package resolution, compilation, input and device tests pending.


> **Patch 10.0.1 (2026-12-01):** [PointerType compile fix](62-mini-profile-pointer-compile-fix.md). User reported CS0104 in 10.0. Qualified UI Toolkit type at the reported site; no visual or behavioral changes. Static source checks only; native compilation/render NOT RUN.

> **Patch 10.0 (2026-12-01):** [consolidated mini-profile](61-mini-profile-consolidated-v10.md). Cumulative over 09.10/09.11. Five icon+number chips, compact ID/copy, new original outline icon/gradient kit, horizontal carousel mouse and native touch input candidate, clean white footer, consolidated USS and updated QA. Static checks passed; native Unity compile/render/touch NOT RUN. Await native review; no change to font assets, game or backend.


> **Patch 09.11 (2026-12-01):** [mini-profile stat chips reintroduced](60-mini-profile-stat-chips-reintroduced.md). 09.10 removed the chips entirely, which moved the UI away from the reference. Added back compact icon+number chips under the ID, kept visible spectator status removed, and tightened spacing around cards and the bottom actions. Source review only; native Unity compile/render NOT RUN.


> **Patch 09.10 (2026-12-01):** [mini-profile cleanup + outline icons](59-mini-profile-cleanup-outline-icons.md). Follow-up to 09.9 after user review. Removed visible spectator status and Level/VIP chips, tightened the stat-card row, and replaced decorative mini-card action icons with lighter outline-only glyphs. Source review only; native Unity compile/render NOT RUN.


> **Patch 09.9 (2026-12-01):** [Reference-led mini profile rebuild](59-mini-profile-reference-rebuild.md). User rejected 09.8; replace its mini-card finish with white drawer, horizontal carousel, compact saturated badges and new social assets. Static/package checks only; native Unity NOT RUN.

> **Patch 09.8 (2026-12-01):** [mini-profile visual refinement](58-mini-profile-visual-refinement.md). User accepted the Regular/RTL direction but rejected the mini-card visual finish. Restyled only the floating participant card: softer chips, richer stat cards, cleaner app-consistent icons and removed the gray bottom preview strip. Existing data gates, typography and RTL behavior preserved. Source/ZIP verification only; native Unity compile/render NOT RUN.


> **Patch 09.7 (2026-12-01):** [Regular and RTL layout](57-regular-font-and-rtl.md). User accepts Regular comparison; scoped RTL layout and text/input direction changes. Source/ZIP verification only; native checks NOT RUN.


> **Patch 09.6 (2026-12-01):** [font comparison compile hotfix](56-font-comparison-compile-hotfix.md). Three reported compiler errors corrected in source; comparison functionality retained. Native compile/render NOT RUN.

> **Patch 09.5 (2026-12-01):** [font selection and native comparison](55-font-selection-native-comparison.md). 09.4 visually rejected. Added arbitrary selected Arabic font import, original restore and same-panel sample comparison. Official UI Medium candidate. No font binaries; native compile/render NOT RUN.

> **Patch 09.4 (2026-12-01):** [researched typography and resolved-style diagnostics](54-researched-typography.md). User screenshot confirms 09.3 compiles and loads Noto Naskh Regular; visual result rejected. ATG already enabled in source. Explicit root ATG, script direction, scoped Naskh readability candidate, resolved-style console trace and QA assertions. Research-first workflow recorded. Native compile/render of 09.4 NOT RUN.

> **Patch 09.3 (2026-12-01):** [TextElement compile hotfix](53-font-routing-compile-hotfix.md). User reported CS0104 in 09.2; source now explicitly selects UI Toolkit TextElement. Static check only; native compilation/render NOT RUN.

> **Patch 09.2 (2026-12-01):** [mixed-script font routing](52-font-routing-and-readability.md). User screenshot confirms standard Naskh installed; separate Arabic/Latin routing, larger Naskh mini-profile text, diagnostic log and optional regression check. Original fonts preserved. Unity compilation and render NOT RUN.

> **Patch 09.1 (2026-12-01):** [font import hotfix](51-ui-font-import-hotfix.md). User screenshot confirms filename mismatch. Installer now accepts standard Naskh Regular with consent, prefers UI variant, reports source and preserves old assets. Unity compile/render NOT RUN.

> **Patch 09 (2026-12-01):** [UI font selection](50-ui-font-selection.md). User prefers Noto Naskh Arabic UI after rejecting earlier typography and Patch 08 visual result. Optional font installation and runtime locale selection; original font preserved. Font files must be obtained/imported locally. No icon redesign, native compilation, font rendering or device verification in this patch.

> **Current Patch 08 (2026-12-01):** [approved social design](49-approved-social-design.md). Refined mini profile, original neutral frame, compact icon/label actions, room details and grouped settings. Existing functions and data gates preserved; no fake VIP/achievement/member counts. Static checks only; Unity and device tests NOT RUN. Deliver changed files only.

> **Current Patch 07 (2026-12-01):** [mini-profile social actions](48-mini-profile-social-actions.md). User accepted Patch 06 direction. Three compact actions under profile tiles: follow, message, invite to game; More retains room controls. Friendship derived from reciprocal following; old request flow removed, three relationship lists. Existing chat gate and invite validation retained. Static checks only; Unity compile, capture and device tests NOT RUN. Deliver changed files only.

> **Current Patch 06 (2026-12-01):** [floating profile identity](47-floating-profile-identity.md). User review of Patch 05: avatar was inside the card, not half outside; information/art too sparse. Source candidate: avatar centered on the real visible card edge, compact Level/VIP, bio and three illustrated tiles. Nullable presentation snapshot, only existing self level 4 sample, no invented VIP/gifts/achievements/relationships. Existing More, full profile navigation and drawer gestures retained. Static source/package checks only; Unity compile, captures, touch and animation NOT RUN. Next: user visual review of P6/P1, both halves of avatar tap, short displays and outside tap.

> **Current Patch 05 (2026-12-01):** [mini profile and gesture drawers](46-mini-profile-and-drawers.md). Source candidate: centered avatar/name on compact banner, upper-left More menu, avatar opens known full account directly, no duplicate View Profile row. Occupied seats/mics/audience share the mini profile. All room-route sheets dismiss via backdrop or grip drag with short slide animation; non-room close buttons retained. Existing actions/rules/state preserved. Static checks PASS only; Unity compile, UI captures/assertions, device touch and animation NOT RUN. Next: user review of mini profile/More/drag/tap/short displays. Deliver changed files only with docs.

> **Current Patch 04 (2026-12-01):** [compact room management](45-compact-room-management.md). User tested Patch 03 participant UI and rejected visual spacing, oversized cards and inconsistent painted buttons. Source revised: grouped 48px action rows with line icons, compact identity, mirrored RTL, content-sized sheets, grouped settings and dark four-column tools. Retained existing font, rules and room state. Static checks PASS only; 11 added editor frames/checks NOT RUN. Next: user test P3 and self sheets, settings/tools, 360px/short portraits. Deliver only changed files plus docs.

> **Current Patch 03 (2026-12-01):** [room management and reference UI](44-room-management-reference.md). Local source candidate: independent audience/guest/player display, owner moderation (force mute/allow, lower guest, immediate remove, 24-hour kick, ban/lift and simulated rejoin), room details vs settings, grouped restrictions and three tools tabs. Existing Arabic font retained with larger room text. Static checks only; native compile, UI checks, user visual approval, live audio/backend and export NOT RUN. Previous notes below are historical. Next: user Unity test and record findings. Deliver only changed/new files.

> **Current handoff (2026-12-01):** [Patch 02 user visual review and continuation instructions](43-lobby-guest-mics-handoff.md). User accepts the updated empty-room screen: hidden Start, four empty game chairs, seven game choices and ten guest mic controls beneath the table. This verifies only the supplied screenshot, not full interaction, compact layout or real audio. Await the next explicit user request. All future deliveries must be changed/new files only, including updated handoff documentation.

> **Latest patch (2026-12-01):** room Start is hidden until an owner selects a game and the occupied player count is legal; ten guest mic controls restored beneath the table, using the existing local voice roster. Normal portraits show two rows; short portraits scroll one row horizontally to preserve the table. Tests updated; native compilation and visual review remain NOT RUN. No gameplay, audio backend or art changes.

> **Latest delivery (2026-12-01):** [responsive room source candidate](42-responsive-delivery.md). Static checks only; native compilation, UI review and Android build are outstanding. Historical PASS claims below are not current evidence.


Historical delivery,2026-11-30: [table lobby and corner seats](40-table-lobby-and-corner-seats.md), implementing [plan39](39-table-lobby-and-game-modes.md). Room entry has four vacant voice-enabled player corners and seven game choices inside the opaque table, without automatic start. Per-game counts/modes, individual simulated consent and owner Start are enforced locally. Two players use top-left/bottom-right; Parchisi3 is an individual preview and4 offers team/individual choice. Seated mute changes no chair; guest voice is in Tools and never counts as players. Existing garden, original icons/cards, room identity, private chat gates and floating session remain.

Ronda2/4 uses the local practice engine with explicit LocalSeat mapping and private hands. Ronda3 and all other game engines remain labelled previews. Stale proposals, pending invitations, disconnection, excess players and unauthorized starts are rejected. Active agreed matches require Return to selection before changing mode; Home practice respects the one-room switch. Practice and round boundaries are per room.

**HISTORICAL PASS claim (not fresh evidence; see audit 41):** actual Unity6000.3.29f1 compilation and source binding; [134 captures/134 native UI checks](ui-evidence/verification-result.json), Darija/French/English and360/390/430 samples. Includes corner/table/board containment, grid separation, legal game modes, readiness races, invitation consent, mute separation, local-seat-one drag and per-room private-hand restoration. [54 independent logic groups](backend/ronda-practice-test-result.json), including500 complete deterministic rounds/18000 replay commands; tested-source hashes match. All seven tables and the new lobby/modes were visually reviewed. Forty supplied card faces and19 original reference hashes remain unchanged.

**NOT TESTED:** real touch/multitouch, phone keyboard/IME, OS gesture conflicts/cutouts/screen readers, Android/iPhone/export/IL2CPP/performance, SDK build/NUnit, network delivery/rejoin, durable concurrency, auth/audio/commerce/load/lag. These are local fixtures and simulated replies, not persisted participants or real audio. No new SDK, service or paid integration. [Research and limits](14-engineering-research.md).

Historical next task (superseded by current handoff above): user visual review of the [lobby](ui-evidence/Darija-LiveRoom-390.png), [four-player mode picker](ui-evidence/Darija-LiveRoom-TableModes-390.png) and [Ronda corner layout](ui-evidence/Darija-Ronda-FourPlayers-360.png); then actual Android touch, card hit targets, input/gesture, export and resource verification in the same project. Ronda3 rules/engine is a separate later slice. No automatic expansion into backend, seven engines or economy. [Gallery](ui-evidence/index.html).

## النطاق والمرجع الحالي

- نفس مشروعUnity المفتوح: `tooling/unity-smoke-test`؛ المشهد `Assets/JalsaFamily/Scenes/JalsaFamilyUI.unity`؛ Unity6000.3.29f1. لا مشروع ثانٍ ولا ترقية.
- [دليل الواجهة](15-unity-ui.md)، [الهوية Reference V2](30-reference-v2-integration.md)، [فن الرئيسية السابق](31-home-generated-art.md)، [طريقة العمل](13-working-method.md)، [سجل البحث](14-engineering-research.md). الوايرفريمات والأصول الأصلية محفوظة.
- [الحساب والمهام](22-account-and-tasks.md)، [هوية الروم](23-room-identity-and-settings.md)، [أدوات الروم](24-room-utilities.md)، [التصغير والبطاقة المتحركة](25-room-reference-analysis-and-floating-card.md)، [المساحات والسويب](26-room-spacing-and-swipe.md).
- [الخاص والعلاقات](18-private-chat-and-social-ui.md): متابعة الأشخاص المتبادلة أو صداقة مقبولة فقط؛ متابعة الروم وعضويتها منفصلتان. البيانات والحالات محلية للجلسة، ماشي تخزين أو صلاحيات سيرفر.
- [الألعاب السبعة والقرارات](README.md)، [مراجعة القواعد كدفعة واحدة](rules/batch-review.md):7 مواصفات و94 مثال قبول مخططاً، لكن القواعد لم تتجمد لمحرك لعب. تفاصيل كينزا وboard-mapالبارشيسي والوقت والتسويات مازالت تحتاج حسم.

التاريخ السابق محفوظ في [الأرشيف](STATUS-history-before-home-v2.md) و[L01](34-ronda-foundation-and-card-reuse.md). الأرقام السابقة تاريخية؛ الدليل التاريخي134لقطة/134فحص واجهة و54مجموعة منطق، والبحث التقني مستقل عنهما.



Screenshot review agreement2026-12-02: each visual/integration handoff to ChatGPT includes actual current Unity screenshots and review notes; recorded in AGENTS/PROJECT_MEMORY/CODEX_HANDOFF. Documentation-only update; no new rendering or runtime tests.
