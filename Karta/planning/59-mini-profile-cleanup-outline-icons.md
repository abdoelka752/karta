# Patch 09.10 — Mini-profile cleanup + outline icons (2026-12-01)

User review of 09.9: the mini profile is closer, but still differs from the reference. Required cleanup: remove the visible spectator status line, remove Level/VIP chips, tighten the achievement/gift/relationship cards, and replace decorative action icons with cleaner outline-only icons similar to Lucide.

Implemented:
- Removed the visible `room-mini-status` row from the participant mini profile.
- Stopped creating the Level/VIP badge row in the participant mini profile.
- Kept the ID under the display name and tightened vertical spacing.
- Restyled the three gradient stat cards so they sit closer together with smaller spacing and a cleaner copy block.
- Replaced the three lower action icons with outline-only `RoomGlyph` icons (follow/plus, chat, cards) instead of the decorative painted mini assets.
- Replaced stat-card icons with simple outline glyphs inside translucent icon shells for a lighter visual weight.

Files changed:
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/RoomSeats.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/UI/Room/RoomSocial.uss`
- `planning/STATUS.md`
- `planning/59-mini-profile-cleanup-outline-icons.md`
- `AGENTS.md`

Verification:
- Source-level review only. Native Unity compile/render NOT RUN in this environment.
