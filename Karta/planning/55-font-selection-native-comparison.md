# Patch 09.5 — Arabic font selection and native comparison

2026-12-01. Requires 09.4. User reports typography still unacceptable. No new screenshot or per-label 09.4 diagnostic provided; do not claim that the renderer is broken or that the new choice is visually approved.

## Research
- Unity 6.3 ATG: https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-work-with-text/uie-advanced-text-generator/enable-and-use-atg — dynamic assets and root ATG; no custom glyph metrics.
- Noto official releases: https://notofonts.github.io/arabic/ — actual hinted static Noto Naskh Arabic UI Medium and Noto Sans Arabic UI Medium, unlike standard Naskh Regular previously installed by user.
- https://notofonts.github.io/noto-docs/website/use/ — UI variant for limited vertical space.
- https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-work-with-text/uie-font-asset/uie-font-asset — dynamic source glyph generation.

## Implementation
Old installer required exact names and blocked replacing an asset whose source differs. New menu **Jalsa Family > Fonts > Use selected font for Arabic UI** accepts a developer-selected imported Font and creates a GUID-keyed dynamic asset with original fallback. Writes Resources/JalsaArabicChoice.txt in user's project; old assets are preserved. **Use original Arabic font** explicitly restores original. **Compare in Game View** in Play Mode shows native same-panel Arabic samples at 16/20/24 with old, original, and selected font (deduplicated). Editor-only comparison. Explicit ATG on routed labels; retain Latin routing, original display titles and previous mini-profile dimensions. Existing class naskh-ui is retained for the selected Arabic typography sizing, even when a different family is chosen. Optional review check follows chosen asset.

## Test locally
1. Obtain licensed static hinted TTF and license directly from Noto. Prefer NotoNaskhArabicUI-Medium.ttf first; compare NotoSansArabicUI-Medium.ttf if needed. Do not rename standard font to UI. No font binaries distributed.
2. Import to Assets/JalsaFamily/Fonts; select the TTF in Project window; stop Play; choose the new menu. Enter Play; choose Compare in Game View from Home; inspect Arabic joins, weight, clipping and sizes at 390x844. Close comparison, inspect actual mini profile and chat. For a different candidate repeat selection. Original restore is available.
3. Check Console JALSA_FONT_CHOICE, JALSA_UI_FONTS and JALSA_FONT_RENDER; render proof is separate from source load. Native compile/render/device tests NOT RUN here (no Unity executable). No claimed fix of visual output until review. No changes to game, icons, room permissions, or backend.

Changed: Scripts/JalsaApp.cs, Scripts/UiReviewCapture.cs, Editor/UiProjectSetup.cs, AGENTS.md, planning/STATUS.md, planning/14-engineering-research.md, this note. Deliver only changed files.
