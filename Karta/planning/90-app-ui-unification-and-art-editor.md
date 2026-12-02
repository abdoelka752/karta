# 10.6 - shared application visual system and Unity artwork editor

2026-12-02. User requests the accepted room UI/UX/artwork across the entire application, first an asset audit, and an in-Unity editor to replace shared artwork everywhere without editing code. Direct existing-project work, no ZIP. This supersedes the device-only next task in89; device verification remains required later.

## Analysis before implementation

Inventory:330 existing raster/vector assets, with sizes/alpha and SHA-256 recorded in `ui-artwork-audit-10.6.json`. This includes40 unchanged card faces,33 line icons,24 mic/social pieces,53 profile pieces and existing game/event/banner/logo sets. Legacy painted/V4 sets are retained for provenance and fallback, not regenerated. Runtime resources are currently loaded by several helpers; stylesheet backgrounds bypass those helpers. Static caches would hide changes unless explicitly refreshed. There is no existing central artwork editing window.

The23 routes share JalsaApp shell/navigation/components. Room, drawers and profile have newer cream/lilac surfaces, purple accents, thin edges and layered crests; remaining screens retain older V4 canvas/header/cards. Home has separately approved lounge/logo/game/event artwork. Game tables have specialized geometry. A single full-screen bitmap would break localization and responsiveness; shared component styling and resource indirection are required instead.

## Asset plan

| Component / routes | Reuse now | New generation required |
| --- | --- | --- |
| Shell/header, all non-room pages | Approved profile header material, lilac/cream palette, existing typography | None |
| Cards/panels/lists, Rooms/Friends/Messages/Requests/Settings | Existing mic row surface, thin lilac edges, purple controls | None |
| Account/person profile/VIP/level | Existing layered tier rings/header/crests and badge assets | None |
| Shop/Ranking/Rewards/Result/GameSetup | Existing coin/trophy/cards/game icons and shared card/control material | None |
| Home | Accepted V1 logo and V2 lounge,7 game banners,3 event banners | None |
| Game/room screens | Existing garden/background choices,7 tables,card faces,mic/profile art | None; preserve geometry |
| Optional future illustrations | Ranking season banner; shop category banner; neutral empty friends/messages; daily reward celebration | Separate original transparent artwork only if a later visual review needs it |
| Room background unlock placeholders | Existing5 flat previews remain visibly provisional |5 original portrait room backgrounds later; no generation in this patch |

See `ui-artwork-generation-plan-10.6.json` for exact optional canvases/layer requirements:10 optional items, zero blocking assets, zero generated in this patch. No blocking missing art prevents consistent styling. Shared white header glyphs and layered avatar frames now also replace older account/person-page treatments; Home dock art stays approved. Do not invent extra banners, identities or licensed art. New art, if needed later, uses isolated transparent layers, no baked localized labels, matched apertures and original sources. Do not regenerate approved assets.

## Implementation acceptance

- One shared theme covers all23 routes and ordinary sheets; existing room/table/home layouts stay intact.
- Central catalog addresses C# images, vector icons and USS backgrounds by stable resource key. A replacement changes every consumer of that key; separate icons are not arbitrarily linked just because they look similar.
- Unity menu `Jalsa Family/UI Artwork Editor`: searchable categories, original/current preview, replacement field, reset, usage information, save/apply, Undo/Redo, route/language preview. Uses project assets only. Original binaries/GUIDs remain unchanged.
- USS replacement output retains each original selector/state/order so hover/disabled assets work. Native and stylesheet consumers share the same catalog. Existing caches are refreshed only on explicit editor application; no per-frame polling or device editor dependency.
- Persistent ScriptableObject replacement references and generated override stylesheet included in normal player assets; defaults remain lazy resource keys and ordinary runtime stays read-only.
- Native verification must exercise the editor replacement/restore path, source compilation, all routes and representative viewports/locales. Device tests are separate.

## Delivered implementation

- `Resources/JalsaUnifiedTheme.uss`: shared cream/lilac surfaces, purple primary controls, white line header glyphs,44-unit header/close targets, consistent panel/field/tab states. Applied by the common shell to every route. Approved Home lounge/banners/dock and specialized room/game geometry remain intact.
- Account and person pages reuse the room portrait/frame layers. Ordinary sheets reuse existing room transform motion, backdrop/Escape and drag dismissal, a crest and the explicit close button. Duplicate daily-task title removed. Existing localized labels, service boundaries and local data remain.
- `UiArtworkCatalog.cs` and the330-entry `JalsaArtworkCatalog.asset`: stable image/vector keys and optional replacement references. Original assets load lazily; no eager330-texture runtime preload. Existing texture/vector helpers and caches are connected. Fonts, user-selected device photos, permissions and game rules remain outside this catalog.
- `Editor/UiArtworkEditor.cs`: searchable categories, original/current previews, replacement/reset, automatic save/apply, Unity Undo/Redo, usage hints and route/language preview in the real scene. The generated override stylesheet covers USS consumers as well as C# images; selector/order and disabled states are retained. New code/art appears through the ordinary Unity import/scan workflow. Usage hints identify literal/dynamic helpers, not exhaustive reachability.
- [User guide](UI-ARTWORK-EDITOR.md). This is an artwork editor, not a replacement for UI Builder or a full layout-coordinate/font editor.

## Final verification

PASS: editor source binds to installed Unity6000.3 APIs; player preprocessor branch also binds without editor source. Existing Android-only photo-picker flag still has its editor CS0649 warning. Neither check is an Android/IL2CPP build.

PASS: completed native UI run,340 captures across23 routes,325 local checks,zero errors. All15 non-room routes have Darija/French/English samples at360x740 and430x932;390x844 samples also included. All7 tables/lobby retain their four Darija portrait sizes and existing French/English game samples. This does not mean every drawer/state has every possible locale/size combination.

[Gallery](ui-evidence-runs/20261202-130830-633/index.html), [all-screen overview](ui-evidence-runs/20261202-130830-633/application-overview.png), [native report](ui-evidence-runs/20261202-130830-633/unity-ui-review.json), [independent verifier](ui-evidence-runs/20261202-130830-633/verification-result.json), [source review](ui-evidence-runs/20261202-130830-633/source-review.json).

PASS: actual rendered trophy, shared USS button, Home background replacement, separate disabled skin, card-cache invalidation and persistent restoration. Ordinary drawer open/close lifecycle and shared profile layers pass. Separate native editor probe passes6 checks for save/resolve/USS/Undo/Redo/restore; [editor report](ui-evidence-runs/20261202-130830-633/artwork-editor-native-review.txt). The window is instantiated and authoring methods run natively; this is not manual mouse testing of every editor control.

Earlier interrupted runs remain historical. Corrected a canonical editor-catalog reimport mismatch (stylesheet metadata was stale), then verified actual resolved textures. Interaction driver now waits for ordinary drawer animations rather than asserting on an overlay still closing. The editor restore probe compares persistent project asset identity after Undo/reimport rather than transient object instances. The final runtime source is the captured source; the final editor-only probe adjustment was compiled and tested separately afterward.

PASS: all330 original image/vector hashes unchanged; tracked ProjectSettings/Packages/domain runtime and existing .meta files unchanged. Existing68-group pure specification report still matches current domain/test source hashes; it was not rerun because this patch does not change domain logic.

NOT RUN: new Android export/install, actual touch/keyboard/cutouts, screen reader, device performance, exhaustive animation timing and manual editor-control mouse walkthrough. No production backend/services or new artwork generated. This patch delivers the shared visual system and editing workflow, not final device approval of the entire prototype.

Next: review the gallery/editor in the existing scene, then verify room and ordinary drawer touch/scroll/keyboard/safe areas on Android. Optional generation remains a separate plan; do not regenerate approved assets or start backend work automatically.
