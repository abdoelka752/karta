# Home generated art V1

2026-11-30. Generated separately with built-in image_gen and applied to the existing Unity project. [Manifest](manifest.json), [asset contact sheet](asset-review.png), [implementation and limits](../../31-home-generated-art.md).

Each registry entry points to its untouched master in `masters/`, exact prompt in `prompts/`, runtime output and SHA256 values. Generation references: [actual supplied Interface board](../../references/rush-royale/04-interface.jpg) and [Reference V2 icon sheet](../reference-icons-v2/icons-buttons-review.png). These references establish art direction; they are not shipped reference-game artwork.

Assets: background, transparent Arabic wordmark, generic event illustration, Ronda, Hez2, Quinza, Touti, Parchisi, international draughts and chess. Name labels are live localized Unity text composed over game art. No generated player identity, real event details or financial balance appears.

`prepare_unity.py` preserves masters, proportionally downsamples for native UI, crops logo transparent outer margins and emits a runtime manifest. Raster resizing is offline asset preparation. Retain prompts/masters for future changes rather than editing screen captures. Illustration details do not certify rules, exact board grids or playable card faces.
