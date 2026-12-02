# Painted icons and buttons in Unity

2026-11-30. The user's `next` advances the prepared artwork into the existing native UI. Deliverable: reuse the painted icons and blank button skins across current navigation, retain localized labels, layout and local preview behavior, and verify new renderer evidence.

## Implementation

[Runtime preparation script](artwork/painted-icons-v1/prepare_unity.py) verifies the cleaned source hashes, crops transparent outer canvas to alpha bounds plus2px and exports42 textures under `Assets/JalsaFamily/Resources/JalsaPainted`. [Manifest](artwork/painted-icons-v1/unity-manifest.json) records source/crop/output hashes. Cropping does not resize or recolor retained pixels; master, raw cuts and cleaned canvases are preserved.

`SymbolElement` loads the painted texture by its existing semantic name, maps Cup to Trophy, preserves source colors with white Image tint, and keeps RTL Back mirroring. The procedural fallback remains available but renderer verification rejects missing painted resources. Existing mic/audience geometry and hit targets stay unchanged; Home/account icons have a slightly larger visible graphic.

An additive `UI/Painted/JalsaPainted.uss` uses purple primary, cyan secondary, green accept and coral decline artwork. Disabled actions use the gray skin. USS9-slicing preserves the rounded ends; labels stay live and translated. Hover/press tint is a local UI state, not an award or action. Yellow reward art and Check/Close/Play are retained assets, not new product features. Existing V4 surfaces and original kit are preserved.

Texture import is scoped to the two UI asset folders. Painted textures keep native non-power-of-two dimensions, max256, bilinear filtering, alpha transparency, no mipmaps/readback and uncompressed import. This adds no SDK or runtime image processing.

## Research and acceptance

Official Unity6000.3 [background images](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-uss/properties/uib-styling-ui-backgrounds) and [USS properties](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-uss/properties/supported-properties), checked2026-11-30, document texture backgrounds, slicing and tint. Applied only to action buttons; cards, avatars and table art are not stretched button textures.

PASS:42 runtime derivatives preserve cropped RGBA and verified cleaned-source hashes; C# binds to installed Unity6000.3.29f1 references. [Import verification](artwork/painted-icons-v1/unity-import-verification.json) checks actual metadata including native NPOT dimensions and active platform settings. Initial import happened before the new editor assembly loaded, leaving default NPOT resizing and distorting some icons. A scoped setup migration reimports only misconfigured painted textures; final captures follow this correction.

PASS: fresh native report contains83 captures across23 routes, Darija plus French/English samples and360/390/430 logical widths, with59 local event/state checks. Capture marker: `Jalsa painted icons V1 on compact social UI`. Every captured symbol uses a painted resource and styled actions have their texture. [Renderer report](ui-evidence/verification-result.json) and [gallery](ui-evidence/index.html). Visual review covered Home, account, room, invitations at full size, all seven tables (Hez2 separately), room tools/exit and French account/English Home samples. Rounded buttons and live labels remain readable, no visible flattening after reimport. [Review contact sheet](ui-evidence/painted-integration-review.png). This reviews the integration, not a claim of final art approval or exact reference fidelity.

NOT TESTED: mobile device rendering/performance, export, touch usability, accessibility certification, audio, backend or real commerce. No scene/project duplication or systems integration.
