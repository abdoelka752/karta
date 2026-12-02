# Patch 09.11 — Reintroduce compact stat chips (2026-12-01)

User feedback on 09.10: removing the mini-profile chips entirely made the design worse and farther from the reference. The chips should stay, but without text labels. The requested direction is compact stat pills with icon + number only, while keeping the mini card organized and closer to the reference hierarchy.

Implemented:
- Restored a dedicated mini-profile stat row under the ID.
- Added five compact chips using icon + number only: relationships, gifts, achievements, level, and VIP.
- Used existing symbol icons instead of text-heavy chips.
- Tightened spacing around the ID, stat row, cards, and bottom action bar to reduce blank white space.
- Kept the spectator status removed from the visible card.

Files changed:
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/RoomSeats.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/UI/Room/RoomSocial.uss`
- `planning/STATUS.md`
- `planning/60-mini-profile-stat-chips-reintroduced.md`
- `AGENTS.md`

Verification:
- Source-level review only. Native Unity compile/render NOT RUN in this environment.
