# Jalsa Family / Karta - project memory

Updated2026-12-02. This is the assistant's memory of agreements, accepted choices, standing decisions and things to remember. Read it before acting.

Do not put task names, progress reports, test counts, pending work, roadmaps or next steps here. Those belong in `planning/STATUS.md` and the existing planning documents. This file explains what we agreed and what must carry forward, not what work to do next.

## Working project and scope

- GitHub account preference (2026-12-02): user selects Abdo / `abdoelka752` for this project and `abdoelka752/karta`. Reuse that account and existing credentials; do not repeatedly ask which account to use. Repository-local credential username hint may select it; never store tokens in memory or bypass a required GitHub/credential-manager authentication prompt. Ask only if access fails or an actual account ambiguity remains.

- Active project: `C:/Users/TAWAB/Downloads/Karta-Unity-test-candidate/Karta`.
- Unity project: `tooling/unity-smoke-test`; scene: `Assets/JalsaFamily/Scenes/JalsaFamilyUI.unity`; Unity6000.3.29f1. Use the existing editor/project.
- `C:/Users/TAWAB/Documents/Karta` is an older workspace, not this active Unity project. Historical KARTA Godot handoffs/references are not the current Jalsa Family runtime. Do not silently switch projects.
- Shared source of truth (2026-12-02): GitHub `abdoelka752/karta`, project root `Karta/`. Develop on `develop`; keep `main` stable until user approval. Deliver reviewed commits for local Git Pull; ZIP only on explicit request or agreed fallback. The existing Downloads Unity project remains the user's test target. Preserve engine, packages, Android toolchain, fonts, Input System, .meta GUIDs and existing domain logic.
- Research relevant current official documentation and compare techniques before implementation; use the newest suitable stable approach compatible with Unity 6000.3.29f1, not novelty at the expense of stability. Do not upgrade engine or add packages without authorization. Clearly separate actual verification from assumptions.
- UI/UX first: complete a consistent interactive mobile prototype using local simulation. Production auth/databases/network/audio/cloud/payments/complex game work remain deferred unless explicitly authorized.

- Agent collaboration agreement (2026-12-02): GitHub is shared continuity. ChatGPT owns frontend/UX/artwork on `ai/chatgpt-frontend`; Codex owns engineering/native testing/integration on `ai/codex-engineering`. Reviewed integration goes to `develop`, `main` requires explicit approval. Use `planning/ai-collaboration/` for handoffs, tasks, issues and integration evidence. Preserve other agent messages and user work; check incoming changes at task start, no autonomous monitoring. Keep existing Downloads Unity project, approved Mini Profile/frames/chips and UI-first local scope. This supersedes the earlier develop-only editing convention.

- Technical integration authorization (2026-12-02): user explicitly authorizes Codex to complete frontend integration, compilation/logic/compatibility fixes, native tests/screenshots and reviewed Git integration without repeatedly requesting another approval. Preserve ChatGPT visual/artwork ownership, publish completed stages and update handoffs. This supersedes the earlier profile implementation-wait gate for supplied frontend work.

## User decisions that must carry forward

| Decision | Standing requirement |
| --- | --- |
| Consistency | Reuse the same approved UI/UX/artwork across screens. Improve within the existing system; do not start a fresh design family for each page. |
| Accepted artwork | Current direction is the accepted social/game UI; do not impose Moroccan motifs or old Godot art rules on this Unity project. Preserve original images and layered transparent components. Do not replace approved art with generic shapes, baked full-screen mockups, unrelated icon packs or new AI art. |
| New artwork | Inspect retained visual references and inventory first. Reuse what exists. Record missing assets before generation; generate only within explicit authorization. Never silently regenerate an accepted asset. |
| Editable visual direction | UI, UX and artwork may evolve with new user decisions. Keep shared authoring in one place so assets can be replaced, added or retired without spreading edits across page code. Preserve existing game/domain logic. |
| Editor experience | The user wants a simple authoring dashboard: category tabs, thumbnail grid, short names, previews and direct Replace. Keep technical details secondary; reuse the same catalog and shared bindings. |
| Shared changes | Replace shared artwork through the Unity catalog/editor, so every consumer of the same key updates. Similar-looking different keys are independent. |
| Home | Keep accepted V1 Arabic logo, V2 lounge/game/event banners, large center Home icon and icon-only dock. Preserve routes and native localized titles. |
| Room | Keep approved garden/social-room composition, line glyphs, layered profile frames, compact mic/audience rows, usable chat area, game tables and card drag. Minimize/restore and draggable mini-room are local previews; no actual background audio. |
| Social behavior | Room follow, room membership and person relationships are separate. Private text requires mutual person follow or accepted friendship. Role/seat/invitation consent and permissions must be preserved. |
| Games | Seven games retained: Ronda,Hez2,Quinza,Touti,Parchisi,Draughts,Chess. Respect each game's legal counts/modes; do not invent universal FFA or regional rules. Preserve independent rules and hidden-hand mapping. |
| Localization | Portrait Darija RTL,French,English. Keep live labels and correct mixed Arabic/numeric direction. Test narrow/wide layouts and interaction states. |
| Evidence | Distinguish implementation, visual approval, native checks and device proof. A screenshot/build/"mzyan" is not blanket approval or proof of every state. |

## Current shared design and source of truth

Paths below are relative to `tooling/unity-smoke-test/Assets/JalsaFamily/` unless stated otherwise.

- `Resources/JalsaUnifiedTheme.uss`: common cream/lilac material, purple accents, white headers, panels/fields/tabs and ordinary drawers. Specialized Home/game/room geometry stays intact.
- `Resources/JalsaArtworkCatalog.asset` + `Scripts/UiArtworkCatalog.cs`: stable artwork keys; defaults load lazily and optional replacements are persistent. New code consumers use `UiArtwork.Load<T>`.
- Menu **Jalsa Family > UI Artwork Editor**, source `Editor/UiArtworkEditor.cs`: search, preview, replace/reset, save/apply, Undo/Redo and route/language preview. Applying refreshes the screen and closes open drawers while keeping local simulation.
- `Resources/JalsaArtworkOverrides.uss` is generated for USS consumers; edit through the editor/catalog, not by hand. Preserve selectors, disabled states and cache invalidation.
- Approved resource families: `JalsaHomeV1` logo,`JalsaHomeV2` lounge/banners,`JalsaRoomV1` garden,`JalsaMicArt` shared drawer/control material,`JalsaProfileArt` tier layers/crests,`JalsaReferenceV2` painted icons/buttons,`JalsaLucide` line glyphs,`JalsaCards/RedrawnV1` unchanged40 card faces. Retained legacy assets are not automatic replacements for current art.
- Reference locations: [editor guide](planning/UI-ARTWORK-EDITOR.md) and [asset inventory](planning/ui-artwork-audit-10.6.json). Consult the existing planning files for generation work.
- Mandatory visual references (2026-12-02): [planning/references/](planning/references/) — [SUGO research](planning/references/SUGO_Asset_Research/) for compact social UI, shop and asset previews; [Parchisi STAR](planning/references/parchisi-star/) for premium casual game art; [user reference screenshots](planning/references/reference_screenshots/) for actual interaction states; [Rush Royale](planning/references/rush-royale/) for the previously scoped painted artwork treatment (not a replacement for approved Lucide functional icons). Reopen relevant actual images and associated analysis before designing. Reference-only; do not import third-party art without established rights or silently change the accepted art direction.
- Dashboard delivery agreement (2026-12-02): review the integrated dashboard as one coherent UI rather than requesting approval for every module; deliver one scoped batch, then refine from user feedback. Preserve previous approved behaviors.
- Dashboard design agreement (2026-12-02): grouped Workspace/Management/System navigation, consistent compact controls, equal-sized game cards (including last row), bounded forms and master/detail for directories and translation review. Keep editor artwork behavior and existing visual identity; no new backend or art. Final native appearance still requires review.
- Asset lifecycle agreement (2026-12-02): when newly created Karta artwork is adopted, remove superseded, unused Karta artwork from the active asset library and catalog to prevent duplicate/confusing choices. First map old→new stable keys/GUIDs and all C#/USS/UXML/scene/catalog/fallback/store consumers (including local item GUIDs); migrate and validate, then remove only confirmed unused asset and matching .meta in a reviewed commit. Prefer replacing bytes at an existing compatible path and retaining its .meta/key. Keep accepted, shared, fallback, and original research/reference assets until proven safe; Git history provides rollback. Never delete the SUGO reference library as cleanup. No speculative deletion before a replacement is approved and used.
- Profile visual research agreement (2026-12-02): distinguish self account dashboard, full self/other profile and room Mini Profile; reuse identity, layered frames and compact metric components, but keep actions/permissions context-specific. Inspect original SUGO screenshots and categorized asset evidence before any new art; screenshots/crops/upscales/redraws are reference only, not guaranteed native originals. Keep Karta's accepted five icon+number mini chips, carousel, four level-based frame styles, purple tools and Lucide functional icons; do not conflate SUGO VIP1–16 with Karta's appearance tiers or entitlements.
- Dashboard authoring direction: preserve the existing visual artwork editor and its replace/reset/Undo contracts; simple categories, compact responsive navigation and previews. Keep appearance bindings separate from store item metadata, player inventory, balances and permissions. Management UI uses mock data only until production services are explicitly authorized.

- Durable checkpoint agreement (2026-12-02): persist completed and interrupted milestones, research findings, design rationale, evidence, decisions, changes, validation and exact continuation instructions in project files/GitHub, independent of chat history or AI provider. Keep progress in STATUS and numbered planning reports; keep durable agreements here. Commit reviewed batches on develop; disclose unsaved work or failed writes explicitly.

## How to update this memory

1. Before editing: identify the active project, user's current request, accepted design/assets and relevant source paths here. Inspect actual files; memory is not a substitute for current verification.
2. When the user explicitly accepts something (for example "mzyan" or "keep this"), record exactly what was accepted, its date, artifact/resource key and affected screens. Do not generalize acceptance to unrelated work.
3. Update this memory when an agreement, accepted choice, standing decision or useful recurring reminder changes. Put implementation progress, verification results, pending approval, remaining work and next steps only in `planning/STATUS.md` or the relevant planning document.
4. When a newer explicit user decision supersedes an older one: retain a short dated supersession note and preserve original reference/art files. Ask only if a real conflict remains unresolved.
5. Before reporting completion: compare the changed screen with the accepted reference/system and check shared usage. Do not introduce a second icon/material family or placeholder because an existing asset was overlooked.

- **Full Profile visual direction (2026-12-02, user explicit):** 102/103 visual appearance rejected despite successful engineering. Rebuild the visual layer rather than polishing flat rectangles; reuse the actual approved Room artwork/materials/frames/chips/action language and study SUGO composition. Preserve Codex technical contracts. Treat old profile-only artwork as retirement candidates only after validated replacements and dependency audit.

- **Full Profile original artwork direction (2026-12-02, explicit user correction):** supersedes the earlier instruction to reuse actual Room artwork in Full Profile. The Room is the visual-quality/style reference, not the source of copied decorative textures. Rebuild the visual construction and generate new original profile-specific artwork as independent transparent layers, not a baked screenshot, recolor, crop, or duplicate of old art. Use generated originals as actual editable runtime assets with catalog bindings. Preserve functional behavior and approved Room assets in their existing consumers; retire superseded profile-only art only after successful replacement and dependency audit. Maintain the accepted artistic family, not a generic rectangle UI. This authorizes new Full Profile artwork generation, not a blanket redesign of the existing Room or unrelated screens.
