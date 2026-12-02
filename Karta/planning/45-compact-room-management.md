# Patch 04 — Compact room management UI (2026-12-01)

## User feedback and scope
The user tested Patch 03 and sent two screenshots of participant actions. Functions are acceptable in the shown flow, but the visual density, margins, inconsistent controls, and spacing are not accepted. The bottom sheet had tall isolated white tiles, an oversized participant card, misaligned Arabic text, painted cyan invite/profile buttons, and required scrolling to find the remaining actions. Use the previously supplied SUGO reference screenshots for clean grouped lists, subtle separators, clear hierarchy, compact identity, and line-icon tools, not copied artwork. No request to change game behavior. Do not treat user screenshots as a full feature test.

## Implementation decisions
- Participant identity: 44 logical px neutral avatar, compact name/status stack; RTL mirrors avatar and alignment. Group social actions (invite game/mic, profile, pending reply/cancel) above the moderation group, with 48 logical px tap rows, simple original line icons and subtle separators; direct actions have no chevron. Destructive actions are red; disabled invites are muted. Keep the previous IDs, callbacks, confirmation and permission checks. Shorten the simulated-invitation note, retain local-preview disclosure. Header is centered with a 44px close target, mirrored in Darija.
- Shared management sheets measure natural content via the scroll content container's geometry and cap at 88% of the room; only the body scrolls when required. Content measurements reserve 68 logical px for header/padding, 112 for tools tabs, 92 for audience count. These are design values, not measured Unity outputs.
- Room details and settings use grouped rows; audience list uses the same compact scroll; tools use four-column original white line icons and underline tabs in the existing dark panel. Confirmation uses a simple red pill, not painted game art. Keep painted buttons in gameplay and unrelated screens. Keep existing Noto Sans Arabic font asset; typography scale/alignment changed only, no font replacement.
- Existing board, corner seats, ten guest mic controls, roster/state model, rules and artwork unchanged. No backend/audio/SDK/service changes. Identity editing form, other sheets and Home are outside this revision.

## Changed paths (relative to Karta/)
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/RoomSeats.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/RoomGlyph.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/RoomIdentity.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/RoomTools.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/RoomAudience.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/UiCopy.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/UiReviewCapture.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/UI/Room/RoomSocial.uss`
- `AGENTS.md`, `planning/STATUS.md`, this note.

## Verification
PASS (static only): seven changed C# files balanced delimiters; generic CSS parser found no structural/declaration errors; localized keys unique; room glyph enum cases/references complete; prior action IDs preserved; invitation/reply paths and the Patch 03 social state, room wireframe, table lobby files unchanged; the previous lobby/board/guest CSS prefix unchanged. ZIP validated and only changed/new paths delivered.

NOT TESTED: Unity C# compilation, USS import, actual runtime geometry, screen captures, actual Android touch/IME, backend/audio. Unity Editor unavailable in this environment. Added 11 editor review frames for participant actions (Darija/French/English at 360/390/430, Darija 360x640, own identity 360x780); checks expect 8 standard guest actions, 2 self actions, 48px rows, no painted texture, no row overlap, all default actions in the viewport on normal portraits, and a small self sheet. These are unrun assertions, not pass claims; inspect actual scroll height and text fit in Unity. Previous moderation checks retained.

## Install / next
Apply after Patch 03 (including Patch 02 prerequisites). Extract at parent of `Karta`, replace files. No deletions. Open room, tap second occupied guest mic (P3), compare against the supplied screenshots. Check all eight actions, RTL and disabled state, short-display scrolling, settings, tools and self sheet. Send user visual feedback; don't claim visual acceptance until confirmed. Keep documenting every change and deliver changed files only.
