# 43 — Patch 02: lobby and guest microphones — user review / handoff

Date: 2026-12-01. Project: Jalsa Family / جلسة فاميلي (Karta). Unity 6000.3.29f1. Canonical project: `tooling/unity-smoke-test`. Continue the existing project, not a fresh one.

## User decisions
- Start must be hidden until a game is selected and a legal number of players is seated. Empty lobby must not show a disabled Start button.
- Restore the guest microphone positions from the existing room structure, separately from game chairs.
- Send only changed/new files, as an extract-and-replace ZIP with the original `Karta/` paths. No full-project delivery unless requested.
- Document every modification, fix, verification, decision and outstanding issue in the repository so Codex or another developer can resume. Include updated documentation with every patch. Preserve accepted features.

## Implementation already delivered
Prerequisite: `Karta-Unity-test-candidate.zip`, then `Karta-patch-02-lobby-guest-mics.zip`. The candidate's responsive changes and audit are documented in 41/42. Patch 02 changed these paths:

| Path (relative to `tooling/unity-smoke-test/Assets/JalsaFamily/` unless noted) | Change |
| --- | --- |
| `Scripts/TableLobbyUi.cs` | `canStart` requires selected game, owner P1, inactive match and legal occupied count from `GameModeCatalog.Modes`. Sets display None/Flex and collapses hidden action area. |
| `Scripts/RoomWireframe.cs` | Calls `BuildGuestMicrophones()` before audience/chat; reserves room height for guest strip. |
| `Scripts/RoomAudience.cs` | Adds `BuildGuestMicrophones()`: ten guest mic controls use existing `MicSeats` and `TapRoomMic`; independent of game seats; normal 2x5 grid, short viewport horizontal scrolling. |
| `UI/Room/RoomSocial.uss` | Styles 44px mic hit areas, 88px normal strip / 44px compact strip, reduced minimum chat heights and hidden-start layout. |
| `Scripts/UiReviewCapture.cs` | Updates native review checks for hidden Start, legal counts, ten mic controls, room geometry, guest join/leave independence. |
| `planning/STATUS.md` (project root relative) | Records patch and untested status. |

Existing artwork, local game rules, consent and ownership flows are retained. No real voice/network service was introduced.

## Verification / acceptance
- User supplied a screenshot after applying Patch 02 and said the result is good. Screenshot shows four empty corner game chairs, seven game tiles, count 0/4, no Start button, ten guest mic controls arranged 2x5 beneath the table (two occupied with mute badges), audience and chat below.
- Visual review of the empty lobby: USER ACCEPTED for the screenshot shown.
- Legal-count transitions, invalid-count hiding, permissions, mic joining/leaving, compact scroll, all language/viewport cases: NOT independently verified in Unity after Patch 02. Updated tests are source only; fresh native run needed. No claim of verified device performance or actual voice.
- Unity is unavailable in the assistant environment; no fresh compilation or APK. Prior evidence is historical and audit 41 records inconsistencies. Ronda 2/4 local engine, other engines/previews and online services remain as previously documented.

## This documentation-only delivery
`AGENTS.md`, `planning/STATUS.md`, `planning/43-lobby-guest-mics-handoff.md`. No C# or UI changes. Apply after Patch 02. Read AGENTS and STATUS first when resuming. Next task: wait for the user's next explicit modification request; do not reimplement Patch 02 or change unrelated screens. Keep a dated change note and update STATUS in each subsequent patch, including unresolved/failed work and precise verification status.
