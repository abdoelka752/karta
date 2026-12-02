# Patch 08 — approved social design (2026-12-01)

User approved the generated composite design board and explicitly requested implementation. Prerequisite: Patch 07. Preserve floating avatar, gestures, game invitation and mutual follow/chat gates. Reference: approved generated board in `planning/artwork/room-v1/approved-social-design.png` (concept only; sample ranks/counts are not data). No copy of reference user photos.

Implemented in source: light mini profile with original decorative gold/blue frame (default art, not a VIP entitlement), tighter title/badges, compact illustrated cards, horizontal icon+label action strip; room details now has header gear for owner, cover/name/ID/level placeholder, achievements illustration with unavailable data, actual spectator count/avatars and working viewer list, bio and share action. Settings grouped into cover, identity/privacy, guest microphones, restrictions and ID. Kept original Noto Sans Arabic SDF shared by AR/FR/EN; actual SUGO font cannot be identified from supplied screenshots. No new font or SDK. No fake room membership or earned achievements; decorative symbols are illustrative. Room membership, gifts, VIP, achievements and actual audio/network remain deferred. No alteration of game, roster or moderation logic.

Verification: source/package integrity and localized key checks only. Unity 6000.3.29f1 unavailable in current execution environment; compile, layout, animation, Android/device and online tests NOT RUN. Existing screenshot checks extended for frame and horizontal buttons. Next: user verifies mini profile on compact portrait, settings and room details in all languages; verify avatar hit area, outside tap/swipe and no clipping, then tune art as needed.

## Changed/new paths
- `planning/artwork/room-v1/profile-frame-neutral.svg`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Resources/JalsaRoomV1/profile-frame-neutral.png`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Resources/JalsaRoomV1/profile-frame-neutral.png.meta`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/RoomSeats.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/RoomIdentity.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/UiCopy.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/UI/Room/RoomSocial.uss`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/UiReviewCapture.cs`
- `planning/49-approved-social-design.md`
- `planning/artwork/room-v1/approved-social-design.png`
- `planning/STATUS.md`
- `AGENTS.md`
