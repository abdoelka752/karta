# T065 - Advanced runtime resource investigation

2026-11-03, main/base6838d61. Research pass complete with explicit unresolved originals. No full recovery or visual-parity claim.

## 1. Task and scope

Approved supplied Advanced Runtime Asset Investigation and continue. Traced actual loaders, observed phone targets, classified unknown files and inspected Unity beyond the original five bundles. No LETGO UI/data/routes/native configuration or application dependencies changed. No APK implementation imported into the app. No new selected art imports.

The attachment ends mid-sentence in Phase5; no missing continuation inferred. Current AGENTS/memory/Git and relevant architecture/research were checked. Five root context files remain missing: README_AI_START_HERE.md, MASTER_AI_CODING_PROMPT.md, sugo_inspired_app_architecture_and_flows.md, sugo_screen_by_screen_analysis.md, REPEATABLE_TASK_GATE_PROMPT.md. Not restored. Existing unrelated work/deletions preserved.

## 2. Reference screens inspected

No screenshot-based UI implementation: original JPEG inspection is not applicable to this research-only slice and was not repeated. Actual phone SVIP7 hero and active shelf, then current Store frame full preview were visually inspected. The Store preview now shows a black/gold two-dragon frame; it is not asserted identical to the earlier T064 gold/blue frame. Saved source reports/images remained reference evidence, not shipped UI.

## 3. Files changed

- [runtime_architecture.md](runtime_architecture.md): WebView theme, native bridge, image, effect, cache and Unity loading paths with evidence and uncertainty.
- [evidence-graph.json](evidence-graph.json): three target events, source contracts, rejected/unknown associations; capture hashes are explicitly separate from unknown original resource hashes.
- [unity-summary.json](unity-summary.json): counts, versions, exports, relationships and parser failures.
- tools/sugo_research/resource_classifier.py and test_resource_classifier.py; inspect_unity.py, runtime_capture.py, optional pinned requirements-research.txt and README.
- Canonical tools/sugo-assets/formats.py recognizes validated Unity SerializedFile v22; scan.py refreshes formerly unknown metadata and retains Unity version. No second catalog or repeat APK extraction.
- PROJECT_STATUS.md, KNOWN_ISSUES.md, WORK_LOG.md. Existing architecture isolation still applies; no new app architecture decision.

Full local evidence remains ignored under SUGO_Asset_Research/13_Reports/T065/: classifier results, targeted class derivatives/hashes, Unity sources/exports, catalog analysis, videos/frames, cache and network events. They are not app dependencies. The canonical inventory remains SUGO_Asset_Research/manifest.json.

## 4. Acceptance criteria

| Criterion | Result |
| --- | --- |
| Trace actual loading systems rather than assume libraries | PASS: DEX type evidence and12 targeted class derivatives |
| Reusable classifier, bounds, reasons, hash candidate tests | PASS; unsupported decoders explicit |
| Five Unity bundles plus newly recognized serialized sources | PASS:127 sources,4,422 objects; partial managed-field parsing |
| Export available visuals separately and inspect them | PASS:75 textures +35 sprites,10 font payloads,3 TextAssets |
| Phone video/multiple frames for targets | PASS: two8-second-limited clips, three frames each; SVIP7 clip includes hero and shelf |
| Recover specific SVIP7/Store originals and exact graphics | NOT ACHIEVED; no matching original imported |
| Observe actual first load and full animation cycle | NOT TESTED: already-loaded states, cycle length unknown |
| Identify target CDN host/URL/content type | UNRESOLVED: app-UID socket peers only, no payload |
| Preserve originals, privacy boundary and unrelated changes | PASS |

## 5. Verification evidence

Executed commands and results:

- npm.cmd run typecheck: PASS.
- npm.cmd run lint: PASS.
- npm.cmd test -- --runInBand: PASS61 suites435 tests,200.682s.
- python -m unittest discover -s tools/sugo_research -p test*.py: final15 PASS0.706s. Initial classifier run had3 failures; container category/truncation/reason handling fixed. Earlier final-before-bounds-refinement15 PASS19.004s.
- python -m unittest discover -s tools/sugo-assets -p test*.py:24 PASS7.471s.
- python -m unittest discover -s tools -p test_verify_membership_assets.py:3 PASS0.161s.
- python tools/verify-me-apk-assets.py: PASS5APKs23priorPNG2derivatives13membershipPNG2SVG.
- python tools/sugo-assets/scan.py: PASS8333unique/8538occurrences/205duplicate occurrences,154137557bytes; formerly194unknown now122 Unity SerializedFile +72unknown;0 scanner errors. Source count and original bytes did not grow. Derived exports counted separately.
- python tools/sugo_research/inspect_unity.py --output SUGO_Asset_Research/13_Reports/T065/unity and unity-expanded: source loading PASS; original SHA checks, export and explicit per-object errors recorded. Corrected ComponentPair handling; final3199component links and935transform parent records, only1602MonoBehaviour parse errors remain.
- python tools/sugo_research/runtime_capture.py --serial rgyhbqvgcm69nfmn --name store-frame --output SUGO_Asset_Research/13_Reports/T065/runtime: PASSvideo/three frames/two filtered socket samples. Initial SVIP7 recording used a guarded helper; outputs and capture hashes retained.
- research.py snapshot for svip7-loaded and store-frame:0new hashes,39paths each. Before/after is a warm state-to-state comparison, not an observed first download.
- Known candidate digest test:90 observed cache basenames against103 preserved static URLs,0matches. This does not rule out other URLs or formats and does not prove encryption. Unit tests also verify strict supplied-string MD5 matches.
- AST syntax check on four new Python files: PASS. git diff --check PASS with existing CRLF notices; focused manual new-file/security/source review completed.

Isolated optional decoder: UnityPy1.25.4 and dependencies installed under ignored research/tools/python-runtime; initial network sandbox denial retried with approved external download. No app package/lockfile edits. Final source versions: Unity2022.3.54f1 and2022.3.62f2. Official UnityPy/ADB docs consulted, linked in runtime_architecture.md. Expo version read58; no Expo/RN API changed, so no API implementation research required.

## 6. Visual review

SVIP7 full page confirmed on connected physical phone. Recorded hero/shelf together and three frames; cropped hero RGB differences15.94/21.30 show changing rendered pixels, not an original-file match. Current Store frame expanded and visually confirmed; three frames differ43.76/45.04 in the frame region. Eight-second limit does not establish a complete cycle.

Unity contact sheet of110 image exports inspected: debugger controls, Unity built-in textures/watermarks, font-related and splash graphics. None visually matches the target hero/shelf/Store frame. Texture2D and Sprite exports may share pixels; do not count them as110 unique new originals. No generated substitutes or screenshot crops imported. No web app walkthrough or app UI rerender in this research-only task.

## 7. Code review

Classifier uses canonical detection, strict bounded container layers (16MiB input/expanded payload,32MiB aggregate budget,depth3), preserves originals and never executes children or extracts archive paths. GZIP/Zlib/ZIP validate; Zstd/LZ4 signature results explicitly lack decoded-content validation, Brotli/rawLZ4 require hints and remain undecoded. Hash-shaped data is ambiguous; high entropy is not encryption proof.

Runtime tool checks SUGO foreground, records already-confirmed states, filters sockets by current app UID and removes only its own temporary recording. The first exploratory broad socket listing was not persisted; subsequent collection discards other UIDs in memory. Native WebView isolated processes may not share the app UID, so coverage is partial. No packet interception, root, private cache access, token/cookie logging, purchase, equip, messaging, cache clearing, reset or settings change.

Unity tool verifies source hashes, bounds texture size before decoding and records per-object errors instead of masking failures. Exported source structures remain local research-only. Existing provenance/selected Me/Visitors/membership assets preserved. Licensing and actual body-font use remain unverified.

## 8. Memory updated

PROJECT_STATUS.md, KNOWN_ISSUES.md and WORK_LOG.md under docs/ai-memory. Architecture decision index unchanged: the established research isolation/no automatic import decision still applies.

## 9. Known issues and assumptions

- Important origin now clearer: active shelf/theme properties are runtime configuration, public source declares /api/svip/config. No authenticated response queried, no actual target URL/ID recovered.
- Bridge supports image fid/dynamicFid previews through LibxFrescoImageView/PreviewAvatarDialog and packaged filePath/fileMD5 effects through EffectCarShowDialog/EffectAnimView. This proves mechanisms, not the exact Store item's file.
- SVGACache MD5 convention is confirmed in code; its private svga directory was not accessed. No actual target URL/cache-key pair exists to validate.
- App-only socket metadata shows8peers in each Store sample,0added/removed between samples. No hostnames/content types/response sizes or asset bytes can be inferred. PCAPdroid was not installed; no VPN/certificate/proxy setup performed. Wireshark/Perfetto capture was not performed; no TLS/access-control bypass.
- Unity Addressables3,476 internal IDs include localhost:8889 game paths, not an established public CDN.23 strict keyword matches are game monster entrance/lantern badge paths; no SVIP/vehicle target established. Local resource-server origin remains unresolved. AssetRipper was not run; UnityPy successfully loaded all127 sources, but1602MonoBehaviour fields have read-size errors and are not fully understood.
- Ten0x0font-atlas placeholders contain no pixels. The first two font bundles include Noto Sans Arabic SemiBold/Roboto Bold; expanded sources contain more fonts, not proof of membership typography.
- All72remaining unknown files stay unknown; some extensions/header hints suggest models/audio/structured data, not missing artwork. No encrypted-resource claim. Unknown runtime cache header01010202 remains unclassified and uncollected; no protection bypass attempted.
- Original SVIP7 hero/shelf/effect and inspected Store frame originals remain missing. Overall app accuracy was not advanced by speculative imports. Every app screen, first-load network paths, all managed object fields, iOS/release and native animation playback parity remain unverified.

## 10. Next proposed task

One bounded follow-up: trace PreviewAvatarDialog's fid/dynamicFid resolver through wn8 into the concrete Fresco decoder/cache path, then test only permitted resource locations for one confirmed Store frame. No new UI feature.

## 11. Approval gate

This bounded advanced investigation/tooling pass is complete with explicit recovery limits. Full recovery is not claimed. Work stopped pending approval of the next task.
