# Patch 09 — optional UI typography (2026-12-01)

Prerequisite: Patch 08. User rejected the actual mini-card typography, icons and spacing; preferred Noto Naskh Arabic UI after comparing alternatives. Exact SUGO font is unknown. This bounded patch changes typography selection only; the icon and spacing redesign remains pending.

## Installation
1. Extract this patch above the Karta folder. Stop Unity Play Mode.
2. From https://notofonts.github.io/arabic/ obtain the **Noto Naskh Arabic UI** static Regular TTF (not Noto Sans or non-UI Naskh). Place it in `tooling/unity-smoke-test/Assets/JalsaFamily/Fonts/NotoNaskhArabicUI-Regular.ttf` together with its license under a unique filename. Do not overwrite original fonts/licenses.
3. Optional: obtain static Roboto Regular from https://fonts.google.com/specimen/Roboto and place as `Roboto-Regular.ttf` in the same folder with its own license. If unavailable, skip; existing font remains the French/English choice.
4. In Unity use `Jalsa Family > Install selected UI fonts`, then enter Play Mode. This generates new dynamic TextCore assets `JalsaNaskhUI` and optionally `JalsaRobotoUI`; no original font asset is deleted. To revert, move the generated new font assets out of Resources (and retain their metadata if restoring later), then restart Play Mode. Existing Home display heading remains unchanged.

## Implementation / files
- `tooling/unity-smoke-test/Assets/JalsaFamily/Editor/UiProjectSetup.cs`: explicit local font asset installation, original asset as fallback; no reciprocal cycle.
- `.../Scripts/JalsaApp.cs`: select font by language, fall back to original when unavailable.
- `.../Scripts/RoomIdentity.cs`: same font selection for room text fields and preview display.
- `AGENTS.md`, `planning/STATUS.md`, this note: continuity.

## Evidence and limits
- Official Noto family documentation https://notofonts.github.io/arabic/ and Google Fonts metadata https://github.com/google/fonts/blob/main/ofl/notonaskharabicui/METADATA.pb confirm Arabic UI family and OFL, including Moroccan Arabic. Roboto family metadata: https://github.com/google/fonts/blob/main/ofl/roboto/METADATA.pb. Unity fallback documentation: https://docs.unity3d.com/cn/6000.0/Manual/best-practice-guides/ui-toolkit-for-advanced-unity-developers/text.html (related Unity 6 documentation; actual 6.3 behavior not run).
- Static source diff and archive integrity checked only. No font binaries bundled. No Unity Editor available here; compile, generated asset rendering, Arabic shaping, French accents and device checks NOT RUN. No changes to gameplay, drawer layout, actions, icons or paid services.
- Acceptance: compare original/new on Arabic/French/English mini profile, chat, settings, mixed names and ID, 360/390/430 portrait widths; check clipped glyphs, fallback, bold and input/caret. Arabic in French UI may use the old Arabic fallback. This is not universal script coverage. Next: review real screenshots, then revise spacing/icon system only on user instruction.
