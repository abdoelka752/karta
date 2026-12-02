# Home lounge V2 artwork

2026-11-30. User-directed refinement of Home V1: keep the existing logo, replace adventure scenery with an indoor social sitting place, simplify seven discovery banners and create three selectable event concepts. New transparent ad-preview icon matches the existing Tasks icon.

All12 assets generated separately with built-in image_gen, using the actual retained [Reference V2 icon sheet](../reference-icons-v2/icons-buttons-review.png) as material/contour/palette reference. Exact prompts in `prompts/`, untouched PNGs in `masters/`, original/runtime hashes and output dimensions in [manifest.json](manifest.json). [Asset review](asset-review.png). The logo remains the original V1 master and runtime resource.

`prepare_unity.py` exports proportional bounded derivatives to `Resources/JalsaHomeV2`; only the ad icon is cropped to its alpha bounds. No artwork is painted or reconstructed by the export script. Background maximum1024px, banners512px, event art768px, ad128px. Raw RGBA bytes are a storage estimate, not measured runtime/device memory. Previous masters and runtime assets remain preserved.

Event illustrations contain no titles: licensed Baloo Bhaijaan2 static Bold700, native outline and shadow integrate translated headings at runtime. Official original variable and static fonts, license and hashes are retained. Concepts are Card night, Parchisi challenge and Friends together; they are local previews without event registration, deadlines or rewards. Card/board art is illustrative discovery art, not production card faces, authoritative rules or playable positions. The stylized Parchisi art has exactly two dice.

Acceptance: logo retained; center Home56px and remaining tab icons42px without individual square backgrounds; icon-only header controls; three selectable concepts; all seven game routes; native multilingual/multi-size inspection. Actual verification is recorded in the [delivery note](../../32-home-lounge-refinement.md).
