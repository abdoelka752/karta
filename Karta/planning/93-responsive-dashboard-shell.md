# 93 — Responsive dashboard shell (10.6.2 source candidate)

2026-12-02. User requested continuation after the research/prototype. Scope: responsive editor shell only. Parent e59f3deece2681e9698ebcc9a09559a61501181a; runtime remains 10.6. No changes to game logic, runtime UI, catalog implementation/data, images, meta GUIDs, Unity version, packages or Android.

## Design and technical research

Reviewed PROJECT_MEMORY, STATUS, report 92, existing UiArtworkEditor and styles and existing Lucide resource filenames. Reference audit from 92 informs simple navigation and visual thumbnails; no final external admin visual reference was supplied. Consulted Unity 6000.3 [Editor window](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-support-for-editor-ui/uie-how-to-create-editor-window), [performance](https://docs.unity.com/en-us/engine/6000.3/manual/best-practice-guides/bpg-uiad-index/optimizing-performance) and [ListView](https://docs.unity.cn/6000.3/Documentation/Manual/UIE-uxml-element-ListView.html). Prefer native retained elements with class-based modes over reconstructing the editor on resize; do not introduce a new UI framework. Retain existing fixed-height list row rebuild for data/column changes, and selection RefreshItems path.

## Implemented

- New menu Management Dashboard; old UI Artwork Editor menu opens Artwork in the same window. One retained shell with header, responsive navigation and module content. Uses existing Lucide image, layout-grid, users resources; textual fallback if an icon is unavailable.
- Artwork stays the working module: existing search, eight category tabs, filters, thumbnails, replacement, reset, Undo/Redo, usage, save/apply and game preview preserved. The visual key/catalog contract is unchanged. Store and Users display honest planned-only routes and return action; no simulated account modifications in this batch.
- Proposed width modes: below 900 top navigation with full-width grid and dedicated scrollable inspector; 900–1199 compact rail and side inspector; 1200+ expanded navigation, optional compact rail. Floating minimum 480x360. Root GeometryChangedEvent handles width changes, unregisters when rebuilding/disabling. The existing grid handler ignores hidden/zero-width states. Selection/filter stay in the same editor objects on navigation and resize. Narrow inspector has Back action and restores search focus.
- Styles editor-only, wrapping toolbars and min-height constraints; light/dark support inherited. Missing catalog can be recovered via Refresh assets. No new assets.
- Expanded existing native dashboard probe with navigation, layout boundaries, narrow inspector and compact toggle checks; updated output directory to editor-dashboard-10.6.2 to avoid overwriting historical evidence. Native probe still mutates and restores test artwork; run only with a backup and clean working tree; Unity import can reserialize assets.

## Review and verification

Source review: only the two existing Editor source/style files plus documentation changed. Existing catalog resolution, replacement, external import, apply, Undo callbacks, generated USS and scene-refresh methods retained. No native API assembly binding, C# compilation, Unity visual/interaction, Android, profiler or accessibility test executed here. The probe is added but NOT RUN; prior 10.6.1 counts remain historical. No claims of pixel-perfect layout. Current thresholds, minimum size, icon legibility, compact menu placement and narrow detail pattern are implementation decisions subject to user review.

Local test: pull develop, open the same Unity project, verify Console; open Jalsa Family > Management Dashboard. Resize floating and docked to 480x360, 600x500, 840x640, 1024x768, 1280x800, 1600x900. Check every nav route, return, filter, selected item, preview, scroll, compact toggle, light/dark, keyboard, replacement/cancel/reset/Undo/Redo. At narrow widths inspect whether toolbars leave enough grid height; at very small docked sizes native host may constrain layout. Run existing dashboard-review request only after backing up mutable assets. Results must be new and stored under editor-dashboard-10.6.2. Check actual changed files after Unity opens; do not commit unintended serialization.

Next: resolve native/user review findings; then Store mock catalog module (Add/Edit, pricing, duration, preview), no real backend. 
