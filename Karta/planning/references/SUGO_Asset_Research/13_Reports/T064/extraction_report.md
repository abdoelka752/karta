# T064 ? Asset discovery, channels and verified membership vectors

Date: 2026-11-02. Branch main, base 6838d61. No commit, push or deployment.

## 1. Task and scope

Completed the authorized available-source investigation and reusable incremental tooling, five deliverables, and two verified membership SVG integrations. This is not an exhaustive recovery of every dynamic resource or full visual parity. Existing unrelated modifications/deletions remain untouched.

Read current AGENTS, persistent memories, architecture/research context and supplied request. Missing root context files: README_AI_START_HERE.md, MASTER_AI_CODING_PROMPT.md, sugo_inspired_app_architecture_and_flows.md, sugo_screen_by_screen_analysis.md, REPEATABLE_TASK_GATE_PROMPT.md. Not restored. The missing screen analysis prevents independently verifying its original filename-to-ID mapping.

## 2. Reference screens inspected

Originals visually inspected before the presentation change:

- Screen 040: `reference_screenshots/WhatsApp Image 2026-10-18 at 14.46.53 (10).jpeg`.
- SVIP7: `reference_screenshots/WhatsApp Image 2026-10-18 at 14.46.54 (1).jpeg` (ID unavailable in deleted original analysis).
- Newer VIP1: `reference_screenshots/WhatsApp Image 2026-10-24 at 16.49.57.jpeg` (additional reference, no original screen ID).

Actual phone SUGO VIP, SVIP1/7, Exclusive Badge preview, Store listing and full gold/blue frame preview were inspected. No purchase, equip, gift, reward claim, live-room join or settings change.

## 3. Files changed

- `tools/sugo_research/`: incremental device/split verification, permitted cache snapshots, public SVG/font and actual channel discovery, catalog export, diagnostic region comparison, separate SVG previews, README and seven tests. Reuses `tools/sugo-assets/`, not a competing catalog.
- Existing collector/source-link/scanner/format modules: SVG and embedded font support, intrinsic SVG dimensions and dimension-basis metadata; usage reviews extended for two selected hashes.
- `src/assets/sugo/membership/vectors/`: two exact inert SVG originals, semantic registry and provenance (2,449 bytes). Membership registry, VIP/SVIP hubs and relevant tests updated for winged selected marker and expand/pack chevron. Existing 13 membership PNGs/provenance preserved.
- Existing asset verifier plus three verifier tests; research plan, reports/map, ADR0012 addendum and four memory files.

Deliverables:

- Full [asset_inventory.json](../../../SUGO_Asset_Research/13_Reports/T064/asset_inventory.json), ignored local research output.
- [channel_analysis.md](channel_analysis.md).
- [screen_asset_mapping.json](screen_asset_mapping.json).
- [missing_assets.md](missing_assets.md).
- This extraction_report.md. All five also available together under `SUGO_Asset_Research/13_Reports/T064/`.

## 4. Acceptance criteria

| Criterion | Result |
| --- | --- |
| Preserve originals, incremental reuse and main/Lite separation | PASS |
| Inspect every installed split and existing decoded resources | PASS: five unchanged archives, 8,625 ZIP entries |
| Discover beyond prior 142-image graph | PASS: 15 SVGs, WOFF and WOFF2; 35,383 original bytes |
| Actual channel names backed by configuration | PASS: seven definitions; only main observed live |
| Required five deliverables and evidence-qualified mappings | PASS: 39 mappings, 14 Confirmed / 18 Probable / 7 Unresolved |
| Integrate only verified findings through semantic mappings | PASS: two SVGs; no business/data/navigation changes |
| All dynamic graphics and exact body typography recovered | NOT ACHIEVED: explicit gaps below |
| Native render and navigation verification | PASS for changed marker, chevron, expand and Back; broader walkthrough NOT TESTED |

## 5. Verification evidence

Commands actually run; reports/cache paths are relative to the repository:

- `npm.cmd run typecheck`: PASS.
- `npm.cmd run lint`: PASS.
- `npm.cmd test -- --runInBand`: PASS, 61 suites / 435 tests, 207.378s.
- `python -m unittest discover -s tools/sugo-assets -p test*.py`: PASS, 24 tests, final 4.713s.
- `python -m unittest discover -s tools/sugo_research -p test*.py`: PASS, 7 tests, final 0.456s.
- `python -m unittest discover -s tools -p test_verify_membership_assets.py`: PASS, 3 tests, final 0.317s.
- `python tools/verify-me-apk-assets.py`: PASS, 5 APKs, 23 earlier original PNGs, 2 derivatives, 13 membership PNGs and 2 membership SVGs.
- `python tools/sugo-assets/scan.py`: PASS, 8,333 unique resources / 8,538 occurrences / 205 duplicate occurrences, 154,137,557 bytes, 3,985 canonical thumbnails, 235 animated resources; scanner-errors.json is empty. Not 8,333 images. Separate previews cover all 15 new SVGs.
- `python tools/sugo_research/research.py device --serial rgyhbqvgcm69nfmn --output SUGO_Asset_Research/13_Reports/T064/device.json`: PASS; main present, Lite absent, all installed split hashes reused.
- `python tools/sugo_research/research.py channels --output SUGO_Asset_Research/13_Reports/T064/channels.json`: PASS; seven actual IDs and preserved configuration hash.
- `python tools/sugo_research/research.py public --documents SUGO_Asset_Research/13_Reports/T062/documents.json --output SUGO_Asset_Research/13_Reports/T064/supplemental-public.json`: PASS; supplementary font pass also preserved the whitespace-prefixed WOFF2; incremental repeat 0 new hashes.
- `python tools/sugo_research/research.py export --output SUGO_Asset_Research/13_Reports/T064/asset_inventory.json --mapping docs/asset-research/T064/screen_asset_mapping.json`: PASS. Configuration/build evidence included; reviewed missing-assets narrative supersedes generated short list.
- Local AAPT2 36.0.0 `dump badging` on saved base.apk: package/version match main SUGO 2.52.0.2 / code327. Existing Apktool/JADX output reused; no redundant full extraction.
- Scoped `node node_modules/prettier/bin/prettier.cjs --check` on eight changed TS/JSON/MJS files: PASS. Initial npm/direct Node attempts failed on sandbox lstat permission; approved read-only execution outside sandbox passed.
- `git diff --check`: PASS, existing CRLF notices only. Manual new-file/source/provenance and focused UI review completed; base diff also includes earlier unrelated tasks.

Version-sensitive sources checked: [Expo SDK58](https://docs.expo.dev/versions/v58.0.0/), [Image SDK58](https://docs.expo.dev/versions/v58.0.0/sdk/image/), [Expo documentation index](https://docs.expo.dev/llms.txt), [resvg-js](https://github.com/thx/resvg-js). Existing resvg2.6.2 used for offline previews; no packages added.

## 6. Visual review

Phone only; no duplicate web walkthrough. Fifteen SVG previews/contact sheet visually inspected. Actual SUGO VIP winged marker and rounded gray V match recovered source selectors and the two imported originals. LETGO SVIP footer, VIP16 marker/chevron, expanded benefits and Back-to-Me were captured/inspected. Native Back returned Me and its Visitors/Games controls were confirmed in the accessibility tree. Captures are local `.expo/qa/T064/` research evidence, never shipped assets.

Early H5 automated taps remained on VIP despite misleading svip capture names. Those are VIP observations; manually opened SVIP1, swiped SVIP7, badge preview and full Store preview provide the actual later evidence. Do not treat early filenames as proof of state. Diagnostic normalized-region RGB differences do not establish pixel parity.

## 7. Code review

Existing data contracts, Router, safe areas, native labels/controls, financial gates and demo disclosure retained. Decorative SVGs do not receive touches or accessibility focus. No duplicate data service, new library, APK implementation in app, private API, authentication replay, sandbox bypass, TLS interception or release debugging changes. Local-only tooling validates paths, hashes, bounded formats and inert vectors; originals remain content-addressed. Only two selected usage reviews permit imports; licensing stays unverified and the rest of the catalog remains research-only.

## 8. Memory updated

`docs/ai-memory/PROJECT_STATUS.md`, `ARCHITECTURE_DECISIONS.md`, `KNOWN_ISSUES.md`, `WORK_LOG.md`; addendum to `docs/decisions/0012-local-asset-research-isolation.md`.

## 9. Known issues and assumptions

Main SUGO is installed; Lite is absent and no Lite archive was supplied. Seven configuration entries do not prove their live graphics or current main runtime data-channel attribute. Dobi-only header icons remain correctly separated. Exact body fonts are unconfirmed; two recovered fonts are icon fonts only.

SVIP7 hero/pedestal, active shelf, full badge/frame/entry/vehicle/bubble originals and Store frame source remain missing. Actual previews produced 0 new preserved hashes. Store inventory paths increased 38 to 40: one unsupported runtime blob was excluded, another PAG already existed and visually depicts room-invite hearts, not the Store frame. No temporal-delta false mapping. Current SVIP7 has 33 benefits versus older reference32; no invented thresholds or catalog rules imported.

Release WebView debug socket absent. Filtered app-only logs gave no allowed static URLs. Private/mixed caches were not read. All runtime screens, internal Unity/SVGA textures, exact font/animation parity, iOS, release build, enlarged text, RTL and TalkBack audio were not verified in this slice. Overall UI still differs from reference; no full-match claim.

## 10. Next proposed task

One bounded task: map the existing approved/recovered membership benefit icons to their matching VIP/SVIP cards, with source evidence and physical-phone comparison; keep unresolved runtime artwork explicit.

## 11. Approval gate

This investigation and two-vector integration are complete with documented recovery limits. Work stopped pending explicit approval of the next task.
