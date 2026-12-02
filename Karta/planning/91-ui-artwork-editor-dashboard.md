# 10.6.1 - UI Artwork Editor dashboard

User request2026-12-02: focus only on the Unity artwork editor. Simple category tabs, visual grid with names/previews, click-to-review/replace. Future UI/UX/artwork can change or grow; keep shared authoring easy. Preserve existing local/domain logic, approved images and replacement/Undo contracts. No new art or game runtime changes.

Acceptance: replace raw path list with responsive virtualized thumbnail rows; short category tabs, search, optional legacy/changed filters, simple selected-asset review, replace/reset and real scene preview. Replacement supports existing Unity assets and explicit local image selection; imports use a dedicated folder and unique filenames, never overwrite originals. No image generator or backend service.

Verify: installed Unity API source binding; native editor construction, filter/tab/empty-state behavior, selection/image previews, narrow/wide grid bounds, cancel/invalid replacement invariants, existing persistence/USS/Undo/Redo/restore path. Current application340-capture report is historical application evidence, not a fresh screenshot review of this editor patch. Android/export is outside this editor-only change.

## Delivered

Native UI Toolkit dashboard replaces the raw path list. Eight category tabs, case-insensitive search, responsive virtualized thumbnail grid, short names and selected-asset Original/Current review. Legacy assets are hidden by default; changed-only filter and a recoverable empty state keep browsing simple. Usage/scene-preview details are collapsed. Original catalog, C#/USS bindings, save/apply and Undo/Redo remain.

Click a thumbnail, then Replace image, or drag a Unity asset into the review panel. Explicit external image selection imports a unique copy into ArtworkOverrides without overwriting originals. Reset/Undo changes the binding and retains imported files. Missing original entries remain visible rather than silently removing keys that code may still use. Unknown future resource families remain discoverable under Other.

[Guide](UI-ARTWORK-EDITOR.md). Menu: **Jalsa Family > UI Artwork Editor**. The editor-only appearance is in `Assets/JalsaFamily/Editor/UiArtworkEditor.uss`; game styles/assets remain separate.

## Verification

PASS: final C# source binding to installed Unity6000.3 API. Only the existing Android-photo-picker CS0649 warning remains.

PASS:20 native dashboard checks with actual UI Toolkit control events: tabs/search/empty state, legacy/changed filters, raster/vector previews, thumbnail selection, replacement/reset, invalid/cancelled inputs, unique external imports and cleanup, visible-row virtualization, layout bounds and state restoration. At840x640:3columns/12materialized cards. At1280x800:6columns/30materialized cards. [Native dashboard report](editor-dashboard-10.6.1/dashboard-native-review.json).

PASS:6 existing native shared-resolution/USS/save/Undo/Redo/restore checks. [Authoring report](editor-dashboard-10.6.1/artwork-native-review.txt). Test imports and their folder are removed when created by the probe; prior catalog/filter/window state restored. Test Undo records are isolated and reverted.

PASS: game/runtime C# source, domain, source font files, font selection, game styles/UXML,330 original images/vectors, existing GUIDs, packages and ProjectSettings unchanged. No game logic, backend, SDK or new artwork. The10.6 application340-capture report remains historical application evidence, not new dashboard screenshots.

## Serialization notes and limits

Native Unity refresh/import also serialized JalsaDisplay, JalsaPanel and two other FontAsset files. Display font and panel were restored only using bytes proven to match the pre-task SHA-256; panel ScaleMode returned exactly to its prior value. JalsaArabic.asset and JalsaNaskhUI.asset remain reserialized. Their raw pre-task contents were not backed up, so the precise internal delta cannot be reconstructed from hashes. The original font source files, chosen resource and font-routing code remain unchanged; no new typeface was selected. This is recorded explicitly rather than claiming all asset bytes are unchanged. Native snapshots are retained outside the active project under the working delivery backup folder.

[Source review](editor-dashboard-10.6.1/source-review.json) lists the two incidental FontAsset deltas and all preserved groups. A future baseline must copy mutable assets as well as hashing them before native refresh.

NOT RUN: manual desktop screenshot/mouse/file-dialog walkthrough, exhaustive light/dark review, Android export/device and performance. Native geometry/control results do not replace these. No full application regression rerun was needed for this editor-only source change.

Status: dashboard implementation and native control checks complete. Next: user review in the existing editor; refine only requested dashboard details. Production/game logic remains deferred.
