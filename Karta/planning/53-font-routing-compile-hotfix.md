# Patch 09.3 — TextElement compile hotfix (2026-12-01)

Prerequisite: Patch 09.2. User Unity Console screenshot reports CS0104 in `Assets/JalsaFamily/Scripts/JalsaApp.cs(38,36)`: `TextElement` is ambiguous between `UnityEngine.TextCore.Text.TextElement` and `UnityEngine.UIElements.TextElement`. Patch 09.2 therefore has not compiled successfully on the user machine.

## Fix
Fully qualify the parameter of `ApplyTextFont` as `UnityEngine.UIElements.TextElement`. This is the UI Toolkit base class used by the Label and Button call sites. Keep the TextCore import for FontAsset. No font routing behavior, layout, assets or game code changed.

## Install and verify
Extract above Karta and replace the included files. Exit Play Mode if necessary and let Unity recompile. Check Console for CS0104 and any further errors. If compilation succeeds, enter Play Mode and inspect `JALSA_UI_FONTS` and the profile. No font reinstall required.

## Evidence
Compared JalsaApp.cs byte-for-byte against the delivered 09.2 archive before editing. Static review of the relevant type references and call sites; single signature change; ZIP CRC verified. Unity compilation and rendering NOT RUN in this environment. Do not mark 09.2/09.3 native tests passed until actual Unity evidence.
