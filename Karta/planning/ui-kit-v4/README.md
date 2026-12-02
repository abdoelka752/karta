# Jalsa Family — approved V4 reusable UI kit

User approved the [V4 visual direction](../ui-concepts/jalsa-ui-style-v4.png) and requested reusable transparent components applied inside Unity. The concept is a direction, not an exact baked screenshot; real localized text and current product decisions remain authoritative.

- [Asset gallery](index.html):34 icon PNGs plus7 surface textures,41 total; [manifest](manifest.json) includes sizes and SHA-256.
- Editable original SVG icons and button shapes are in `source/`; palette is `source/tokens.json`.
- Runtime PNGs: `tooling/unity-smoke-test/Assets/JalsaFamily/Resources/JalsaV4/Icons` and `Surfaces` from the workspace root. Icon PNGs are white on real alpha, tinted per context in Unity; SVG source previews are indigo. No checkerboard is baked in.
- Runtime shared style: `Assets/JalsaFamily/UI/V4/JalsaV4.uss`. The existing shell loads it after the structural stylesheet. Buttons, cards, focus/disabled states and all localized labels remain native UI Toolkit controls; the kit is not one large image per screen.
- Rebuild with `python tooling/build-v4-ui-kit.py`; verify with `python planning/tools/verify_v4_kit.py`. Pillow already installed; no new dependency or paid service.
- Icons are original code-native geometric drawings with editable source and deterministic export. They extend the established icon system. No new generative bitmap pass was needed, and no other app's assets were extracted. Generated V4 remains a visual reference only.
- All icon cutouts and rounded button surfaces contain transparent pixels. The header surface intentionally fills its rectangle; canvas accents are translucent and mostly transparent. Small surfaces are optional source components; current button geometry uses native USS for clean resizing and state changes. Icons and header/canvas textures are actually consumed by Unity.
- Importer scope is limited to this folder: no mipmaps, clamp, alpha handling, uncompressed textures, icons capped128. No phone performance claim follows from those settings.

Local UI preview only. No new users, followers, online status, purchases, reward delivery, voice, persistence or server authority is activated by the style.
