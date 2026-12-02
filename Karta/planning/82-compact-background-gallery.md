# Patch 10.4.4 — compact background picker (2026-12-01)

Apply over 10.4.3. User explicitly corrected the artwork scope: do not generate new scenes now. Preserve the original garden; replace the five previous temporary illustrations at their existing resource paths with plain solid-color placeholder textures, same portrait ratio (432×960, near original 841×1870). Existing GUIDs/meta unchanged. Final art can replace these files later. No generated scene sheet included.

- Background uses the same RoomTool circle/label component as music and listening mute. Three equal tiles for Owner/Super Admin, two for other roles; retain existing Admin-only restrictions row. No new entry points.
- Gallery: two rows of three, independent bounded vertical scroll, no name or description labels, no level header, contain sizing, no cropping/stretching, check/lock icons only. Tooltips retain localized state/required level where supported. Fixed 218-unit preview card budget avoids geometry-driven sizing loops. On other screen widths contain may leave small blank margins rather than crop.
- Same background IDs, initial garden, level thresholds 1–6, permission and selection logic, in-place update, per-room session-only storage. No new progression system. No portal, profile, voice, Android, or Input changes.
- Update editor review to check three tool tiles and six image-only cards; existing unlock/reentry tests retained. Static checks only; Unity and Android compilation, layout, interaction tests NOT RUN.

Reference: https://docs.unity3d.com/ScriptReference/UIElements.BackgroundSizeType.html (Contain).
