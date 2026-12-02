# Patch 10.2.2 — Premium microphone artwork
Date: 2026-12-01. Apply after 10.2.1; preserve local Input System settings.

## User request
Apply the approved purple/gold mic-settings concept to the real project, reusing the generated asset sheet. Keep the tested microphone settings > spectator picker flow, room logic, all other surfaces and the established Noto Naskh Arabic Regular font. This is an artwork integration, not a new rules patch.

## Implementation
- `Resources/JalsaMicArt`: 16 transparent PNG components and stable Unity TextureImporter metadata, cut from the supplied asset sheet. Removed fixed Arabic strings and sample level numerals from runtime skins by reconstructing the underlying gradient. Retained crest, waves, handle, gold separators, ribbon, switches, avatar ring, eye and mic-plus symbols, rounded row/card and chip backgrounds. Master sheet, mockup, crop coordinates and checksums are preserved under `planning/artwork/mic-settings-v2/`. The combined reference is interpreted as two consistent drawers because the user previously explicitly requested the Invite action open a separate picker.
- `RoomWireframe.cs`: uses Resources.Load<Texture2D> and StyleBackground for individual components. Text remains native localized UI, existing data determines name/ID/level/VIP; no reference portrait or made-up level data. Decorative elements ignore pointer events. Existing native Buttons, IDs, sheet gesture and all permission/seat callbacks retained. The invite button becomes an unskinned disabled state after send.
- `RoomSocial.uss`: mic-only lavender/gold gradients, card shadows, crest, wave decorations, switches, gold rings, dynamic chips, ribbon and portrait-safe scroll. 9-slicing preserves the rounded border instead of stretching corners. Native 44px targets, RTL mirroring, and long-name ellipsis remain.
- `UiReviewCapture.cs`: updated existing mic capture checks to expect the new texture backgrounds rather than the plain 10.2.1 button; existing permission and competitive invitation checks remain.

## Research
Unity 6.3 UI Toolkit background images and nine-slice: https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-uss/properties/uib-styling-ui-backgrounds . Supported USS properties: https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-uss/properties/supported-properties . Reused project native texture and drawer patterns, no new dependencies.

## Verification and limits
Static checks: PNG RGBA, unique texture GUIDs, asset hashes, resource references, balanced source/USS braces, retained invite and permission guards, ZIP path delta. Crop visual review performed against the master; gradient cleanup is a reconstruction, not a pixel-identical source-layer export. Unity compilation, import, native captures, phone rendering, keyboard and runtime behavior NOT RUN in this environment. No real photo/voice/network integration. Test empty mic > settings > lock/unlock > invite list > send twice > back; check 360x640, 390x844, 430-wide and AR/FR/EN, long names, disabled state, clip/scroll, Console. Keep neutral existing avatars until real account data is connected.
