# T048 — Local asset library

Approved scope: enhance the existing saved research gallery with same-page image,
video, PAG and Lottie previews; category/format/source/animation/preview filters,
sorting, and original-file/metadata downloads. Preserve collected bytes and the
app. Data means the existing asset manifest, not private account data.

Pre-implementation specification: retain a dark responsive paginated card grid;
add readable category names/counts, quick animation filtering, reset and sort.
Use one accessible modal with preview and collapsible source/metadata details.
PAG/Lottie use the existing isolated local player in an iframe; removing the
iframe stops playback. Unsupported compositions show an explicit limitation.
All preview actions retain the gallery URL, filters and scroll position.

Reference: visually inspected existing 13_Reports/gallery-desktop.png. No SUGO
mobile screen IDs apply to this desktop research utility. The five required root
context documents remain absent, including the screen mapping. No app UI changes.

Acceptance: saved originals/manifest remain intact; supported previews play inside
the page; combined filters/reset/sort/export work; keyboard close restores focus;
desktop/mobile have no horizontal overflow. Verify with real isolated Chrome,
Python tests, project lint/typecheck/Jest and diff review. Results appended below.

## 1. Task and scope

Completed the authorized local asset library enhancement. Originals, previews,
animations and provenance stay under `SUGO_Asset_Research`; nothing was added to
the mobile app. The saved inventory is8,172 unique files /226 standalone animations.
Data means existing asset metadata, hashes, dimensions/timing, classification
evidence and source occurrences. No additional phone/account data was collected.

Open http://127.0.0.1:8766/gallery.html while the local server runs. Later,
double-click `SUGO_Asset_Research/Open-Library.cmd` to start/reuse the server.
Python must remain installed. The research folder contains the originals; browser
downloads are optional additional copies.

## 2. Reference screens inspected

No mobile reference screen IDs apply: this is an existing desktop research tool.
Visually inspected its saved original gallery screenshot before implementation,
`13_Reports/gallery-desktop.png`. Five root project docs remain missing:
README_AI_START_HERE.md, MASTER_AI_CODING_PROMPT.md,
sugo_inspired_app_architecture_and_flows.md, sugo_screen_by_screen_analysis.md,
REPEATABLE_TASK_GATE_PROMPT.md. No source reference JPEG was altered.

## 3. Files changed

- `tools/sugo-assets/gallery.html`: responsive local library, readable category
  counts, category/format/source/animation/preview filters, search, sorting,
  empty/reset states, paginated cards, same-page preview and JSON/file downloads.
- `tools/sugo-assets/player.html`: embedded mode and Escape forwarding;
  existing composition decoding and standalone playback retained.
- `tools/sugo-assets/verify_gallery.mjs`: reuses isolated Chrome harness with
  `--inline-only`; existing complete poster/decoder workflow retained.
- `tools/sugo-assets/verify_inline.mjs`:24 browser interaction assertions.
- `tools/sugo-assets/Open-Library.cmd`, `README.md`: launcher and instructions.
- This report, ADR0012 addendum and all four project-memory files.
- Local output: regenerated gallery/player,18 packaged scripts and hashes,
  root launcher, usage notes, screenshots/QA JSON and test download copies.
  Existing APKs/organized originals/manifest were not rewritten.

## 4. Acceptance criteria

- PASS:8,172 organized files exist; every SHA-256 matches the saved manifest.
- PASS: image, animated WebP, MP4, PAG and Lottie load inside the page. PAG/Lottie
  pause/resume works; MP4 playback time advances. Gallery URL remains unchanged.
- PASS: category and combined filters, filename/path/hash search, empty state,
  pagination, reset and size sorting. Filter and focus preserved after closing.
- PASS: original download matches expected hash; metadata JSON and filtered JSON
  downloads contain the expected asset/selection. Full manifest remains local.
- PASS: desktop/mobile widths have no horizontal overflow; embedded Escape
  closes/removes the player; unsupported compositions get an explicit explanation.
- NOT TESTED: physical mobile browsers, Safari/Firefox and screen readers.

## 5. Verification evidence

Actual commands/results:

```text
python -m unittest discover -s tools/sugo-assets -p test_*.py -v
  PASS:10 tests (2.634s)
npm.cmd run typecheck
  PASS:tsc --noEmit
npm.cmd run lint
  PASS:no warnings
npm.cmd test -- --runInBand
  PASS:53 suites /401 tests,189.56s
node tools/sugo-assets/verify_gallery.mjs --inline-only
  PASS:24 browser checks
node_modules\.bin\eslint.cmd tools/sugo-assets/verify_gallery.mjs tools/sugo-assets/verify_inline.mjs
  PASS
& .\SUGO_Asset_Research\Open-Library.cmd
  PASS:exit0, health-checked existing local service and opened gallery
git diff --check
  PASS:existing CRLF notices only
```

An additional Python hash sweep read all8,172 organized files against manifest
SHA-256 values: zero mismatches. All18 packaged tool files have matching hashes.
The gallery was regenerated from the saved manifest with `scan.render_gallery`;
player template copied to `12_Previews/player.html`. No new collection/rescan needed.
Node commands initially failed under the sandbox with EPERM on user-directory
lstat; authorized escalated runs passed. Initial browser harness readiness/property
errors were corrected (`isPlaying` is a boolean in pinned libpag declarations).
An initial video-readiness timeout did not reproduce in the passing complete run.
`node SUGO_Asset_Research/scripts/verify_gallery.mjs --inline-only` also passed
all24 checks against the final packaged library; results in the saved QA JSON.

## 6. Visual review

Isolated Chrome rendered desktop1440×1050 and mobile390×844. Opened and visually
inspected desktop library, PAG modal, mobile filter layout and mobile Lottie modal
screenshots. Text, close/pause controls, checkerboard transparency, source JSON and
stacked mobile layout are visible. The mobile modal scrolls vertically with its
close header fixed within the dialog. Evidence under `13_Reports/T048-*.png`;
assertions in `13_Reports/T048-gallery-qa.json`. No native-device visual parity claim.

## 7. Code review

Reuse of one player avoids duplicate decoder code. Only one preview exists at a
time; close pauses video/removes iframe/media, restores focus and preserves the
grid. Native dialog provides modal focus behavior and Escape; visible controls
have44px targets and focus outlines. Screen-reader behavior remains untested.
Metadata/names use textContent; scanner's embedded JSON escaping remains covered
by Python tests. Main gallery CSP allows only local media/frames; child keeps its
existing decoder policy. Escape messages check origin and iframe source.
No remote requests, telemetry, credentials, new dependency, app/native/business
state change or proprietary-asset integration.80-card pagination/lazy thumbnails
limit DOM/media work; playback is on demand. Existing unrelated edits preserved.

## 8. Memory updated

`docs/ai-memory/PROJECT_STATUS.md`, `WORK_LOG.md`,
`ARCHITECTURE_DECISIONS.md`, `KNOWN_ISSUES.md`;
decision context in `docs/decisions/0012-local-asset-research-isolation.md`.
Branch main, base6838d61; no commit or push.

## 9. Known issues and assumptions

This is the collected accessible snapshot, not all remote SUGO assets. Research
category names are evidence-limited; exact tier/gender associations remain
unconfirmed. SVGA/Unity/native Android drawable full composition rendering remains
unsupported; originals/metadata still available. MP4 custom alpha configuration
is not applied. Existing PAG/Lottie browser/font parity limitations remain.
All media/downloads are served on loopback; Python is needed to relaunch.
No Expo/RN APIs were touched, so a native build is not applicable.

## 10. Next proposed task

Confirm category/tier labels against visible labelled asset previews.

## 11. Approval gate

This bounded gallery task is complete. Work stops pending explicit approval of
another task; no further extraction or app integration starts automatically.
