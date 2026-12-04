# Native Unity loopback boundary -2026-12-04

127registers com.jalsafamily.client-core/client-unity with already-installed Newtonsoft3.2.2. Native loopback-only main-thread pump,16KiB stream cap/8s total deadline, strict typed JSON/Unicode and opt-in lifecycle component; no scene/gameplay replacement. PASS17actual editor request groups and5desktop protocol groups/10000syntax mutations; source binding and preserved955files/package entries. Probe runs in edit mode, not component Update/OnDisable scene proof. Diagnostics retained; see planning/127-unity-native-local-client.md. Next opt-in existing Ronda presentation/command bridge; no Android/public/auth/art changes.

# Portable client core -2026-12-04

126splits contracts/controller into packages/com.jalsafamily.client-core (netstandard2.1/C#9/noEngineReferences), desktop adapter references it. IClientClock replaces TimeProvider; monotonic Stopwatch controls retries independently of UTC display.25desktop-loopback groups and installed Unity API source binding PASS; not Unity runtime/transport/AOT proof. Core UPM package prepared but NOT registered; no Unity manifest/UI/backend changes. Next Unity-native local transport plus opt-in editor lifecycle probe, preserving local practice; no Android/public/auth. See planning/126-portable-client-core.md.

# Typed client boundary -2026-12-04

125adds framework-only net10client/Jalsa.Client plus tooling/test-client.ps1. One immutable pending play/context, no auto retry/flush, Close suppresses late private results, fresh snapshot after ACK/rejection.23actual-loopback+injected-fault tests PASS. NOT Unity-compatible by assertion: do not import net10or server/SQLite libraries into Assets. Next portable contracts/controller and Unity-native transport/editor-local validation, preserving UI; no Android/public/auth activation.

# Backend loopback API -2026-12-04

124adds Jalsa.LocalApi and tooling/run-local-api.ps1/test-http.ps1. Explicit local-test mode,127.0.0.1only, synthetic session selectors NOT authentication; never expose it publicly or wire real users.4096application body budget/8192transport backstop, strict six-field play commands and explicit private/public projections. Existing domain/SQLite/UI source untouched.22actual HTTP tests PASS. Next typed client and pending-command/reconnect contracts before UI integration; do not imply production identity/TLS/Android proof.

# Backend local persistence -2026-12-04

123adds server-only Jalsa.Infrastructure.Sqlite with Microsoft.Data.Sqlite10.0.15 and lock files. Use tooling/test-sqlite.ps1 plus test-backend-sdk.ps1. SQLite/native libs/private DBs never enter Unity or Git; generated test DBs stay under ignored .tools. Actual disk/reopen/process-kill tests now available, not power-loss/production/Postgres proof. Preserve private persistence versus public DTO boundaries. Next loopback HTTP/test-identity slice, no public/auth-service activation.

# Backend recovery contract -2026-12-04

Current backend slice122 adds RecoverableRondaMatch/IRondaMatchStore; storage records are server-private, never client DTOs. Store adapter must atomically CAS state/history/result/outbox, preserve immutable definition and never reuse match IDs. Tests use an in-memory double, not disk/process durability. Next actual local persistence adapter/conformance before HTTP; do not confuse current SDK/fault-injection tests with real DB/production proof.

# Backend SDK setup -2026-12-04

User explicitly authorizes installing the missing backend SDK. Use pinned local .NET10.0.404 via tooling/dotnet.ps1; setup/test commands in backend/README.md and121. Keep SDK/cache/builds ignored and outside Unity package source; preserve the existing rules output override. SDK verification now available; prior no-SDK notes describe historical evidence. No engine/Android/service activation implied.

# Backend/logic priority -2026-12-04

Latest explicit user instruction switches development to backend and logic. This supersedes the earlier UI-only backend deferral for authorized backend/application implementation. Preserve accepted UI/artwork and existing domain systems. Start from backend/Jalsa.Application and current STATUS/120; backend transport/identity/durability are separate boundaries, never trust client seats/outcomes. Do not activate paid services, deploy publicly, install SDKs just for research or resume APK testing. Keep local test/runtime evidence distinct from an SDK/HTTP/database/production claim. Historical single-screen UI rule still applies when UI work resumes.

# Single-screen UI priority -2026-12-03

Latest user instruction: Android/APK/toolchain work is deferred. Complete the current screen's UI and its focused tests before another screen. Current focus Rooms directory after completed profile slices111-117; do not run unrelated screen suites or automatically resume Android work. This supersedes114Android next-task notes. Preserve original art and inspect relevant retained references.

# Mandatory screenshot-reference review -2026-12-03

Before any UI/UX/artwork work, open the relevant originals in `planning/references/reference_screenshots/`. Use `planning/references/SCREENSHOT_REFERENCE_GUIDE.md` to locate them; record paths/findings and compare actual Unity screenshots. Preserve approved artwork and product decisions. Do not rely only on memory/old reports or copy screenshot identities/messages/values. Apply this to current work and all later UI tasks.

# Single-owner workflow -2026-12-03

User authorizes Codex to handle UI/UX/visual review and engineering together, without waiting for ChatGPT. This supersedes earlier split-owner waits. Preserve accepted art, use actual screenshots, document and commit each completed stage. Read current STATUS and incoming handoffs for context; no backend/Studio expansion or main promotion.

# Current engineering result110 -2026-12-02

Checkpoint109 integrated and technically reviewed: native338profile/4049checks plus349broad/325checks PASS. Read planning/110-full-profile-native-review.md and latest CODEX_HANDOFF for actual screenshots and frontend visual requests. Preserve109original construction/artwork and scoped long-ID/input clipping/localization fixes. ChatGPT visual review next; no final user approval or Android/device claim. Historical next-task pointers below are superseded.

# Screenshot evidence for ChatGPT review - 2026-12-02

Every meaningful visual/integration handoff must link actual current Unity screenshots, with relevant state/viewport/locale and concise change notes and requested corrections. Commit screenshots alongside CODEX_HANDOFF. Generated art previews are supplemental; they do not prove final interface rendering. Mark unavailable evidence honestly. See PROJECT_MEMORY.md for the standing user agreement.

# Full Profile artwork ownership — current user correction

**User correction (2026-12-02): Codex owns image generation and original decorative artwork production for the Full Profile, including regeneration and transparent-layer preparation. ChatGPT owns UX, layout/construction, component specifications and visual review. Coordinate asset keys, integration and native tests with Codex. This supersedes previous ChatGPT artwork-generation ownership for this scope. Preserve the 106 requirement for newly generated profile-specific artwork; Room is a style reference, not a source of copied decorative textures.** Read [checkpoint 107](planning/107-codex-artwork-production-handoff.md) and the latest CHATGPT_HANDOFF. Do not use rejected ChatGPT generated images. Preserve approved Room and existing technical contracts.

# Current engineering checkpoint ? Full Profile (2026-12-02)

User explicitly authorizes technical frontend integration, compatibility/logic fixes, native testing/screenshots, stage commits/pushes and reviewed develop integration without repeated approval. Preserve ChatGPT design/art ownership. Read [report103](planning/103-full-profile-integration.md) and latest [CODEX_HANDOFF](planning/ai-collaboration/CODEX_HANDOFF.md): FP-102 integrated self/contact profile with guarded local actions and native fixes; PASS78profile/155checks plus349app/325checks. Actual Android/device remains untested; no production services or Studio resumption. Fetch/read CHATGPT_HANDOFF at each new task. Older profile implementation-wait notes are superseded for supplied authorized frontend integration.

# Multi-agent collaboration (2026-12-02)

Explicit user workflow supersedes older develop-only authoring notes: ChatGPT owns frontend/design on `ai/chatgpt-frontend`; Codex owns engineering/integration on `ai/codex-engineering`. Read both handoffs, TASK_BOARD and ISSUES in [planning/ai-collaboration](planning/ai-collaboration/WORKFLOW.md) after PROJECT_MEMORY/STATUS. Fetch/status/diff before every task, preserve user edits, coordinate shared files, no force-push/reset. Integrate reviewed compatible work into develop; never change main without explicit approval. Existing Downloads Unity project only. Check incoming frontend at task start, not continuous polling. Full Person Profile is current; Studio paused. See [engineering review102](planning/102-full-profile-engineering-review.md). Production services remain deferred. Do not overwrite the other agent's handoff.

# Full profile design checkpoint — 2026-12-02

Read [101-full-profile-design-proposal.md](planning/101-full-profile-design-proposal.md) and its local static HTML study before continuing. Fresh source and targeted art review plus Unity 6.3 research are recorded. Design proposal only; final art, relationship/edit/RTL states, native validation and explicit implementation approval remain. Preserve all runtime assets and Mini Profile; Studio remains paused.

# Mandatory durable checkpoints — 2026-12-02

User explicitly requires project-file continuity across chats and AI providers. At every meaningful completed or interrupted milestone, persist a concise handoff with actual findings, rationale, examined evidence, approved/proposed decisions, changed paths, test status, blockers and exact next action. Update STATUS and a dated/numbered report; update PROJECT_MEMORY for standing agreements only. Commit on develop with coherent scope; if write fails, report it and preserve a portable checkpoint. Do not depend on chat memory or claim tests not run. Current resume: [100-full-profile-research-checkpoint.md](planning/100-full-profile-research-checkpoint.md), which supersedes only the next-action pointer in report 99.

# Current collaboration and research workflow (2026-12-02)

Read `PROJECT_MEMORY.md`, `planning/STATUS.md`, and relevant visual references under `planning/references/` before changing anything. GitHub `abdoelka752/karta`, with project root `Karta/`, is the shared source of truth; the user's existing Downloads Unity workspace is the local test target. Develop on `develop`; keep `main` stable until the user approves promotion. Deliver one scoped, reviewed commit per batch; user pulls and tests locally. ZIP is a fallback only on request. Never force-push, replace the project or claim unrun tests. Report the commit, paths, review and remaining test limits. Keep approved artwork and .meta GUIDs.

Analyze -> inspect memory/references -> research current official sources and compare compatible approaches -> plan -> design -> implement authorized scope -> review diff and regression risks -> test what is actually available -> document -> commit/deliver. Prefer stable APIs compatible with Unity 6000.3.29f1, not newer engine requirements or unnecessary packages. For design/research-only requests, stop before implementation. Record durable decisions in PROJECT_MEMORY, progress/evidence in planning. See [dashboard planning audit](planning/92-management-dashboard-research.md). Older local/ZIP and next-task statements below are historical where superseded.

# Current checkpoint — Dashboard paused; Profile research (2026-12-02)

User has temporarily paused Karta Studio at source candidate 10.6.7 (`b493111`); do not add dashboard modules or assume native acceptance. Read `planning/99-profile-reference-audit-and-handoff.md` for the next runtime profile design scope, evidence, code entry points and asset migration gates. Profile research/design only until the next explicit implementation instruction. Read the exact SUGO reference images/reports, not just file names. Keep reference library intact; retire superseded Karta assets from active resources/catalog only after replacement and dependency verification, preserving GUIDs for stable bindings. Never delete shared/fallback assets blindly.

# Latest authoring candidate — 10.6.7 integrated Studio polish (2026-12-02)

Read `planning/98-studio-design-system-polish.md`. One integrated visual batch: grouped navigation, fixed-size wrapping cards, shared split layout, compact forms, report rows, translation table and detail metrics. Retain 10.6.6 features and editor-only scope. Native compile/visual tests NOT RUN.

# Latest authoring candidate — 10.6.6 full Studio preview (2026-12-02)

Read `planning/97-full-studio-dashboard.md`. User requested a single integrated dashboard delivery, not one approval per module. All ten planned routes implemented at editor-preview scope; existing modules retained, new overview/games/economy/moderation/localization/settings. No production integration. Source candidate only; native compile and full UI tests NOT RUN.

# Latest authoring candidate — 10.6.5 Voice Rooms and Users layout (2026-12-02)

Read `planning/96-voice-rooms-and-users-table.md`. Rooms is an editor-only fictional directory with distinct activity/admission, background preview, ten microphones, read-only room roles and owner-scoped local admission demo/history. Users table aligns data with avatars and collapses columns at narrow actual browser widths. Store and runtime unchanged. 10.6.4 screenshots verify wide display and sticky Store actions only; native 10.6.5 compilation/tests NOT RUN.

# Latest authoring candidate — 10.6.4 Users and Store polish (2026-12-02)

Read `planning/95-users-management-and-store-polish.md`. Users is an editor-only fictional session directory with read-only balance/inventory, required moderation reason/confirmation/history. Store keeps existing local JSON schema and adds visual picker, clearer filters/cards, grouped fields and sticky actions. User 10.6.3 screenshot proves wide rendering only. No runtime/service/asset changes. Native compile and interaction checks NOT RUN.

# Latest authoring candidate — 10.6.3 mock Store (2026-12-02)

Read `planning/94-store-management-preview.md`. Store is editor-only, independent of shared artwork and player state; local JSON under Library. User screenshots of 10.6.2 show wide Artwork and navigation, not exhaustive testing. Polish compact artwork grid and menu; Users remains planned. No runtime changes, production transactions or SDK. Native compilation and tests NOT RUN for 10.6.3.

# Latest authoring candidate — 10.6.2 responsive Studio shell (2026-12-02)

Read `planning/93-responsive-dashboard-shell.md`. Existing artwork editor gains one responsive Studio shell, navigation, compact rail, and narrow single-pane details. Store/Users routes explicitly planned-only. Keep old menu and artwork behavior. Source candidate; native compile/visual/runtime tests NOT RUN. Do not use historical 10.6.1 evidence as current proof. User continues from `develop`; no runtime changes.

# Required project memory (2026-12-02)

The user explicitly requires durable design/asset continuity. Before every task, read `PROJECT_MEMORY.md`, then `planning/STATUS.md`, then only relevant linked documents. Use the active Downloads Unity project identified there; historical Documents/Godot notes are not the current runtime. Treat accepted design/assets as standing decisions across all pages. Reuse the shared catalog/theme; do not silently regenerate or replace approved artwork.

When the user explicitly accepts a design/asset, record the exact scope/date/resource/reference in `PROJECT_MEMORY.md`. PROJECT_MEMORY is decisions/reminders only: never store task names, implementation progress, test results, remaining work or next steps there. Put those in STATUS and the existing planning documents; do not create a duplicate work tracker in memory. Separate user approval, implementation and verification. New explicit user instructions supersede earlier memory; verify current files before acting. Keep global assistant memory updates limited to explicit user requests.

# Latest authoring patch - 10.6.1 artwork dashboard (2026-12-02)

Read `planning/91-ui-artwork-editor-dashboard.md`. User requests focus only on editor UI/UX and future asset editability. Dashboard uses category tabs, named thumbnail grid, search, Original/Current review, Replace/reset, optional legacy/changed filters, native scene preview and existing Undo/shared bindings. External chosen images import uniquely under ArtworkOverrides; originals are retained. No game/domain source changes. Editor appearance is in `Editor/UiArtworkEditor.uss`.

PASS:20 native dashboard controls/layout/import checks and6 authoring/Undo checks, plus installed-API source binding. Game source/styles/domain/source fonts/330 original images/config/GUIDs unchanged. Two FontAsset files were incidentally reserialized during native refresh; see source-review notes, do not claim full byte preservation. Manual desktop/file-dialog/visual walkthrough and Android tests NOT RUN. Keep task evidence in planning; memory holds decisions only.

# Latest applied patch - 10.6 application UI and artwork editor (2026-12-02)

User authorized unifying all application screens with the accepted room UI/UX/artwork and a shared in-Unity artwork editor. Read `planning/90-app-ui-unification-and-art-editor.md` and `planning/UI-ARTWORK-EDITOR.md`. Direct changes in this Downloads project; no ZIP unless requested. Asset audit330 originals and optional generation plan retained; no new art generated.

- Shared `JalsaUnifiedTheme.uss` covers the common shell/panels/fields/tabs and ordinary drawers. Reuse room portrait layers, white header glyphs and drawer gestures. Preserve approved Home logo/banners/dock, room backgrounds and all7 table geometries.
- Open **Jalsa Family > UI Artwork Editor** for shared replacements. Use stable resource keys with `UiArtwork.Load<T>` for new artwork consumers. USS images also participate through generated `JalsaArtworkOverrides.uss`; edit the catalog through the window, not generated output. Scan after adding/importing assets. Original references are lazy; serialize replacements only. Keep .meta GUIDs.
- Applying/Undo refreshes the current preview and closes open drawers while preserving local simulation. Do not run authoring probes concurrently with UI captures. Catalog changes are appearance only; never grant roles/VIP/coins or change game meaning from artwork.
- PASS:340 native captures /325 local checks /zero errors;6 native editor authoring/Undo/restore checks; editor and player-branch source binding.330 original binaries, tracked settings/packages/domain and prior GUIDs unchanged. Existing68-group report has matching source hashes, not a new domain rerun.
- NOT RUN: fresh Android build/install, real touch/keyboard/cutouts, screen reader, performance and exhaustive manual editor mouse workflow. Next is user visual/editor review and Android interaction verification; production services remain deferred.

## Previous verified baseline

# Latest reviewed patch - 10.5.5 (2026-12-02)

User authorized direct edits in this Downloads project; no ZIP unless requested. Read `planning/89-ui-native-review-10.5.5.md`. Fixed the blank room header cover, clipped header ID and RTL Quinza formula using existing assets. Current native review PASS: 220 captures / 311 local checks / zero errors; 68 pure specification groups PASS. Android/device tests NOT RUN. Preserve production configuration and domain logic; no new artwork/backend.

For subsequent native reviews, use the existing open scene and `review-existing` setup request; do not invoke the installer to reconfigure tested settings. Verify an explicit current run with `python planning/tools/verify_unity_ui.py --evidence-dir planning/ui-evidence-runs/<run>`. Historical evidence does not validate future source changes.

# Current development priority - UI/UX first (2026-12-02)

This instruction supersedes older backend-first, logic-first and roadmap continuation notes below. Latest directly applied UI patch is 10.6; native evidence and limits are recorded above.

- Goal: complete, polished, interactive mobile UI prototype, verified on Android before production backend integration.
- Current scope: all screens, drawers, popups, lists, navigation, inputs, buttons, interaction states, visual design and animations. Refine consistency, typography, spacing, alignment, responsiveness, accessibility and smooth transitions using the approved design system.
- Preserve approved designs, artwork, existing functionality, domain logic and working systems. Do not remove them because backend work is deferred. Do not generate artwork unless explicitly requested; reuse approved assets.
- Use existing local simulation and mock data, kept separate from UI components. Add only minimal local logic required for interactive, testable interfaces. Keep clean UI/service boundaries and data contracts so real services can connect later without rebuilding the UI; do not introduce speculative frameworks.
- Deferred unless explicitly authorized: production databases, authentication, multiplayer networking, real voice communication, cloud services, payment systems and complex game logic. Do not start these or Room Level/business-rule implementation automatically after UI approval.
- Workflow: inspect implementation -> analyze relevant visual references -> review proportions, typography, spacing, alignment and hierarchy -> identify duplicate components/actions -> reuse approved design system -> implement the authorized interface -> verify responsive layouts and interaction states -> update project documentation -> deliver one reviewed patch.
- Keep work bounded. Avoid unnecessary refactoring, excessive research and unrelated changes. Preserve Unity 6000.3.29f1, render pipeline, working Android toolchain, Input System configuration, .meta files and GUIDs. Use the existing project; never replace it with a second project.
- Review 360x740, 360x800, 390x844 and 430x932 with Darija RTL, French and English, real text wrapping, safe areas and keyboard behavior. Record PASS / FAIL / NOT RUN separately for static checks, compilation, Unity runtime/captures and Android/device tests. Earlier APK success does not validate the latest patch.
- Current continuation: review the unified application and artwork editor, then Android touch/keyboard/safe-area verification and remaining state coverage in bounded batches. Production services, persistence and online roadmap items remain deferred. Do not claim device verification from editor captures.

## Earlier deliveries and historical decisions

# Patch 10.5.4 — room visual system (2026-12-02)
Read `planning/88-room-visual-system-10.5.4.md` and static review JSON. Apply over 10.5.3. Scoped typography, compact lobby only, system chat notes, stable visual transitions; retain all approved art, fonts, controls and permissions. No engine, Input System, Android, backend changes. Native tests NOT RUN.

# Patch 10.5.3 — compact room icons and purple tools (2026-12-02)
Read `planning/87-compact-room-chrome-10.5.3.md`. Apply over 10.5.2. Room-only smaller glyphs, input/footer and mic visuals; restore approved purple invite-button skin with white glyphs on both Tools tabs and toggle states. Keep mic hit targets, room lifecycle/permissions, game art and all settings. Native tests NOT RUN.

# Patch 10.5.2 — compact room settings and tools (2026-12-02)
Read `planning/86-lucide-room-tools-10.5.2.md` and static review JSON. Apply over 10.5.1. Direct label-free compact settings; move welcome and owner-only lock to existing Tools tabs; preserve independent admission and all accepted art. One-click Lucide editor importer (upstream SVG download unavailable here, painter fallback). No package/engine/Android/Input changes. Native tests NOT RUN.

# Patch 10.5.1 — independent room admission (2026-12-02)
Read `planning/85-independent-room-10.5.1.md`. Consolidated replacement for unapplied 10.5, install directly over 10.4.5. Room ownership, presence, admission and match state independent. Existing privacy becomes owner-only closed admission, owner may return to reopen; existing participants remain, restrictions override. No real backend or remote/background engine; native tests NOT RUN. Preserve art and all previously approved rules.

# Patch 10.5 — room lifecycle (2026-12-02)
Read `planning/84-room-lifecycle-10.5.md` and static-review JSON. User approved 10.4.5 and requests next stage. Strengthen existing single local room session, minimize/restore, leave/presence release, switch confirmation, match guard, app pause and card callback cleanup. Preserve all artwork, Compact UI, roles, game engine, Input System and Android. No actual voice/network/background play/persistence or new host policy. Unity and C# tests NOT RUN. Apply over 10.4.5.

# Patch 10.4.5 — flush background gallery (2026-12-01)
Read `planning/83-flush-background-gallery.md`. Match 9:20 card/preview bounds with Unity 6.3 native aspect ratio, no padding, no geometry feedback; explicit Owner/SuperAdmin only, revalidate on selection. Preserve all approved UI, images and settings. Native tests NOT RUN. Apply over 10.4.4.

# Patch 10.4.4 — compact background picker (2026-12-01)
Read `planning/82-compact-background-gallery.md`. Three matching tool tiles, three-column image-only gallery, contain sizing, original garden plus five flat color placeholders; no generated artwork or progression changes. Keep existing IDs and permissions. Apply over 10.4.3. Native tests NOT RUN.

# Patch 10.4.3 — room background gallery (2026-12-01)
Read `planning/81-room-background-gallery.md`. Remove redundant Tools mic drawer (retain direct and hold seat controls); add shared compact scrollable room background picker, independent preview room level, selected/locked state, in-place update, five temporary art textures, owner/Super Admin only. No real progression/persistence/backend. Preserve accepted room UI and 10.4.2.1 bounded layout. Native tests NOT RUN. Apply over 10.4.2.1.

# Patch 10.4.2.1 — shared drawer layout hotfix (2026-12-01)
Read `planning/80-shared-drawer-layout-hotfix.md`. User reports recurring Layout errors in Room Settings on 10.4.2. Remove shared content-geometry height feedback; compact independent budgets and bounded scroll; preserve all accepted art/logic/Android. Native verification NOT RUN. Apply over 10.4.2.

# Patch 10.4.2 — Compact shadow-free room UI (2026-12-01)
Read `planning/79-compact-room-ui-and-device-photos.md`. Preserve 10.4.1 rules and accepted tier art. Repaint room controls without shadows, compact spacing, native input, typed @ picker, bounded lists, direct local cover/banner selection. New Android source plugin; no Unity/Android build or native tests run. Apply over 10.4.1.

# Patch 10.4.1 — Compact mention & room action audit (2026-12-01)
Read `planning/78-compact-mention-room-action-audit.md`. User asks for one profile Mention with yellow inline prefix and clickable sent target, no quote/reply UI; audit and remove redundant room tools, keep seat lock on seat settings, preserve artwork/role consent/Android. Native and pure C# tests NOT RUN. Apply over 10.4.

# Patch 10.4 — Room communication (2026-12-01)
Read `planning/77-room-communication-10.4.md`. User approves progressing after 10.3.1. Local bounded chat with replies/mentions/rate guard, no full redraw on send or mic toggle; separate local listener/admin mute, stable invite updates. Preserve accepted UI, person role workflow, game rules and Android/Input System. No SDK, backend or audio. Native and pure C# tests NOT RUN. Apply over 10.3.1.

# Patch 10.3.1 — compact person role actions (2026-12-01)
Read `planning/76-compact-person-role-actions.md`. User rejects extra management navigation; existing Mini Profile > More is the primary route. Membership before promotions in profile flow, pending single row, recipient acceptance only, direct rank-specific removal preserves underlying membership, existing mic/moderation unchanged. Hide management center entry points, retain audit/core, keep all accepted art/input/Android. Native and C# tests NOT RUN. Apply over 10.3.

# Patch 10.3 — Room management (2026-12-01)
Read `planning/75-room-management-10.3.md` and `planning/75-room-management-static-review.json`. User reports APK export and phone test succeeded on 10.2.7, approves starting local management. New staff center, capacity, searchable fixed-height virtual directory, pending role invites, typed bounded local audit, demo invite support and revalidation. Keep all accepted art, game rules, room level deferred, Input System and Android setup untouched. Existing public lists/pickers and full backend/presence/audio/persistence remain deferred. Native compilation/tests NOT RUN; source candidate only. Apply over 10.2.7.

# Patch 10.2.7 — bounded details layout and progressive profile art (2026-12-01)
Read `planning/74-details-layout-and-tier-progression.md`. User accepts 10.2.6 except repeated runtime layout errors in Room Details, wants registered room members with plain avatars instead of spectators, and distinct increasingly rich top-edge/background art by profile tier. Keep all other approved artwork, chips, carousel, animation, logic and local Input System. Details/member list use independently bounded scroll viewport. Native compilation/runtime NOT RUN; layout cause candidate, not confirmed. Apply over 10.2.6.

# Patch 10.2.6 — compact unified room artwork (2026-12-01)
Read `planning/73-compact-unified-room-art.md`. User approves frames and requests cohesive materials, new chip/card art, compact scrollable invite list and consistent room details. Preserve five icon+number chips, carousel, frame tiers, permissions, one-tap mic and stable switch, game rules and local Input System. Native checks NOT RUN. Apply over 10.2.5.1.

# Patch 10.2.5.1 — USS slice-scale unit hotfix (2026-12-01)
Read `planning/72-uss-slice-scale-hotfix.md`. User reported seven USS import warnings in 10.2.5, zero errors. Specify px on all seven RoomSocial.uss slice-scale declarations without changing numeric values or other CSS. Preserve all design, behavior and local Input System. Native import/render NOT RUN. Apply over 10.2.5.

# Patch 10.2.5 — compact social consistency (2026-12-01)
Read `planning/71-social-drawer-consistency.md`. User native screenshots approve tier frames but reject pill edge, weak background, heavy name and circular More. Retain tier art, five chips, carousel, functions, font, RTL and input; reuse approved mic artwork for shared room drawer controls. Native verification NOT RUN.

# Patch 10.2.4.1 — compile hotfix (2026-12-01)
Read `planning/70-profile-stylecolor-compile-hotfix.md`. User reported CS0029 at RoomPremiumArtwork.cs:84. Explicit Color32 -> Color -> StyleColor conversion; no visual, logic, asset or settings changes. Static check only; native compile/runtime NOT RUN. Apply over 10.2.4.

# Patch 10.2.4 — latest continuation (2026-12-01)
Read `planning/69-layered-profile-art-and-shared-drawers.md` and `planning/artwork/profile-tiers-v1/manifest.json`. Preserve accepted copper/purple/gold/royal cosmetics and existing compact five chips, carousel, Arabic font/RTL, local room rules and portal. Reusable transparent tier layers and standalone crest/background assets, schedule only on visible mini profile, no cosmetic entitlement. Four explicit own-room local demo spectators. Shared drawer headers, no painted grip; mic crest raised, 10.2.3 direct admission and stable lock unchanged. Native compile/runtime NOT RUN; install over 10.2.3 and keep local Input System.

# Patch 10.2.3 — latest continuation (2026-12-01)
Read `planning/68-mic-one-tap-and-stable-switch.md` first. User tested 10.2.2 and requests one-tap admission, no redundant sit row, in-place lock refresh and better art alignment. Owner/staff/member short tap joins an open empty mic when not seated elsewhere; staff hold (450ms, release within 12 panel units) or Tools gear opens administration; locked/occupied/visitor rules retained. Lock updates only switch and underlying slot glyph; no Show/reopen. Existing 16 artwork textures unchanged. Native compilation/render/gesture tests NOT RUN. Preserve local Input System.

# Patch 10.2.2 — latest continuation (2026-12-01)
Read `planning/67-mic-premium-artwork.md` first. Approved asset sheet integrated as 16 cropped transparent runtime textures with live localized text; two-stage mic settings/picker flow preserved. No rules, font, portal or Input System change. Native Unity compile/render NOT RUN.

# Patch 10.2.1 — latest continuation (2026-12-01)
Read `planning/66-mic-social-picker.md` first. User approved mic social mockup. Two-stage settings/picker, compact white/purple social rows, true spectator filter, existing competitive invitation semantics, no TTL, preserve all other approved features. Native compile/render/captures NOT RUN. Preserve local 10.1 Input System. No real audio/network/identity.

# Patch 10.2 — latest continuation (2026-12-01)
Read `planning/65-room-system-patch-10.2.md` and `planning/65-room-system-static-review.json` first. User authorized coding. Room-only source candidate: no visitor mic/membership requests; non-reserving no-TTL mic invites; game invites 60s; role invitations in Notifications (default 5 min, configurable 3–10 min), first valid acceptance within configurable cap 4 SuperAdmin/6 Admin; room-level mapping deferred. Owner protected, staff manage lower roles only, admin cannot grant/revoke, separate accepted membership. Focused chat hides side tools; personal mic visible only when seated. Keep user's 10.1 Input System/project settings/actions/lock files untouched. No engine, art, font or approved mini-profile changes. No native compile/runtime/device/backend/audio tests run. Pure C# tests added but NOT RUN. Continue exclusively Room after user native test. Local simulation only, not durable or authenticated. Historical notes below are subordinate to latest decisions.

# Jalsa Family / جلسة فاميلي — working instructions

> Room system planning (2026-12-01): read `planning/64-room-system-permissions-and-composer.md` before the next consolidated room implementation. User asks to study preliminary mic visibility, focused chat and owner/super-admin/admin permissions. Preserve all approved art and existing 10.1 input setup. Proposed policy only; no source changes or native tests. User reports successful local navigation/scroll; exact final input backend setting not independently verified.

> Patch 10.1: read `planning/63-input-system-migration.md` first. User screenshot reports 0 errors and legacy Input Manager warning on 10.0.1. Preserve approved portal/social/game UI and all runtime source. Pin Input System 1.20.1 and select new-only backend; native package resolution, compile, Play Mode and device input NOT RUN. Keep UI Toolkit pointer/keyboard events and default event system; no extra PlayerInput/uGUI EventSystem. Verify local setup and record Unity-generated lock/actions before final acceptance.


> Patch 10.0.1: read `planning/62-mini-profile-pointer-compile-fix.md`. User reported CS0104 in 10.0 carousel; fully qualify UI Toolkit PointerType.mouse. Preserve consolidated 10.0 design and all behavior. Native compilation NOT RUN. Continue the planned native review only after compilation succeeds.

> Patch 10.0: read `planning/61-mini-profile-consolidated-v10.md` first. User explicitly wants cumulative reviewed batches, not separate patch per small UI change. Preserve five compact icon+number chips and clean white drawer; retain font/RTL, existing permissions and game logic. Research, compare actual screenshots, implement related changes together, review before packaging; no unverified native claim. Native tests NOT RUN.


> Patch 09.11: read `planning/60-mini-profile-stat-chips-reintroduced.md`. The 09.10 mini-profile cleanup went too far by removing the chips. Keep the spectator status hidden, but restore compact stat chips under the ID using icon + number only (no text labels), and keep the card spacing closer to the reference. Preserve the 09.7 font/RTL fixes and the 09.9 drawer structure. Native compile/render NOT RUN.



> Patch 09.8: read `planning/58-mini-profile-visual-refinement.md`. User accepts 09.7 Regular font and RTL direction, but rejects the mini-profile card finish. Restyle only the floating participant card so chips/badges, stat cards, action icons and bottom surface feel closer to the approved social reference; remove the gray footer strip. Preserve 09.7 text direction fixes, nullable preview data and existing room logic. Native compile/render NOT RUN.


> Patch 09.7: read `planning/57-regular-font-and-rtl.md`. User prefers Noto Naskh Regular after native 09.6 comparison. Select existing Regular resource; text direction and UI mirroring separated; dynamic chat/form direction, no game geometry changes. Native compile/render NOT RUN.


> Patch 09.6: read `planning/56-font-comparison-compile-hotfix.md`. User reported three 09.5 compiler errors; explicit UnityEngine.TextAsset and StyleColor(Color) conversions fix reported source locations. No font or layout changes. Native compilation NOT RUN.

> Patch 09.5: read `planning/55-font-selection-native-comparison.md`. User rejects prior typography. Use developer-selected imported static UI font and native Game View comparison; preserve original assets. Native verification NOT RUN.

> Patch 09.3: read `planning/53-font-routing-compile-hotfix.md`. User reported CS0104 in 09.2. Explicitly qualify UIElements.TextElement; no font behavior changes. Native compilation pending.

> Patch 09.2: read `planning/52-font-routing-and-readability.md`. User installed standard Naskh; separate Arabic/Latin label routing and mini-profile readability candidate. Console `JALSA_UI_FONTS` identifies resources. Native checks NOT RUN.

> Patch 09.1: see `planning/51-ui-font-import-hotfix.md`. Accept user-imported standard Noto Naskh Regular with explicit confirmation if UI variant is absent. Preserve original fonts and runtime resource keys. Unity verification pending.

> Patch 09 typography candidate: see `planning/50-ui-font-selection.md`. User prefers Noto Naskh Arabic UI (not yet visually approved in Unity); optional Roboto Latin and preserved old fallback. No font binaries in delivery. Icons redesign remains pending. Do not claim matching SUGO font or native verification.

> Previous continuation: read `planning/STATUS.md` and `planning/49-approved-social-design.md` first. Patch 08 implements the approved reference board as a source candidate. Preserve current game, roster, moderation, mutual follows and drawer gestures. Original decorative frame is not VIP entitlement. Unity compile/captures/device tests NOT RUN. Await user visual review.


## Scope and continuity
- Latest implemented lobby slice: `planning/40-table-lobby-and-corner-seats.md`, superseding the planned-only note below. Room entry has four vacant physical corner chairs and seven inline game choices, no automatic start. Mute belongs to seated identity; guest voice was in Tools in this historical slice; Patch 02 restores the ten controls below the table (Tools remains available). Guest voice never counts as game seating. Rule-dependent modes and per-player simulated consent gate owner Start; roster changes invalidate consent. Parchisi2/3/4 previews, Hez2 individuals, Touti4 teams, Quinza2 and chess/draughts2; Ronda3 stays an explicit preview while2/4 use the local engine with explicit LocalSeat/private-hand mapping. Practice/session boundaries are per room; active agreed matches require Return to selection before changing mode. PASS:54 logic groups,134 captures/134 native checks. Same editor/project/assets; no new SDK/audio/network/economy. Actual touch/device proof remains next; prior counts below are historical.
- Latest planned follow-up: `planning/39-table-lobby-and-game-modes.md` (not implemented). User wants four voice-enabled player chairs at physical table corners, game selection before Start, two-player top-left/bottom-right positions, Parchisi3 FFA and Parchisi4 team/FFA choice. Latest clarification: each game must respect its own legal counts/modes; no universal card-game FFA. Ronda3 is documented but engine still2/4 teams; Touti4 teams, Hez2 2/3/4 individuals, Quinza provisionally2, chess/draughts2. Next bounded implementation: lobby/corner chairs/mode gating, preserving existing Ronda engine and hidden-hand identity mapping. Existing118/112 and46 results validate38 only.
- Latest room interaction revision: `planning/38-enclosed-table-drag-and-seats.md`. Opaque enclosing table for seven layouts; Ronda uses pointer drag/drop without a Play button. Footer mic only toggles seated publisher mute. Local `SeatRoster` separates game/mic consent, capacity, 60s invitation reservations and proposed 30s reconnect grace; departed players get computer cover until next-round replacement. Owner/member game invitations and owner mic invitations are explicitly simulated locally. Four-seat Ronda lobby begins with two vacancies; start/restart/capacity are owner-only. PASS: 46 pure groups, 118 captures/112 native checks. Actual touch, other games' logic and network delivery remain deferred; prior counts below are historical.
- Latest room visual revision, 2026-11-30: read `planning/37-room-social-reference.md`. User explicitly requested the supplied garden social-room style. `RoomSocial.uss` is room-scoped; `RoomGlyph.cs` provides original white line icons/neutral avatars; generated garden master/prompt/manifest live in `planning/artwork/room-v1`. Keep the game/table/hand logic, with order game > ten mics > audience > chat. Inline room TextField retains per-room local drafts/focus; preview submissions are tagged/bounded and never delivered. Calendar reuses task preview; gift is descriptive only. 107captures/98native UI checks PASS; rules unchanged with prior38groups. Native input needs >=80px usable width and footer containment; override old generic chat flex/TextElement background. Actual device keyboard/touch/export/performance remain untested. Next: user review then Android verification; no automatic services/economy. Earlier layouts/counts below are historical where superseded.
- Latest room/table revision, 2026-11-30: read `planning/36-ronda-seats-and-room-cleanup.md`. Taller Ronda surface; image-only circles with team scores/captured groups; separate fanned local hand and hidden other hands; explicit two/four-seat offline practice. Shared room removes redundant headers, shows up to ten audience avatars plus exact overflow and an all-viewer list, and uses larger mic circles with existing preview permissions. Only one toolbar exit trigger opens Keep/Exit; swipe and floating card remain. 38 rule/practice groups and102captures/91local UI checks PASS, not device/backend proof. Next: user review, then actual Android touch/readability/build/performance verification. Earlier counts/layouts below are historical where superseded.
- Latest Ronda slice, 2026-11-30: user requested continued work and a compact Ronda table. Read `planning/35-ronda-local-practice-and-table.md`. Opening replacement now preserves dealt hands/accepted cards and records validated replacement permutations; `RondaPracticeSession` supplies offline1v1 play, a random first dealer, a bot limited to its own observation, and successive rounds preserving scores/rotating dealer. Unity uses native vector felt,65x96 hand targets, adapting two-row center, explicit capture preview and real local commands.37 rule-test groups/500 rounds/18000 replay moves and95captures/80native UI checks PASS. Computer reply pauses on navigation/disable/sheets and resumes on return/close. SeededSystem.Random is practice-only, not online entropy. NoAPI/economy/audio service or SDK/device claim. Next: user table/practice review and an actual Android readability/touch/build/performance proof; do not reimplement the already completed L01 opening/UI wiring described below.
- Latest implementation, 2026-11-30: user authorized proceeding after research and supplied the prior KARTA `redrawn_v1` card directory for reuse. Read `planning/34-ronda-foundation-and-card-reuse.md`. L01 pure C# Ronda round source is in `packages/com.jalsafamily.rules`, consumed by Unity via local UPM, with30 executable specification groups and500 deterministic rounds/18000 moves passing.40 unchanged card PNGs, source provenance and SHA-256 manifest are retained; native review now88captures/69UI checks. This is not a server, SDK/.NET10 build, NUnit, device or production shuffle claim. Opening replacement, host clock/entropy, match-level round rotation and Unity gameplay wiring remain. Exact next slice: explicit opening preparation and local Ronda practice wired to domain commands, without API/economy. Earlier research-only/visual-wait notes below are historical where superseded.
- Latest phase: user accepted the Home concept and requested backend/logic technology, algorithms, performance, security and SOLID/project-structure research. Read `planning/33-backend-and-logic.md`, `planning/backend/research.md` and `planning/backend/acceptance-plan.md`. API/service integration remains later. The C# shared-rules / ASP.NET / PostgreSQL direction is a researched proposal, not an installed or benchmarked stack. Next bounded deliverable is L01 (independent rules contract and Ronda tests); preserve the current UI. Do not treat existing88 UI captures/66 preview checks as backend tests.
- Latest accepted Home concept: `planning/32-home-lounge-refinement.md`.12 new assets in `Resources/JalsaHomeV2`, with untouched masters/prompts/manifest in `planning/artwork/home-v2`; keep the original V1 Arabic logo. Center Home56px, other tab icons42px, sculpted dock, icon-only Tasks/ad-preview header and3 selectable event concepts. Banner titles stay native/localized; all seven game routes remain. Fresh88 captures/66 local UI checks passed; these are not backend/device tests. Hidden labels/tooltips are not native screen-reader support. Setup rebinds Home USS/UXML dependencies; avoid nested rounded overflow clipping, which caused white panels. Preserve the accepted UI during logic work.
- Latest artwork is applied Reference V2: read `planning/30-reference-v2-integration.md`. User rejected flat Flow studies, re-supplied Rush Royale `planning/references/rush-royale/04-interface.jpg`, then explicitly requested application.36 icons/six buttons now live in `Resources/JalsaReferenceV2`; retain source sheet, cleaned cuts, manifests, older art and V4 surfaces. White symbol tint preserves their colors; Painted USS uses new action skins with live labels. Fresh83 captures/59 local checks, import/source verification and sampled visual review PASS; mobile tests remain outstanding. Next task is user visual review, not automatic gameplay/backend or a larger kit. Inspect actual retained references before generating more art;2D does not mean mandatory flat vector fills.
- Read `planning/STATUS.md` first, then only the documents relevant to the active task.
- Historical backend/logic research remains reference material only. Current priority is the UI/UX-first instruction above; production services and complex game logic remain deferred unless explicitly authorized. Preserve existing domain logic and keep unresolved rules explicit.
- Canonical Unity project is the existing `tooling/unity-smoke-test`; its historical folder name does not mean its UI source is disposable. Open `Assets/JalsaFamily/Scenes/JalsaFamilyUI.unity`. Preserve `planning/wireframes/` as the original visual reference.
- Read `planning/18-private-chat-and-social-ui.md` for the current social UI revision. Home/profile/rooms/messages are wireframes, with session-only fixtures in SocialPreviewState.cs. Private text requires mutual person following or accepted friendship; room following and room membership are separate. Never treat local fixtures or UI gates as real persistence or server authorization.
- Latest Home layout is in `planning/21-home-parchisi-layout.md`: no My room, Rooms or Practice shortcuts in Home content; retain the Rooms bottom tab and practice in game setup. Daily tasks use a small top button and events a banner. These remain previews without coin awards or event registration.
- Latest account/task reference is `planning/22-account-and-tasks.md`: user-supplied SUGO Me/Tasks layouts are authorized references. Keep VIP and level marked as samples; no subscription activation, invented wallet balance or visitors. Account and Home open the same three-task preview with no reward mutation.
- Latest room identity revision is `planning/23-room-identity-and-settings.md`: room picture/name card above the account wallet; room settings belong inside the room, accessible through its picture and owner gear. Visitors see read-only information and a follow heart. Cover selection, metadata and privacy remain session-only previews, with no device photo library or server authority.
- Latest room utility menu is `planning/24-room-utilities.md`: separate from owner identity settings, with game switching, Share, listener-only Room Mute and Music. User deferred native sharing, phone file selection and room music streaming. Never simulate delivery, playback, scanning a phone library or an active broadcast. Mute preview is local and per room; it does not change mic permissions.
- Latest supplied room references and draggable mini-room behavior are analyzed in `planning/25-room-reference-analysis-and-floating-card.md`. Keep minimizes the in-app local session, tapping restores it, dragging moves it, and X leaves presence without deleting the owned room. It is not an OS overlay or actual background audio. Keep ten-person capacity, game-first layout and approved economy; additional visible reference features remain proposals.
- User requested all seven rulebooks as one batch: review them together, without stopping for approval after each game. Use `planning/rules/batch-review.md` for coverage and remaining gaps; unknown local rules stay explicit.
- Keep the existing Unity editor/project open. Do not create or launch a second project to continue this work.
- Unity 6.3 LTS 6000.3.29f1 is installed; normal editor and native UI scene work. Prior batch-mode licensing failed; do not treat that historical failure as proof the GUI is blocked. UI renderer captures still do not prove mobile export or device performance.
- Preserve the seven confirmed games and all user decisions in `planning/README.md`. Historical Godot comparisons are not the current implementation direction.

## Every task
- User explicit standing instruction (2026-12-01): before coding, fixing, designing, generating artwork or changing Unity/game/app/UI systems, research the current version-matched official documentation, supported APIs, reliable contemporary references and relevant known issues. Record sources and implications; choose stable compatible approaches over novelty. Inspect actual project and user evidence; verify with native tests when available. If internet or native testing is unavailable, state that and distinguish proposed changes from confirmed results. Never present a visual mockup or a loaded-resource log as actual rendered acceptance.
- User-confirmed workflow (2026-12-01): preserve the existing Unity project, assets and accepted behavior. For every change, fix or research task, record the request, actual implementation, exact changed paths, important design decisions, verification evidence (including failures and NOT TESTED), user feedback, pending issues and next task in project documentation. Update `planning/STATUS.md` and a dated/numbered handoff or change note; update `AGENTS.md` when standing instructions or the continuation point change. Record incomplete work too, and never label unverified work as tested. Maintain these files even when switching between ChatGPT, Codex or other developers.
- Deliver only changed/new files in each ZIP, with original relative paths under `Karta/` so the user can extract and replace. Include the updated documentation in the same patch. Never resend the whole project unless explicitly requested. Identify the prerequisite patch/version and any necessary deletion separately. Do not replace unrelated files or silently discard previous work.
- Do not start another implementation phase merely because a previous visual change was accepted; follow the next explicit user request.
- Historical painted-icons-v1 preparation and integration remain in `planning/29-painted-art-integration.md`; runtime now uses Reference V2 as described above. Preserve the V1 master/raw cuts; do not regenerate them or reapply the rejected Flow studies.
- Approved V4 social style and reusable transparent kit: `planning/28-v4-ui-implementation.md` and `planning/ui-kit-v4/README.md`. Existing UXML loads the V4 stylesheet after structural USS; original SVG sources export to transparent PNG resources. Preserve live localized labels, existing routes and UI-only scope.
- Latest room spacing and gesture revision: `planning/26-room-spacing-and-swipe.md`. Physical left-edge swipe minimizes; preserve board/chat interactions and the button alternative. Compact circles keep wider hit surfaces; mobile gesture conflicts and touch usability remain untested.
1. Inspect current state and define one concrete deliverable plus acceptance criteria.
2. Research changing APIs, compatibility, security, performance and service limits before making the relevant decision. Prefer official, version-matched documentation. Record URL, date, finding, limits and project implication in `planning/14-engineering-research.md`.
3. Distinguish confirmed user decisions, verified source facts, proposals, and unknowns. Never invent regional game rules.
4. Make a bounded change. Verify it using the checks appropriate to that change; review the resulting files/diff.
5. Update `planning/STATUS.md` with evidence, remaining work and the exact next task. Report PASS / FAIL / NOT TESTED honestly.

## Engineering and design
- Follow `planning/13-working-method.md`. Use supported stable features, with pinned versions; newer technology needs evidence of suitability before adoption.
- Keep game rules independent from Unity views, network transport, audio and persistence. Use explicit state transitions and validated commands; add abstractions only for actual boundaries.
- Server validation must govern online actions, hidden information, coins and ranking. Room ownership never grants authority over balances or shuffle results.
- Do not commit credentials, tokens, private chat/audio, raw identifying logs, downloaded installers, Unity Library/Temp or build artifacts. Never implement custom cryptography.
- Parchisi STAR remains the original game-art reference. The user's later explicit direction also authorizes the supplied SUGO screenshots as layout/style references for room lists, messages and interaction notifications. See planning/19-reference-social-lists.md. Do not copy reference people's photos, identities or private messages. Production art requires an appropriate license or original creation.
- Mobile portrait, Darija Arabic RTL, French and English; visual review must include readability, mixed Arabic/numbers, safe areas and all seven tables.
- Measure performance on actual target devices later. Editor memory, successful compilation and screenshots are separate evidence.
- No paid services, billing activation, engine upgrades or new SDK installation just to investigate an option. Record free quotas and overage behavior before integration.

## Efficient context use
- Use targeted `rg` and short excerpts; exclude generated folders and large logs. Reuse current research until version, scope, price, policy or evidence changes.
- Research only the next decision; usually 2–4 targeted queries, then adapt if unresolved. Store concise findings and links, not copied manuals.
- Keep `STATUS.md` short. Do not reread the whole dossier or repeatedly run broad checks without a new reason.
- Do not modify global assistant memory unless the user explicitly requests it.
