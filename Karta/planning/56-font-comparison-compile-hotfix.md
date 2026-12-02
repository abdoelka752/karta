# Patch 09.6 — font comparison compilation hotfix (2026-12-01)

## User evidence
Unity 6000.3.29f1 Console after Patch 09.5: JalsaApp.cs line 32 CS0104 (`TextAsset` ambiguous between UnityEngine.TextCore.Text and UnityEngine), lines 72 and 81 CS0029 (`Color32` assigned to UI Toolkit style color). Compilation is blocked. This does not establish whether the chosen font renders correctly.

## Changes
Only runtime code file changed: `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/JalsaApp.cs`. Qualify `Resources.Load<UnityEngine.TextAsset>`; construct `StyleColor` explicitly from `(Color)new Color32(...)` in the two comparison UI assignments. Preserve RGBA values, prior explicit UIElements.TextElement, font routing, settings, comparison behavior and all gameplay. No font binaries, scene changes or resource resets.

## Official Unity 6.3 API references
- https://docs.unity3d.com/6000.3/Documentation/ScriptReference/TextAsset.html — UnityEngine.TextAsset is the raw text file asset.
- https://docs.unity3d.com/6000.3/Documentation/ScriptReference/UIElements.StyleColor-ctor.html — StyleColor constructor accepts Color.
- https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Color32-operator_Color.html — Color32/Color conversion.

## Verification and next step
Static checks: original JalsaApp.cs matched shipped 09.5 ZIP byte-for-byte; exact three replacements; no remaining unqualified Resources.Load<TextAsset> or direct new Color32 style assignments in this file; prior TextElement qualification preserved. ZIP CRC checked. Unity editor/assemblies unavailable here: native compile, font comparison and visual result NOT RUN. User: exit Play Mode, apply ZIP above 09.5, allow recompilation, check Console. If zero compiler errors, enter Play Mode and open Jalsa Family > Fonts > Compare in Game View. No font reinstall required. Do not infer font rendering success from compilation alone.
