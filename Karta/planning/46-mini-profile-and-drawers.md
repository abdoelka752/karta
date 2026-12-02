# Patch 05 — Mini profile and gesture drawers (2026-12-01)

## User request / reference
User supplied a SUGO-like profile banner screenshot: pressing a person should open a compact bottom mini profile with centered avatar and name, a three-dot button physically at the upper left, and a separate management menu. The avatar itself opens the full account; remove the duplicate View Profile row and intermediary profile sheet. No close button in room drawers: tap outside or drag down, with light slide animation. Do not copy private photos, identities, or the reference's VIP/relationship artwork. No new font decision; Patch 04 layout feedback remains relevant and not yet formally accepted.

## Implementation
- Occupied game seats, occupied guest microphones, and audience avatars/list rows open `RoomParticipantSheet`. Empty game seats retain the seat picker; empty mics retain their join/request behavior. Mini profile uses a light lavender banner, centered 76 logical px existing neutral avatar in an 88px target, name, local sample ID, current room status and known relationship state. No invented level, currency, flags, gifts, or account photos. Unknown/fixture-only identities without an existing account have a disabled account target. P1 opens own Profile; known contacts open PersonProfile directly. The actual account route minimizes the local room through existing navigation.
- Physical upper-left More button opens `RoomParticipantActions`, a separate compact 48px-row drawer. Preserves existing local invitations, pending replies/cancellations, owner moderation and restriction confirmation; adds existing preview contact follow/unfollow, add/cancel/accept friend request, private chat route and owner room membership invitation. Existing private chat gate remains unchanged. Self guest/viewer transitions remain; game-seat leave and disconnect/reconnect demo actions move to this menu. No duplicate View Profile row. Reopening after invite/mute stays in the actions drawer so existing simulated replies remain accessible.
- Shared `Sheet` now uses a grip and no Close button on LiveRoom and game routes (including settings, tools and Keep/Exit). Unrelated non-room sheets keep their existing close control. Tap on the backdrop only dismisses, never a tap inside the sheet. Grip supports downward drag with pointer capture, threshold at min(80 logical px, 27% sheet height), snap-back on short/cancelled drag, 200ms ease-out entry and 160ms dismissal. Animation uses UI Toolkit translate and scheduled real-time interpolation; stale overlay callbacks are guarded, motion is paused on detach, and Ronda computer resumes only after actual close. Grip-only drag avoids conflict with list scrolling and chat input; physical room-minimize edge refuses gestures while any overlay exists. Management, tools, audience content-height budgets include grip. The generic non-room close flow is unchanged.
- Existing room board, state model, Ronda engine, card assets, main room artwork and font retained. No real account photos, live audio, delivery or backend added. The local fixture profile is intentionally a simple banner, not a copy of the elaborate reference art.

## Changed paths (relative to Karta/)
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/JalsaApp.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/FloatingRoom.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/RoomGlyph.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/RoomSeats.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/RoomAudience.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/RoomWireframe.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/RoomTools.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/UiCopy.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/UiReviewCapture.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/UI/Room/RoomSocial.uss`
- `AGENTS.md`, `planning/STATUS.md`, this note.

## Verification
PASS (static only): nine C# delimiter checks; generic stylesheet parsing; unique localization keys; complete glyph enum coverage; compared all ten code/style files against the delivered Patch 04 chain; unchanged SocialPreviewState, TableLobbyUi, RondaTable, RondaCardDrag, RoomIdentity, RoomSocialChrome, prior room CSS prefix, invitation reply and moderation confirmation logic; verified removal of duplicate profile row and direct account routes. ZIP contains changed/new files only and CRC check passed.

NOT RUN: Unity compiler, USS import, editor assertions, actual phone touch, animation timing, visual geometry, export, live backend/audio. Updated existing review captures for mini profiles in all three languages and short screens; added three action drawer captures and six interaction checks (mini-first/no close, short drag, downward dismissal, outside tap, avatar direct account, More menu with no duplicate). Updated regression paths to explicitly enter More; existing close tests use synthetic backdrop events for room drawers. These are unexecuted tests, not proof of runtime behavior or real touch. Existing unrelated historical test assumptions may still need review in Unity.

## Install / next
Requires Patch 04 and earlier patches. Extract ZIP at parent of Karta and replace files; no deletion or asset import needed beyond Unity's normal script/USS reload. Review P3 mic, P1 spectator, occupied game chair, full profile navigation, More options, outside vs inside tap, grip drag and ordinary list scrolling in Arabic/French/English; verify short displays and Ronda pause/resume. Send screenshots/errors; preserve previous board and guest mic behavior. Deliver only changed files with docs in every future patch.
