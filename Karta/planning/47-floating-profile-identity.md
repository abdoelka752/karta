# Patch 06 — floating mini profile identity (2026-12-01)

## Request / evidence
User screenshot of Patch 05 shows avatar inside lavender banner rather than straddling visible top edge. User wants centered half-in/half-out portrait, meaningful profile information and illustrated Level/VIP and related identity details closer to supplied SUGO reference. Keep compact UI, left More, avatar-to-account navigation, no Close button, backdrop dismissal and swipe/animation.

## Implementation
- Transparent top reserve in the animated sheet, not negative overflow; white rounded surface starts 68 UI px from top, avatar 88 px starts after 24 px grip so its center coincides with surface top. The full avatar is within sheet hit bounds. More remains physically left. Existing lavender banner has been moved into the visible surface, not above the portrait. Surface itself picks taps so tapping within it doesn't dismiss; transparent wrapper ignores empty space. Grip remains an explicit drag region. Existing gesture implementation unchanged.
- Identity: display name (fallback to existing fixture ID or localized self), ID, room role, actual local relation state if known, compact Level and VIP pills, bio, three illustrated informational tiles (achievements, gifts, relationships). Reuse existing painted Level/Crown/Trophy/Heart icons and original Gift glyph; no borrowed reference photos or fabricated user identity. Neutral avatar stays until real photo integration.
- `PreviewProfileDetails` presentation snapshot with nullable numbers and optional display name/bio; only self level 4 is populated, matching the existing explicitly sampled account level. Missing data uses em dash or localized unavailable bio. No VIP entitlement, gift value, friendship count, achievement or economic mutation inferred. Tiles are intentionally informational, not links to nonexistent subsystems. No network, storage, commerce, paid assets or new SDK.
- Three locale copies; no font change. Compact 28px badge / 74px tile. Existing profile actions and table/guest roster logic unchanged.

## Changed paths (relative to Karta)
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/RoomSeats.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/SocialPreviewState.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/UiCopy.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/UiReviewCapture.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/UI/Room/RoomSocial.uss`
- `AGENTS.md`, `planning/STATUS.md`, `planning/47-floating-profile-identity.md`.

## Verification and handoff
Editor capture assertions extended for actual visible surface overlap, full avatar center, tile containment, and explicit unavailable values in remote and self cases. Existing gesture/More/profile tests remain. Static checks and ZIP integrity only; Unity compilation, rendered layout, touch, gestures, performance and Android export NOT RUN here (editor unavailable). User should review the new mini profile at 360px/short portrait, tap both halves of the avatar, test More and tap outside. Apply on Patch 05, no deletions. Future real profile provider should populate validated public values and photo/frame assets; VIP, level/XP progression, gifts, achievements and relationship visibility remain separate pending systems. Do not implement these merely from the display mockup.
