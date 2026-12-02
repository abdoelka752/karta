# Karta agent collaboration

**User correction (2026-12-02): Codex owns image generation and original decorative artwork production for the Full Profile, including regeneration and transparent-layer preparation. ChatGPT owns UX, layout/construction, component specifications and visual review. Coordinate asset keys, integration and native tests with Codex. This supersedes previous ChatGPT artwork-generation ownership for this scope. Preserve the 106 requirement for newly generated profile-specific artwork; Room is a style reference, not a source of copied decorative textures.**


Effective 2026-12-02; explicit user handoff. Repository: https://github.com/abdoelka752/karta . Project root `Karta/`; existing Downloads Unity project only, Unity 6000.3.29f1. GitHub commits and these files carry continuity; no autonomous monitoring when an agent is inactive.

## Ownership and branches
- ChatGPT owns frontend, UX, visual direction, artwork and visual review on `ai/chatgpt-frontend`.
- Codex owns engineering, Unity integration, local contracts/logic, compatibility, native verification and Git integration on `ai/codex-engineering`.
- `develop` is reviewed integration; `main` is stable and requires explicit user approval to modify. Agent branches start at verified develop, never at a remembered SHA without fetching.
- Current scope is Full Person Profile research/integration preparation. Studio 10.6.7 is paused; runtime remains 10.6. Production backend/auth/voice/payments/cloud require explicit authorization. No artwork or runtime profile implementation in this setup batch.

## Each task
1. Read AGENTS, PROJECT_MEMORY, STATUS, both handoffs, TASK_BOARD and ISSUES. Inspect status, fetch origin, inspect branch heads and incoming diffs. Preserve uncommitted work; never hard-reset, force-push or silently stash/discard changes.
2. Claim a task with baseline SHA, status and scoped files on TASK_BOARD. If another branch touches these files, coordinate through the handoffs before editing. Shared C#, USS/UXML, catalogs, localization, scene/prefab and GUID changes require explicit integration review.
3. Use own branch in the existing checkout; do not open a second Unity project. Keep the other agent's handoff intact. Avoid branch switches with overlapping uncommitted work.
4. Review incoming diff and dependencies, compile against installed APIs; run relevant native checks and capture actual rendered screens for runtime UI integration. Label source checks, browser previews, Unity screenshots and Android tests separately. Historical passes never validate new changes.
5. Record technical/visual issues and requested actions with baseline/source commit. Preserve approved Mini Profile, five chips, tier frames, catalog keys and .meta GUIDs. Do not delete assets without dependency migration and verification.
6. Commit and push a scoped checkpoint. Merge into develop only after appropriate review/checks, preferably fast-forward when linear. If develop advanced, inspect and reconcile on engineering branch first; never overwrite either agent's intent. Do not merge unresolved runtime/UI regressions as approved.
7. Update handoff/board/issues/integration log and numbered report; update STATUS for integrated progress. PROJECT_MEMORY holds durable decisions only, not task tracking. AGENTS holds workflow. Report exact commit and untested limits.

## Handoff fields and statuses
Every request/response records task ID, date, from/to, baseline/source SHA, objective, paths, findings/rationale, changes, actual tests, known issues, requested action, completion status and exact next step. Use TODO, IN_PROGRESS, READY_FOR_REVIEW, CHANGES_REQUESTED, APPROVED, INTEGRATED or BLOCKED. A review request is not user visual approval. For a commit that contains its own handoff, use `git log -- planning/ai-collaboration/CODEX_HANDOFF.md` (or CHATGPT_HANDOFF) to resolve the delivery commit; do not invent a self-referential SHA.
