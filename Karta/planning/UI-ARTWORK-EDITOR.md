# UI Artwork Editor

Open the existing Unity project, then **Jalsa Family > UI Artwork Editor**.

## Browse visually

- Category tabs: **All, Home, Rooms, Profiles, Icons, Buttons, Cards, Other**.
- The responsive grid shows the actual image/vector, a short name and its replacement state. Only visible rows are materialized.
- Search by a short name or stable resource key. **Changed only** shows overrides. **Show legacy** exposes older retained artwork; those files are preserved and hidden by default.
- Click a thumbnail to review **Original / Current** side by side. Technical usage information stays under **Where it is used**.

## Replace an image

1. Click its thumbnail.
2. Press **Replace image...** and select a matching file, or drag an imported Unity asset into the replacement field.
3. The replacement saves automatically and updates every consumer of that stable key, including C# images and USS backgrounds.
4. Use **Reset to original** or Unity **Undo / Redo** to revert the link.

Files selected outside the project are imported with unique names into `Assets/JalsaFamily/ArtworkOverrides`; originals are not overwritten. Cancelling the dialog does nothing. Reset/Undo changes the shared link and retains imported files so other uses stay safe. PNG/JPG/JPEG replacements require Texture2D; vectors require imported VectorImage/SVG support. Failed or wrong-type imports do not replace the current asset. No new SDK is installed.

Example: `JalsaReferenceV2/Icons/Trophy` is shared by Trophy/Cup consumers. Replacing `JalsaReferenceV2/Buttons/PrimaryPurple` updates primary-button consumers; disabled controls retain their own gray artwork. Similar images under different keys remain independent.

## Changes over time

After adding or moving original resources, use **Refresh assets**. New supported resource images are discovered; unknown families appear under **Other**. Catalog keys remain the binding contract. Missing originals are visible as a warning and can be supplied with a valid replacement; old keys are not silently removed while code may reference them. No scene data or game rules are edited.

**Save / Apply** refreshes after external edits. **Preview in the game** expands route/language controls and previews the actual scene. Refreshing the scene closes open drawers while retaining local simulation. Avoid authoring while an automated capture is running.

Storage: `Resources/JalsaArtworkCatalog.asset`, generated `Resources/JalsaArtworkOverrides.uss`, shared `Resources/JalsaUnifiedTheme.uss`, editor-only `Editor/UiArtworkEditor.uss`. Keep .meta GUIDs. Edit through the dashboard; do not hand-edit generated overrides.

Preserve proportions, alpha and frame apertures. Different proportions warn in the review panel. Card artwork must retain its real rank/suit meaning. This dashboard edits images/vector assets; layout coordinates/fonts remain in their existing shared UI files. Usage notes aid discovery but do not prove exhaustive runtime reachability. Native/editor API verification and manual desktop/file-dialog walkthrough are recorded separately in `91-ui-artwork-editor-dashboard.md`.
