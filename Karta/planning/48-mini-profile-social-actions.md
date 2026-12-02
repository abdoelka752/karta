# Patch 07 — Mini profile quick actions and mutual follows

Date: 2026-12-01. User accepted Patch 06 visual direction and requested Follow, private message and invite to game in one compact row under the achievement/gift/relationship tiles; no separate add-friend action. Three dots retain room management.

## Implementation
- `RoomSeats.cs`: three equal-width quick actions on other users' mini cards, existing avatar/banner/gesture unchanged. Follow refreshes the same card; message opens existing conversation (one-way still shows locked composer); game invite uses existing valid free chair, permissions and invitation/consent flow. Pending reply/cancel remains in More for local testing. Self has no quick actions; unknown local fixtures cannot follow/message. Mic/member invitations and moderation remain in More.
- `RoomSocial.uss`: compact 48px buttons, original line icons, one accent follow action, RTL row reversal; no new artwork or font.
- `SocialPreviewState.cs`: friendship is derived from both follow flags, no separate request state. P5 becomes mutual (previous accepted-friend fixture); P6 becomes unrelated (previous incoming-request fixture). Private chat still requires mutual follows and no block.
- `SocialWireframe.cs`, `ReferenceSocialLists.cs`, `UiCopy.cs`: remove old friend-request UI and notification; friends/following/followers lists use the existing follow flags, translated in Darija/French/English. Account counts and message filter already consume Friend property. No change to room membership invitations or rules engine.
- `UiReviewCapture.cs`: update invite paths, compact row geometry and mutual-follow/list/DM assertions.

## Verification and limitations
Static source consistency and ZIP checks only. Unity compilation, screenshots, native UI tests, and touch are NOT RUN (editor unavailable). Local session preview only: no durable social graph, real delivery, account server, voice or paid service. Test P4 follow back, P3 one-way follow, own card, 360px and short layouts, More moderation, legal/illegal game invitations and back navigation. Deliver only changed/new files.
