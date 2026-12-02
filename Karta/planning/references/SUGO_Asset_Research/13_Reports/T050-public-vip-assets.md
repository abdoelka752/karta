# T050 — Public VIP/SVIP asset collection (2026-10-30)

Approved objective: find and demonstrate an actual route to collect original
VIP/SVIP resources, then save verified discoveries in the existing local library.
Scope: static APK/configuration inspection and publicly referenced web assets;
no app integration, credentials, private storage bypass or device data clearing.

Evidence before implementation: APK contains /vip-center.html and production
web-app.voicemaker.media base. Public page returned HTTP200 and published its
JavaScript/CSS chunk references. Its API points at rpc.voicemaker.media; anonymous
SVIP config request returned code2/config:null, so that route requires context
and will not be presented as an unauthenticated catalog. No credentials used.

Working route: six explicitly published /assets/*.webp originals downloaded and
detected as animated (20–150 frames); SHA256 comparison confirms all six are new
to the8172-file library. Their exact tier/purpose remains unconfirmed. Public page
code and styles expose further original raster resources and inline raster images.

Bounded implementation: repeatable allowlisted public-web collector, URL and
byte/hash provenance, existing manifest merge/dedup, honest VIP-page-resource
classification, and Public web source filter. Verify safety/repeatability with
synthetic tests, actual download signatures and local in-page playback. Preserve
all existing originals. Missing five root docs remain recorded in project memory.

Screenshot specification: existing gallery layout/player unchanged; add one source
filter option and a page-resource category. Review existing gallery screenshot and
actual newly downloaded art. No mobile product UI or reference JPEG changes.

## 1. Task and scope

Found and demonstrated a working source: the publisher's
[public VIP page](https://web-app.voicemaker.media/vip-center.html) and explicitly
referenced static dependency graph. Saved142 new original files, including eight
animations (six WebPs and two APNGs), totaling8,586,333 bytes. Added repeatable
collection/provenance and integrated the existing same-page local gallery.
No mobile app/API/dependency changes, account operations or further cache clearing.

## 2. Reference screens inspected

Mobile reference JPEGs/screen IDs not applicable: this changes research tools,
not product screens. No JPEG altered. Inspected existing T048-desktop.png as the
gallery baseline, actual downloaded WebPs, and final T050 gallery screenshots.
The screen-to-filename mapping document is missing; no mapping is invented.

## 3. Files changed

- New tools/sugo-assets/collect_web.py and test_web.py.
- Updated scan.py, gallery.html, verify_inline.mjs, verify_gallery.mjs, README.md.
- This report; ADR0012 and four docs/ai-memory files listed below.
- Gitignored research originals under02_Public_Web_Assets;142 organized copies
  under03_VIP/Web_Page_Resources; manifest, gallery, previews, source records,
  session/QA reports, root README and20 synchronized packaged scripts.

## 4. Acceptance criteria

- PASS: obtain novel originals, retain exact bytes/signatures/source URLs/hashes.
- PASS:142 new unique hashes; repeat run0 new hashes,0 download failures.
- PASS: full catalog8,314 files/234 animations/3,984 thumbnails;8,518 occurrences,
  204 duplicate occurrences,154,058,714 unique bytes; scanner errors0.
- PASS: public-source/category/animation filters and playback on the same page.
- PASS: original and metadata downloads, existing PAG/Lottie/video behavior retained.
- NOT TESTED: complete account-specific tier catalog, exact tier/effect associations,
  physical mobile browsers, Safari/Firefox and native-rendering parity.

## 5. Verification evidence

- `python tools/sugo-assets/collect_web.py`: first session
  20261030T115120560793Z,142 novel hashes/42 inline rasters/100 external originals,
  failures[]. Repeat20261030T115809215804Z:142 occurrences,0 novel hashes,
  failures[]; source count remains8,518.
- `python tools/sugo-assets/scan.py`: completed refreshed manifest dated
  2026-10-30T11:58:16Z. Scanner verifies all preserved source and organized hashes
  before publishing;0 scanner errors. No original removed or replaced.
- `python -m unittest discover -s tools/sugo-assets -p 'test_*.py' -v`:
  17 tests PASS,3.190s. Includes URL boundary, document graph, exact bytes,
  repeatability, tamper detection and HTML error-response rejection.
- `npm.cmd run typecheck`: PASS. `npm.cmd run lint`: PASS.
- `npm.cmd test -- --runInBand`:53 suites/401 tests PASS,227.674s.
- `node_modules/.bin/prettier.cmd --write` on gallery.html, verify_inline.mjs,
  verify_gallery.mjs: completed. Targeted ESLint on both verifiers: PASS.
- `node tools/sugo-assets/verify_gallery.mjs --inline-only --report-prefix=T050`:
  36 checks PASS, exit0. Includes all eight new animations: six visibly advance;
  b112f296.webp and d0cd2a09.webp load inline and browser ImageDecoder confirms
  distinct frames/one-shot playback. Native timing assertions initially missed
  brief playback; harness corrected rather than changing original loop behavior.
  Gallery CSP correctly blocked a fetch-based test; final harness supplies exact
  local bytes through CDP and leaves product/gallery security unchanged.
- Loopback `/healthz`: service sugo-asset-research. Test browser uses a new isolated
  Chrome profile, not the user's account/profile. No page bundles execute in collection.
- Final local integrity audit:142 web original/organized hashes match; all8,314
  organized files exist;20 packaged script hashes match source. Evidence saved as
  13_Reports/T050-integrity.json. `python -m compileall -q tools/sugo-assets` and
  `git diff --check`: PASS (existing CRLF notices only).

## 6. Visual review

Inspected1440x1050 desktop and390x844 mobile QA captures. Final artifacts:
T050-web-resources.png, T050-web-animation.png, T050-web-apng.png,
T050-mobile.png, T050-mobile-preview.png (under research13_Reports).
Existing hierarchy, filters, card layout and modal remain; original transparent
art is visible on the checkerboard, metadata is available beside/below playback.
Desktop/mobile overflow checks pass. No physical-device browser claim.

## 7. Code review

Compared changed scanner/gallery/verifiers against the previous packaged scripts;
reviewed collector and tests. Reuses existing format detection, SHA records,
scanner and players. One source option and explicit unverified category added.
HTTPS origin/path/redirect checks, count/byte limits, signature checks and tamper
refusal bound collection. No cookies/auth, guessed filenames, authenticated API,
private storage, purchases or personal chat/media collection. Existing dialog
focus/close/escape tests pass. Four parallel public downloads; existing pagination
and lazy image loading retained. Shared bundle assets may serve other page features.

## 8. Memory updated

- docs/ai-memory/PROJECT_STATUS.md
- docs/ai-memory/WORK_LOG.md
- docs/ai-memory/KNOWN_ISSUES.md
- docs/ai-memory/ARCHITECTURE_DECISIONS.md
- Cross-linked docs/decisions/0012-local-asset-research-isolation.md.

## 9. Known issues and assumptions

These142 resources are references from the VIP-page dependency graph, including
shared UI; they are not proof of a complete membership-effects catalog or exact
badge/frame/entrance tier mapping. Anonymous SVIP config returned code2/config:null;
collector does not query that API. Private app storage remains unavailable.
Two small WebPs intentionally play once. Existing SVGA/Unity/compiled drawable
full-rendering limitations remain. Reference research only; originals not shipped.

Five root context files remain missing: README_AI_START_HERE.md,
MASTER_AI_CODING_PROMPT.md, sugo_inspired_app_architecture_and_flows.md,
sugo_screen_by_screen_analysis.md, REPEATABLE_TASK_GATE_PROMPT.md.
Initial audit and memories read; no contents or visual mappings fabricated.
main/base6838d61; unrelated edits preserved. No commit/push.

## 10. Next proposed task

Map the new resources to visible VIP/SVIP feature labels using observed previews,
keeping unsupported tier associations explicitly unverified.

## 11. Approval gate

This bounded collection task is complete. Work has stopped pending approval of
the next task, as required by the repository AGENTS.md task gate.

To view now, open SUGO_Asset_Research/Open-Library.cmd (or the local gallery),
select Source → Public web resources, then Show animations. Originals and source
metadata stay on the computer; Play & inspect opens inside the current page.
