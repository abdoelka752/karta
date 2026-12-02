# Patch 10.1 — Input System migration candidate (2026-12-01)

## Scope and decision
User screenshot of 10.0.1 shows the Home portal in Game view and Console 0 errors / 1 warning: legacy Input Manager is deprecated. It does not show a running Play Mode session. User requests setup and use of the Input System package while preserving the latest accepted portal/UI. Treat 10.0.1 as the visual and functional baseline, not as a completed input test. No redesign, engine/editor upgrade, SDK, gameplay, permissions, localization, fonts or art changes.

## Source audit
- Actual uploaded archive: Karta-Unity-test-candidate.rar; Unity project `tooling/unity-smoke-test`, editor 6000.3.29f1, scene `Assets/JalsaFamily/Scenes/JalsaFamilyUI.unity`.
- Packages/manifest.json has no Input System dependency, ProjectSettings.asset contains `activeInputHandler: 0`.
- Inspected 41 C# files in the extracted project and rules/tests: no direct `UnityEngine.Input`, `Input.*`, legacy StandaloneInputModule, EventSystem override, or OnMouse callback found by static search. The scene contains UIDocument, JalsaApp, UiReviewCapture and background camera, no explicit EventSystem.
- RoomSeats mini-profile uses UI Toolkit pointer events, wheel, native ScrollView touch and qualified PointerType.mouse; RondaCardDrag, HomeLounge, FloatingRoom and JalsaApp use UI Toolkit pointer/cancel/capture callbacks. KeyCode.Return in UI Toolkit KeyDownEvent and synthetic capture test is not a legacy Input polling call. Preserve all these implementations.

## Changes
- Add direct pinned `com.unity.inputsystem: 1.20.1` to Packages/manifest.json (released for Unity 6000.3 per official docs checked 2026-12-01).
- Change only `activeInputHandler: 0` to `activeInputHandler: 1` (Input System Package (New), not Both) in ProjectSettings.asset.
- UI Toolkit's default event system processes input directly. No new PlayerInput, EventSystem, InputSystemUIInputModule, touch polling, or custom input action callbacks are required for existing UI-only interactions. No custom Input Actions asset is shipped; use Unity's default project-wide UI actions if needed and retain all required UI bindings.
- Preserve InputManager.asset and all builtin modules for rollback/compatibility; do not delete. Preserve original packages-lock.json until UPM resolves the graph; do not fabricate a lock entry. Package binaries are fetched from Unity Registry by the editor, not included in ZIP.

## Apply and finish setup locally
1. Close Unity; back up the current Karta project (including any local work). Extract this ZIP over the parent of Karta, preserving paths; if local files were edited after the archive, merge the two configuration changes instead of overwriting local changes.
2. Reopen the existing `Karta/tooling/unity-smoke-test` project with Unity 6000.3.29f1, internet enabled. Let Package Manager resolve dependencies and compile; accept restart if requested. Verify Window > Package Manager > In Project shows Input System 1.20.1.
3. Edit > Project Settings > Player > Other Settings > Configuration > Active Input Handling: Input System Package (New). If not set, choose it and restart. Do not use Both as final configuration.
4. Edit > Project Settings > Input System Package: inspect Project-wide Actions. If not assigned, use the built-in Create and Assign Default Actions option and save the generated asset (suggest `Assets/JalsaFamily/Input/JalsaInputActions.inputactions`). Keep the UI action map and its default Point, Click, ScrollWheel, Move/Navigate, Submit and Cancel bindings. Do not add a PlayerInput component or second event system. Save the generated action asset, .meta, Unity-generated settings/config references and lock file in the project for future handoff. If the project-wide UI works with the built-in defaults, no additional gameplay action map is needed for this patch.
5. Clear Console and enter Play Mode. Test Home navigation, banner tap/swipe, room entry and mini-profile avatar and five-chip carousel (mouse drag, wheel and touch), drawers, Ronda card tap/drag/drop/cancel, chat typing and keyboard Enter, floating room restore, AR/FR/EN and RTL. Confirm no Input Manager warning or input-related errors after restart; unrelated warnings should be recorded rather than hidden. On Android/iOS test actual taps, multitouch/cancel, keyboard/IME, OS back/gesture and touch targets. No synthetic event test substitutes for device proof.
6. If package resolution fails, check Unity Registry/network and report the exact UPM error. If input fails, inspect Project-wide Actions and Active Input Handling; do not rewrite working UI. For rollback, close editor and restore original manifest and ProjectSettings.asset from the backup (and original lock and any newly generated input settings/assets if created), then reopen and verify the old backend. Preserve any unrelated user edits.

## Verification and limitations
Static audit only: JSON parses, original manifest dependencies unchanged, sole addition Input System 1.20.1, sole settings edit activeInputHandler 0 -> 1, five-file patch paths checked against original archive structure, ZIP CRC and content comparison passed by generation checks. No Unity installed or launched, no UPM package download/resolution, no native compile/Play Mode, no phone or visual regression test. User must confirm before treating the migration as final. Previous native evidence in STATUS is historical, not evidence for this patch.

## Official references
- https://docs.unity.com/en-us/engine/6000.3/manual/packages-list/packages-all/pack-safe/com-unity-inputsystem
- https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-support-for-runtime-ui/uie-render-runtime-ui/uie-runtime-event-system
- https://docs.unity3d.com/Packages/com.unity.inputsystem@1.20/manual/Installation.html
- https://docs.unity3d.com/Manual/upm-conflicts-auto.html
