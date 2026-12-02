# Patch 10.0.1 — PointerType compile fix (2026-12-01)

User screenshot of Patch 10.0 reports CS0104 at RoomSeats.cs(161,35), ambiguity between UnityEngine.UIElements.PointerType and UnityEngine.PointerType. The additional Play Mode message follows from compilation failure. This is a regression in the mouse-drag handler, not a font or artwork problem.

Fix: qualify `UnityEngine.UIElements.PointerType.mouse` in `ConfigureMiniProfileCarousel`. This is the UI Toolkit pointer type string constant, not the IMGUI enum. No other runtime source, art, styles, fonts, behavior, data or project settings changed. Preserve the 10.0 consolidated layout and input work.

Official Unity 6000.3 references checked 2026-12-01:
- https://docs.unity.com/ja-jp/engine/6000.3/script-reference/unityengine/uielements/pointertype — UI Toolkit pointer type constants, including mouse.
- https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/uielements/ipointerevent — UI Toolkit pointer events expose pointerType.
- https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/event/pointertype — distinct IMGUI PointerType.

Verification: delivered 10.0 source matches the working source before edit; exact single replacement; searched RoomSeats and sibling scripts for PointerType, no remaining unqualified usages found. Reviewed the previous TextAsset/TextElement ambiguity and Color32 conversion patterns in RoomSeats. These static checks are not compilation. Native Unity compile/render/touch NOT RUN; Unity not available here. Next: apply over 10.0, compile, verify native mouse drag, wheel, touch and RTL initial position; review mini profile as planned in 61. Deliver only changed files; no deletion or reimport of fonts needed.
