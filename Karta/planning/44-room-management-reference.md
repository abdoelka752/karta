# Patch 03 — Room management and social reference (2026-12-01)

Prerequisite: Unity test candidate + Patch 02 lobby/guest mics + Patch 02 handoff docs. Extract at parent of Karta; replace only listed files. No deletion, no new SDK, no font file, no new Unity asset GUIDs, no changes to the rules package or garden/card artwork.

## User request and reference
User accepted the empty lobby and supplied 13 social-room reference screenshots: room details and members sheets, Keep/Exit, leaderboard, grouped settings with Kick&Block, dense mic avatars, chat composer, stickers, basic/management tool tabs and reward popup. User wants easy, clean UX, clearer Arabic typography, independent spectator/guest/player roles, forced mute/allow, lower guest, immediate removal, 24-hour kick and permanent ban with an owner-accessible list. These references establish layout direction, not authorization to copy photos, identity, coins or commercial features. Preserve accepted 9:16 table and ten guest slots, and existing start gating.

## Implemented local candidate
- Derived audience display includes P1 when unseated and filters game/guest occupants, absent participants and restricted participants. Self has a green border; owner status and seat role are separate. Existing game and voice roster transitions prevent simultaneous seating; moving to a table vacates guest voice. The prior local session model and one-room Keep/Exit remain.
- Occupied guest mic opens participant actions directly. Owner only, never self or computer: force mute/allow (red moderation badge; allowing does not switch on a microphone), lower guest to audience, remove/kick/ban with confirmation. Removal clears pending seat invitations and releases seats using the existing roster Leave policy; existing active-game computer-cover policy applies. Forced mute is a local flag only; no actual audio stream exists. No general-purpose admin role added in this slice.
- Room-scoped in-memory absent list and UTC expiry map: remove allows immediate simulated return; kick expires after 86400 seconds; permanent ban uses long.MaxValue; restrictions can be lifted. Exclusion also filters roster provisioning and invitation entry points. Return requires the explicit preview button (not a real user/network join). Restrictions and mute are not persisted across app resets; system clock is not trusted online. No server or authentication enforcement.
- Room picture opens details sheet; owner settings gear opens grouped settings menu; identity editor is retained behind the settings rows. Kick & ban list shows status/remaining time on opening or refresh and lift/preview return. Basic tools is default, with separate Management (owner only) and Interaction tabs. Existing share/music remain explicitly non-network previews; no new services added.
- Light bottom sheets, dark tool sheet, 15px management rows and larger room name/chat typography; existing Noto Sans Arabic/ATG retained. No new font family or actual mobile text rendering verification. Portrait table layout and Start gating unchanged. The supplied examples of stickers, leaderboard, room member ranking, events/rewards, PK and animated banners are design references only and are not implemented by this patch.

## Verification
PASS: static delimiter balance and direct L("key") existence checks for ten modified source/style files; 339 unique localization keys; ZIP integrity checked. This is not a C# parser, compiler, Unity or device test. Updated existing UI review routes and added checks for audience self, mute/allow, lower, kick/lift/return, permanent ban, immediate remove, expiry boundary. NOT RUN: all native review tests, C# compile, Arabic/RTL visual fit at 360/390/430, scrolling, real touch, live audio, Android export, backend/security. Unity editor absent in this execution environment. Historical PASS counts are not new evidence. The new menus/typography and moderation are unaccepted by user pending review.

## Exact changed paths
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/SocialPreviewState.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/RoomSeats.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/RoomAudience.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/RoomWireframe.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/TableLobbyUi.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/RoomIdentity.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/RoomTools.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/UiCopy.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/UI/Room/RoomSocial.uss`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/UiReviewCapture.cs`
- `AGENTS.md`
- `planning/STATUS.md`
- `planning/44-room-management-reference.md`

## Next
User tests the patch on current Unity version, especially the owner as spectator, direct guest actions, restriction list, guest return, compact screens, and Arabic typography. Collect screenshots/errors and record approval. For real users, implement authoritative server-side room membership/presence, authenticated moderation permissions, expiry/persistence and voice publisher control before claiming production behavior. Do not replace the existing art or table layout without user direction.
