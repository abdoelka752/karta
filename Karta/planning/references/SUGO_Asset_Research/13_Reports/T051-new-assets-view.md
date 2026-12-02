# T051 — New assets and animations web view (2026-10-30)

## 1. Task and scope

User-approved addition to the existing local web library: one-click views for the
new assets and animations. Screen specification: keep the existing layout/player;
add counted New assets/New animations buttons beside existing actions and a
Collection dropdown. The latest batch with genuinely new public-web files is
selected; repeats do not replace it. Current counts142/eight. No new collection,
app source/dependencies, device changes or entitlement assumptions.

## 2. Reference screens inspected

Product screen IDs/JPEGs not applicable: this is the isolated research library.
Inspected baseline13_Reports/T050-web-resources.png before editing. No original
reference image changed. The missing product-screen mapping is not fabricated.

## 3. Files changed

- tools/sugo-assets/gallery.html: collection filter, two shortcuts, first-observation
  batch selection and collection metadata in exports/reset.
- tools/sugo-assets/verify_inline.mjs: regression coverage and screenshots.
- tools/sugo-assets/README.md, this report and memory files below.
- Gitignored generated gallery, packaged tools/hash list, root instructions and
  local T051 QA reports/screenshots. Manifest/original assets unchanged.

## 4. Acceptance criteria

- PASS: New assets shows142 originals; New animations shows eight.
- PASS: shortcuts clear stale filters; collection combines with existing controls.
- PASS: previews stay on the page; closing retains selection; Reset restores8,314.
- PASS: repeat paths, existing APK content and undated data are not marked new.
- PASS: desktop/mobile layout has no horizontal overflow.
- NOT TESTED: physical mobile browsers, Safari/Firefox, screen-reader operation.

## 5. Verification evidence

- Regenerated gallery using existing scan.render_gallery and saved manifest:
  8,314 assets/234 animations retained; no full recollection/asset rewrite needed.
- `node tools/sugo-assets/verify_gallery.mjs --inline-only --report-prefix=T051`:
  43 checks PASS/exit0. Includes latest-batch regression fixtures, new shortcuts,
  inline preview/close/reset, all eight new animations and existing player/downloads.
- `python -m unittest discover -s tools/sugo-assets -p 'test_*.py' -v`:
  17 tests PASS16.080s.
- `npm.cmd run typecheck`, `npm.cmd run lint`: PASS.
- Prettier on gallery.html/verify_inline.mjs: completed; targeted ESLint PASS.
- `npm.cmd test -- --runInBand`:53 suites/401 tests PASS200.108s.
- Portable20-script hashes match source; generated gallery retains8,314 assets/
  234 animations. `git diff --check`: PASS(existing CRLF notices only).

## 6. Visual review

Visually inspected T051-new-assets.png, T051-new-animation.png and
T051-mobile-new-animations.png under13_Reports. Desktop1440x1050 and mobile390x844
show counted shortcuts and collection selection; player/metadata stay in the modal.
Controls wrap on mobile; vertical scrolling remains available. No native parity claim.

## 7. Code review

Compared gallery/verifier changes against previous packaged versions. Reuses current
filters, reset, pagination, metadata export and modal player. No dependencies,
remote requests or HTML injection introduced. Keyboard-native buttons/labelled
select and live result status retained. Batch selection uses the earliest saved
web observation per asset and excludes pre-existing non-web occurrences; missing
dates remain unclassified. Linear pass with small batch sorting;80-card pagination
unchanged. Original bytes/loop behavior untouched.

## 8. Memory updated

docs/ai-memory/PROJECT_STATUS.md, WORK_LOG.md, KNOWN_ISSUES.md.
No meaningful architecture change; existing ADR0012 applies unchanged.

## 9. Known issues and assumptions

“New” means the latest public-web addition batch, not files opened since the last
browser visit. Older APK/cache sources have no comparable first-observation dates.
Tier/use associations remain unverified. Five root context files still missing:
README_AI_START_HERE.md, MASTER_AI_CODING_PROMPT.md,
sugo_inspired_app_architecture_and_flows.md, sugo_screen_by_screen_analysis.md,
REPEATABLE_TASK_GATE_PROMPT.md. Available AGENTS/memories read; unrelated dirty
main/base6838d61 preserved. No commit/push.

## 10. Next proposed task

Map newly saved artwork to observed VIP/SVIP feature labels.

## 11. Approval gate

This bounded view change stops for review. No next task starts without approval,
per repository AGENTS.md. Refresh http://127.0.0.1:8766/gallery.html and use the
New assets or New animations buttons.
