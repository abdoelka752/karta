# جلسة فاميلي — Native Unity UI v0.1

Updated 2026-11-29. The user authorized UI before gameplay and backend. The [original wireframes](wireframes/README.md) remain preserved.

Latest visual revision: [shared social-room wireframe](16-shared-room-layout.md) now wraps LiveRoom and all seven games. It replaces their separate layouts with one gray structural preview, a large table, compact spectators, ten mic slots and visible bottom chat. The source is Scripts/RoomWireframe.cs. Other app routes retain the earlier appearance. Current captures show this revision; some detailed table controls from the earlier preview are deferred during layout review.

The newer [reference-led list revision](19-reference-social-lists.md) refines Rooms, Messages and Requests using the supplied SUGO screenshots: compact white/lavender rows, conditional own-room entry, followed people, room tabs, notification states and a matching in-room message sheet. User-provided direction for these social layouts supersedes the earlier functional-reference-only restriction for this specific scope.

Latest home-only refinement: [games and activities](20-home-activities.md) removes My room from Home, uses softer compact game cards and adds daily-task and event entry cards. Owned-room access remains in Profile and Rooms; task objectives and event content are previews, without reward claims or scheduled events.

## Open and review

Use the existing Unity 6000.3.29f1 project `tooling/unity-smoke-test`. Open `Assets/JalsaFamily/Scenes/JalsaFamilyUI.unity`, then Play. Do not open a second project. The Jalsa Family menu provides Prepare UI scene and Run UI review captures.

Evidence: [capture gallery](ui-evidence/index.html), [native report](ui-evidence/unity-ui-review.json), [verification result](ui-evidence/verification-result.json). Captures use the native UI Toolkit panel renderer at twice the logical viewport resolution; they are not phone screenshots.

## Implemented preview

23 routes: Home, Rooms, Create Room, Live Room, Ronda, Hez Jouj, Quinza 15, Touti, Parchisi, international Draughts 10×10, Chess, Result, Friends, Shop, Profile, Settings, Ranking, Rewards, Game Setup, Messages, Conversation, Person Profile and Requests. All seven tables are included in one UI batch. The [social revision](18-private-chat-and-social-ui.md) replaces the crowded home and account-linking-only profile with wireframes and local relationship flows.

184 text keys support Darija Arabic, French and English. Arabic uses RTL layout and Unity Advanced Text Generator with the bundled OFL-licensed Noto Sans Arabic font. Mixed numeric counters are isolated from surrounding RTL text.

Local interactions include navigation and sheets, room-code format validation, language selection, room visibility and table entry choices, spectator/player previews, voice permission controls, card/square selection and suit/bid choices. Sample participants and results are explicitly marked. Account linking, chat, voice, coins, purchases, ads and rewards have no live service or transaction. No gameplay engine or AI is implemented.

The purple/gold appearance uses original code-drawn symbols and boards. Card faces remain schematic rather than a complete production Spanish 40-card asset set. Parchisi is explicitly a preliminary schematic; its authoritative path map still needs review.

## Source map

All paths below are under Assets/JalsaFamily.

| File | Purpose |
| --- | --- |
| Scripts/JalsaApp.cs | Routes, shared components and local interactions |
| Scripts/UiCopy.cs | Three-language copy |
| Scripts/UiArt.cs | Painter2D icons, card symbols and board previews |
| Scripts/SocialPreviewState.cs and SocialWireframe.cs | Session-only social fixtures, simpler home, profiles, rooms, relationships and private chat previews |
| Scripts/ReferenceSocialLists.cs | Reference-led room, conversation and notification lists with conditional own-room entry |
| UI/JalsaShell.uxml and UI/Jalsa.uss | UIDocument shell and styling |
| Fonts/ and Resources/JalsaArabic.asset | Licensed font and dynamic font asset |
| Editor/UiProjectSetup.cs | Scene, panel, text settings and editor view setup |
| Editor/UiSetupRequests.cs | Project-local request watcher, without sockets or services |
| Scripts/UiReviewCapture.cs | Editor-only native rendering and UI event checks |

Editor setup uses reflection for internal ATG and Game View configuration. Runtime UI does not depend on the Game View sizing helper. Unused default AI and Multiplayer Center packages were removed; no paid service or new SDK was activated.

## Research basis

Official version-matched documentation reviewed on 2026-11-29: [UI system comparison](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/ui-system-compare), [Advanced Text Generator](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-work-with-text/uie-advanced-text-generator/enable-and-use-atg), [language direction](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-work-with-text/language-direction). See [engineering research](14-engineering-research.md).

## Verification and limits

- PASS: source compilation against installed Unity API references, using `powershell -File tooling/check-ui-source.ps1`.
- PASS: native scene preparation and Play Mode captures in the existing editor.
- PASS: 64 captures: 23 Darija routes at logical 390×844; Home, Rooms, Live Room, Chess, Profile, Messages and Requests in French and English; Home, Live Room, Touti, Draughts, Profile, Rooms, Messages, Requests and Conversation also at logical 360×780 and 430×932. Nine extra captures show locked private chat, Following/Joined/Recents room tabs, Unread messages, no owned room, the in-room message sheet and Home daily-task/event sheets.
- Previous revision PASS: 31 local UI event/state checks. The latest Home revision adds two checks (33 expected), but its native review stalled before writing a new report. The current verifier correctly fails the old 31-check report against the new expectation. Do not treat previous full-run results as validation of this revision. This is not server authorization validation.
- Geometry checks cover horizontal button overflow and footer visibility. They do not prove every label or scrollable control is readable. Selected captures were visually inspected, including the seven game tables.
- NOT TESTED: Android/iPhone builds, real touch and device safe areas, device performance, accessibility, production animation, backend, auth/chat/audio, gameplay and transactions. French and English were captured on seven routes each.

Next task: combined UI review with the user, then refinement of identity, remaining states and production art. Gameplay/backend remain deferred.

Current floating-room revision: [reference analysis and minimization](25-room-reference-analysis-and-floating-card.md). Latest native review PASS:83 captures and55 checks;233 localized keys. The in-app card supports drag, position retention, tap restore and X leave, with a single local session and explicit room replacement. Full room ownership and membership survive leaving; real audio, OS background operation and physical touch remain untested/unconnected.

Current room utilities: [share, listener mute and music](24-room-utilities.md) are separate from owner identity settings, with host-only game switching between match previews. Latest native review PASS:74 captures and48 local checks,223 localized keys. Native sharing, phone music picking, playback and room broadcasting are explicitly deferred; mute checks verify local listener state only.

Latest room revision: [room identity and settings](23-room-identity-and-settings.md). Account room card precedes wallet; owner settings are inside the room, reachable from its picture or gear, with a visitor information sheet and follow heart. Latest run PASS:67 captures and42 local checks, including draft cancellation, blank-name rejection, field-display synchronization and owner/visitor editing boundaries.206 localized keys. All room metadata and cover changes remain session-only previews; native text input rendering/caret/selection needs production follow-up as documented.

Account revision: [account and daily tasks](22-account-and-tasks.md) uses the user-supplied Me/Tasks hierarchy. Current source has195 localized keys. Native coverage is now65 captures and35 checks, adding the account task sheet and account tool/task entry checks; the old31-check note above is historical. VIP is a labeled design preview; subscriptions, balances, account edits and rewards are not implemented.

Latest Home revision: [Parchisi-inspired hierarchy](21-home-parchisi-layout.md). Removes only Home Rooms/Practice buttons, retains Rooms navigation and game setup practice, places daily tasks in a small top button and events in a banner. Two added UI checks cover these requirements.
# Latest native style — V4, 2026-11-30

User-approved compact social direction is now loaded across all23 routes, including seven shared game tables. See [implementation](28-v4-ui-implementation.md) and [reusable transparent kit](ui-kit-v4/README.md).41 small textures,34 original icons, editable SVG sources and live localized text. Source, alpha/hash/enum coverage and native review PASS:83 captures,59 local event/state checks. Native capture report includes a V4 theme marker and verifies that its header texture loaded. These checks do not prove phone input, full contrast/accessibility, performance, export or real services. Historical sections below retain earlier milestones.

