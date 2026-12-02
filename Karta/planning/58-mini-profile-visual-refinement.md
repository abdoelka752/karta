# Patch 09.8 — Mini-profile visual refinement (2026-12-01)

User review of Patch 09.7: font size and RTL direction are acceptable, but the floating mini profile card still looks off compared with the approved social reference. Specific complaints: the chips/badges, stat cards and icons feel inconsistent with the rest of the app, and the gray strip at the bottom should be removed so the lower section keeps the same clean color.

Implemented scope:
- Keep Patch 09.7 typography and direction changes. No new font import, no gameplay, no room permissions, no moderation logic and no backend/audio changes.
- Restyle only the mini-profile sheet in `RoomSocial.uss`: lighter lavender banner, cleaner white surface, tighter name/status colors, softer Level/VIP chips, richer colored stat cards, icon bubbles for the three bottom actions, and hidden preview footer strip.
- Preserve existing structure and data gates: Level/VIP/achievement/gift/relationship values still come from the existing nullable preview state and remain `—` when unavailable. No fake entitlement or invented counts were introduced.
- Align icon language more closely with the approved app kit by reusing the existing painted `UiSymbol` family for the three stat tiles and the three social actions instead of mixing in the rougher room-only line icons.
- Keep RTL-safe ordering from the previous patch. IDs and numeric stat values remain explicit LTR.

Files changed:
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/RoomSeats.cs`
- `tooling/unity-smoke-test/Assets/JalsaFamily/UI/Room/RoomSocial.uss`
- `planning/14-engineering-research.md`
- `planning/STATUS.md`
- `planning/58-mini-profile-visual-refinement.md`
- `AGENTS.md`

Verification:
- Source review only.
- ZIP packaging integrity to be checked before delivery.
- Native Unity compile/render, visual capture, Android device review and touch testing: NOT RUN in this environment.

Manual acceptance to run in Unity/device later:
1. Open the room and tap a participant (example P6/P3).
2. Confirm the mini card no longer shows the gray preview strip at the bottom.
3. Confirm Level/VIP chips look compact and colored, the three stat cards look like app cards, and the three lower actions read clearly in RTL.
4. Confirm ID/value runs still display LTR and no row flips back to the wrong side in Arabic.
5. Compare P1/self and non-self cards at 360/390/430 widths.

Research-first note: see `planning/14-engineering-research.md` for the official Unity UI Toolkit styling and direction references used before making this change.
