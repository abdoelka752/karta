# 92 — Management Dashboard research and planning

Date: 2026-12-02. Baseline: authoring 10.6.1, runtime 10.6, Unity 6000.3.29f1. Source baseline commit `276ced48a667957b243614836bec1209ca28ac41`. This is a documentation-only pass. No UI, game, project settings, package, asset or backend changes. Design proposals require user review.

## 1. Current implementation audit

Read AGENTS, PROJECT_MEMORY, STATUS, 91 and UI-ARTWORK-EDITOR; inspected UiArtworkEditor.cs, UiArtworkEditor.uss, UiArtworkCatalog.cs and relevant SocialPreviewState declarations.

- Existing window already has eight categories, search, replaced/legacy filters, lazy original assets, fixed-height virtualized thumbnail rows, Original/Current inspector, external import into ArtworkOverrides, reset, Undo/Redo and native route/language preview.
- Editor window minimum is 820 x 500 (set both in menu open and CreateGUI). Body is horizontal; inspector fixed at 296px, browser minimum 200px, search minimum 170px. Responsive grid is not a responsive shell. Existing grid GeometryChangedEvent recomputes columns on changes; RefreshRows calls Rebuild. Selection uses RefreshItems. Retain the column guard; review repeated rebuilding and callback lifetime when introducing navigation.
- Catalog maps stable visual keys to optional replacements, lazily loads original assets, and invalidates relevant caches. It explicitly excludes account data, permissions and game rules. Do not add price, inventory or account status to this class. SocialPreviewState has local person/room/profile models, not a production admin service.
- Historical native tests: 20 dashboard + 6 authoring checks; two font asset serialization deltas documented in report 91. Current audit did not rerun Unity.

## 2. Reference audit

Inventory at the source baseline:
- SUGO_Asset_Research: 12 top-level category/report directories, including VIP, levels, chips, frames, room art, animated gifts and UI icons. Read T049 phone-session report. Directly viewed T049-store-mic-effect.png, T049-vip6-frame.png, T050-desktop.png and T050-mobile.png. Store previews expose art, price/duration context, frame transparency and tier benefits; asset-library desktop/mobile captures demonstrate searchable filters, responsive card grid and metadata. The T050 library is a local research gallery, not SUGO's internal admin dashboard. Keep normal browsing simpler than the research gallery.
- Parchisi STAR: README reports 19 public reference files (not 19 unique screens), plus gallery/contact sheet/metadata. Directly viewed play-01.jpg and play-04.jpg: readable game geometry, distinctive collectibles, clear silhouettes and rich material/colour treatment. Apply to original game assets, not the admin shell.
- reference_screenshots: 150 top-level entries, including three directories; viewed the 2026-11-30 00.04.07 (1) room Keep/Exit screenshot. It shows a compact focused action overlay. Preserve existing room behavior; do not copy an unrelated room layout into admin.
- Rush Royale: five visual plates plus source notes and manifest. Read STYLE-ANALYSIS.md; direct visual inspection of plates not yet completed. Prior analysis emphasizes material depth and silhouettes for illustrated icons/assets. Accepted Lucide outline functional controls remain the current rule.
- References are for analysis, not licensed production art. Do not infer admin policies or private SUGO functionality from consumer screenshots. No exhaustive image-by-image review; inspect remaining relevant images and any dedicated dashboard references before final visual design.

## 3. Official technical / product research (accessed 2026-12-02)

- [Unity 6000.3 custom Editor window](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-support-for-editor-ui/uie-how-to-create-editor-window): native UI Toolkit editor window and split view pattern. Reuse existing EditorWindow; a wide split inspector may be useful, but narrow mode needs a different layout.
- [Unity 6000.3 layouts](https://docs.unity.com/en-us/engine/6000.3/manual/best-practice-guides/bpg-uiad-index/layouts): use flexible sizing and reusable templates; guard against fixed-width overflow.
- [Unity 6000.3 performance](https://docs.unity.com/en-us/engine/6000.3/manual/best-practice-guides/bpg-uiad-index/optimizing-performance): virtualize scrollable collections, avoid unnecessary work, profile before optimization.
- [Unity 6000.3 MultiColumnListView](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-element-ref/uie-uxml-element-multi-column-list-view): native tabular collections and refresh APIs; evaluate fixed-height rows for Users/Store lists. Refresh changed items rather than recreating every visible element where compatible.
- [PlayFab catalog](https://learn.microsoft.com/en-us/gaming/playfab/economy-monetization/economy-v2/catalog/catalog-overview), [inventory](https://learn.microsoft.com/en-us/gaming/playfab/economy-monetization/economy-v2/inventory/items-and-inventory-overview), [Game Manager](https://learn.microsoft.com/en-us/gaming/playfab/live-service-management/gamemanager/reference): useful conventions for separate catalog, player inventory, virtual currencies and ban history.
- [Stream moderation review queue](https://getstream.io/moderation/docs/node/content-moderation/review-queue/): pending/reviewed queues, reasons and actions. Use as interaction research only.
- No PlayFab/Stream adoption, SDK installation, engine update or backend commitment. Unity Editor stays the authoring platform for this prototype; a production remote admin UI/service can be evaluated separately later.

## 4. Proposed architecture and layout (not approved design)

One reusable editor-only dashboard shell with sidebar, toolbar, selected page and contextual inspector. Starting modules: Artwork (existing), Store, Users. Overview optional once data meaningful; Rooms, Games, Economy, Moderation, Localization and Settings are candidate later modules, not immediate scope. Keep the old menu entry or alias to Artwork.

Provisional window widths in logical UI units (validate in docked/floating Unity): >=1200 expanded sidebar + content + inspector; 900–1199 compact rail + content + inspector where usable; 600–899 compact rail + content, inspector as separate detail view/overlay; below 600 collapsed menu and single pane where Unity host permits. No claim of support below host minimum until verified. Use actual available content width for columns and avoid layout-event feedback. Preserve selection/filter/scroll when switching layouts. Independent bounded scroll, keyboard focus, accessible labels/tooltips, compact spacing, light/dark readability. Inspector actions must remain reachable with vertical scroll.

Artwork: retain original/current and existing replace/reset/Undo/Redo, key-based bindings and generated USS. Separate reusable module from shell without changing runtime behavior.
Store: local draft item model with stable ID, localized name, category, artwork key, currency code, nonnegative integer price, permanent or positive duration, draft/active/archived status. Distinguish offer availability from ownership duration. Preview then Save Draft; activate/archive mock state only. No deletion of shared artwork on archive. Keep metadata, artwork and inventory separate.
Users: searchable/sortable virtual list by stable ID/name, avatar, level, VIP, balances, state; detail panel with mock owned items and action history. Suspend/restore mock account with reason/confirmation, optional expiry, explicit preview status. Reset is ambiguous; destructive reset/delete and real balance changes remain unavailable pending definition and authorization.
Mock provider boundary: use small editor-only models/services, stable IDs and typed commands; no runtime admin privileges, real accounts, secrets or backend. Later service adapter must enforce roles, authorization, audit and validation server-side; UI permission checks are not security.

## 5. Implementation order / acceptance

1. Review the plan and any additional user dashboard references; approve prototype before source edits.
2. Responsive shell + existing Artwork page migration: preserve behavior, key IDs, selection, filters, Undo, preview, legacy assets, no runtime changes.
3. Store mock grid/table + Add/Edit/Preview flows, price/duration validation, empty/no-result/error/draft/archived states.
4. Users mock table + details, suspend/restore confirmation and history; test no hidden real-world side effects.
5. Evaluate additional modules only after core review.

Test matrix for the editor: 600x500 (if supported), 820x500, 840x640, 1024x768, 1280x800 and 1600x900; docked/floating; resize across breakpoints, narrow overflow, independent scroll, keyboard navigation, selection and filter persistence, no callback duplication, no recursive layout warnings. Verify artwork replacement/cancel/invalid input, unique import, reset/Undo/Redo, generated USS bindings and unchanged runtime paths. Check mock validation and state transitions including zero/invalid price and duration, duplicate IDs, archived items and suspend/restore. Check Arabic/French/English player-facing previews at established 360x740, 360x800, 390x844 and 430x932 separately from editor sizing.

## 6. Review and limits

PASS: GitHub source and relevant text files accessed; reference directories inventoried; seven representative images directly inspected (four SUGO, two Parchisi, one user room screenshot); official compatibility and industry patterns researched. Planning only.
NOT RUN: Unity compilation, native editor interactions, Play Mode, APK export, real phone, performance, exhaustive visual review. No production SDK/account/economy/moderation actions. No final dashboard visual design approved. GitHub develop is the integration branch; main remains unchanged. 
