# 98 — Studio design system and UX polish (10.6.7 source candidate)

Date: 2026-12-02. Parent 43aa3a7a141265bf8c3f6f3594b8793a77c64e08. Runtime 10.6 unchanged. User approved the proposed integrated polish after supplying eight 10.6.6 screenshots. Observations: wide full-row buttons/forms, Chess card stretched on last row, repeated game title/key, default EnumFields, report buttons spanning page, vertical translation list/editor, unused wide space. Screenshots are evidence of rendering, not all interactions.

## Research and scope
Read AGENTS, PROJECT_MEMORY, STATUS and report 97; inspected existing editor sources/styles and reopened SUGO research gallery T050-desktop.png (local research gallery, not a production admin UI). Consulted Unity 6000.3 [Layouts](https://docs.unity.com/en-us/engine/6000.3/manual/best-practice-guides/bpg-uiad-index/layouts) and [USS supported properties](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-uss/properties/supported-properties). Reuse retained flex layout, fixed-height virtual lists and existing palette; avoid recursive geometry changes. No new art, assets, packages or runtime edits.

## Delivered
- Workspace / Management / System navigation groups, compact rail separators, same route names and narrow selector. Existing Artwork module and replacement contract retained; shared shell controls benefit from grouping.
- Overview: balanced fixed-width cards and read-only currency totals; Workspace and review checklist panes.
- Games: equal-width/equal-height cards including last row, larger artwork, no duplicate route subtitle, search by key or English title, compact language toolbar. Existing native preview and artwork links intact.
- Store: larger thumbnails/preview, 192-unit row height matched to virtual list, 176-unit width target, scroll reset on selecting/creating item. No data/schema/persistence changes.
- Users: slightly wider numeric columns and compact account/balance tiles. Rooms: present/member tiles, labeled mic occupancy and grouped roster rows. No permission changes; existing plain-color background art retained.
- Economy: two read-only currency cards, compact navigation links, separate bounded sandbox and ledger panes. Existing simulation validation and reset preserved.
- Moderation: report rows with identity/target and state, visible selection and review pane, existing reason/confirmation/decision workflow unchanged.
- Localization: virtualized table of actual key and English/French/Darija values; hide optional preview columns below 620 actual table units, all languages remain in draft editor. Side-by-side panes where space permits, stack in narrow mode. Source enumeration, save/copy/reset and native preview remain; draft edits still session-only and require explicit save before selection/filter changes.
- Settings: grouped panes, compact buttons and language field. No production settings.
- Shared editor USS styles for responsive split, cards, metrics, report/translation rows and native field selectors. Existing light/dark palette preserved; visual details subject to native review.

## Verification and limits
Source diff/invariants checked; previous artwork mutation, Store persistence and validation, user and room transitions, wallet and report model methods unchanged. No Unity compile/Play Mode, native tests, device, profiler or screenshot comparison executed. New geometry threshold, split sizing, card width/height and theme styling are provisional implementation choices; actual docked min size, translation header alignment, Arabic shaping, field selector appearance and scroll behavior need local inspection. No claim of production completeness. Native evidence paths moved to 10.6.7, previous reports retained.

## Local integrated review
Pull develop and open Management Dashboard. Review all ten pages at 480x360, 600x500, 840x640, 1024x768, 1280x800, 1600x900 and docked, light/dark. Check group navigation, fixed Games card size after filtering, all previews, Overview balance totals, Store selection scroll/picker/save/import/reopen, Users table and moderation, Rooms mic captions/roles and owner-away behavior, economy credit/debit/reset, report reason/cancel/resolve/dismiss, translation search/select/save/copy/reset and route/language preview, Settings paths/compact toggle. Verify Artwork Replace/Reset/Undo/Redo. Check Console and git status. Report issues together before further scope.
