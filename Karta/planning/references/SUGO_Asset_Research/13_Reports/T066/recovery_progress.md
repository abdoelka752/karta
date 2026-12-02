# T066 - One SVIP7 hero investigation

2026-11-03. Main/base6838d61. No commit, push or deployment.

## 1. Task and scope

Completed one bounded lifecycle investigation from the Elite Asset Forensics
mission: SVIP7 hero/pedestal, with reusable evidence algorithms and all eight
requested deliverables. No new hero original recovered and no UI/art imported.
Result: precise source contract, a documented runtime-value access limit and an
independent reconstruction specification. Not full original recovery or parity.

Read current AGENTS/memory/research and Git; preserve unrelated changes/deletions.
Missing root files: README_AI_START_HERE.md, MASTER_AI_CODING_PROMPT.md,
sugo_inspired_app_architecture_and_flows.md, sugo_screen_by_screen_analysis.md,
REPEATABLE_TASK_GATE_PROMPT.md. Not restored. Expo58verified; no Expo/RN API changed.

## 2. Reference screens inspected

Physical SUGO SVIP6before/SVIP7after and a controlled carousel swipe verified
visually. Reused the prior confirmed SVIP7 video for16time-indexed frame samples.
No original JPEG UI implementation was undertaken; original JPEGs were not freshly
opened in this research-only slice. No web application walkthrough.

## 3. Files changed

Eight requested outputs, all present in this directory and grouped local research:

- [asset_loader_call_graph.json](asset_loader_call_graph.json)
- [resource_url_candidates.json](resource_url_candidates.json)
- [svga_url_cache_mappings.json](svga_url_cache_mappings.json)
- [screen_runtime_events.json](screen_runtime_events.json)
- [graphics_pipeline_findings.md](graphics_pipeline_findings.md)
- [asset_evidence_graph.json](asset_evidence_graph.json)
- [unresolved_assets.json](unresolved_assets.json)
- This recovery_progress.md.

Tools: svga_url_mapper.py, asset_evidence.py, hero_vision.py, hero_log_probe.py,
two focused test files, optional requirements-vision.txt and research README.
Persistent status/issues/log and phone workflow preference updated. Additive
T065source correction points to this more precise trace; history retained.

Ignored local source/capture/analysis evidence lives under
SUGO_Asset_Research/13_Reports/T066/. No full catalog scan, APK re-extraction,
Unity re-export, new product dependency or selected asset provenance change.

## 4. Acceptance criteria

| Criterion | Actual result |
| --- | --- |
| Trace hero component/input/loader/source/decoder/rendering | PASS for source contracts and observed pixels; actual field/URL values explicitly unresolved |
| Find exact request and image-URL constructor | PASS: /api/svip/detail, dynamicImage, backgroundCutout/medalBottom, helper39430.xn/origin19669.G |
| Recover actual hero URL/file | NOT ACHIEVED;0new target originals |
| Alternative allowed outcome: source/access limit/spec | PASS; details in graphics_pipeline_findings.md |
| Implement A-G interpretable analysis aids | PASS: exact key mapping, bounded graph paths, temporal correlation, subregions, motion fingerprints, layer estimates, subjective hypothesis/test ranking |
| Eight evidence outputs and complete metadata for candidates | PASS;103known URL records, not103new discoveries |
| No score-only identity confirmation | PASS; no candidate promoted to original |
| Native action verified, privacy/integrity preserved | PASS; initial mistimed clip excluded |

## 5. Verification evidence

Executed commands/results:

- npm.cmd run typecheck: PASS.
- npm.cmd run lint: PASS.
- npm.cmd test -- --runInBand:61suites435tests PASS144.355s.
- python -m unittest discover -s tools/sugo_research -p test*.py:
  final24PASS0.851s, including three actual OpenCV synthetic tests, not skipped.
  Initial run had one overly broad credential-exclusion assertion; unique test
  secret fixed the assertion without weakening credential filtering.
- python -m unittest discover -s tools/sugo-assets -p test*.py:
  24PASS2.969s.
- python -m unittest discover -s tools -p test_verify_membership_assets.py:
  3PASS0.134s.
- python tools/verify-me-apk-assets.py: PASS5APKs23priorPNG2derivatives13membershipPNG2SVG.
- svga_url_mapper.py with T066candidate/cache inputs:103known URLs,0key matches.
  A local JDK URLKeyProbe verifies protocol lowercasing, explicit port/host/path/
  encoding/query retention and MD5 parity. Android in-process parity NOT TESTED.
- hero_vision.py against prior confirmed svip7.mp4 and six reviewed images:
 16sampled frames; whole/subregion/phase comparisons and one declared-timing
  animated candidate comparison completed. No identity confirmed.
- runtime_capture.py plus bounded theme-field probe and direct swipe:
  controlled6-to7 clip/frames/action timestamp/after-image confirmed;0selected
  theme IDs. Separate10line app-UID logcat transport check: exit0,3lines discarded,
  no option/permission error. Earlier probe raw coverage unmeasured, not concealed.
- Fresh public entry fetch only: references preserved main.8134c12d.js/common
  bundle versions. No account API/network payload or credential replay.
- AST check on six new Python files PASS; git diff --check PASS with existing
  CRLF notices. Manual source/hash/new-file/privacy/graph review completed.

OpenCV5.0.0.93/NumPy2.5.4 installed in a separate ignored research environment;
existing Unity/Expo dependencies unchanged. Official OpenCV docs consulted and
linked in pipeline findings. CLI/test commands requiring those local binaries
ran with approved sandbox access. No approval rejection occurred.

## 6. Visual review

Actual before/after phone screens and recorded hero frames inspected. The first
manual-timing clip remained6; it is not evidence of a6-to7 transition. Controlled
swipe worked and after-image confirms7. User explicitly authorized ordinary
phone navigation without repeated per-action questions; ask only if technically
blocked or beyond the authorized scope.

Median/motion-mask images inspected. Moving dragon/flames and stable pedestal
geometry are visible; these derived images are not source textures/alpha assets.
Six candidate partial/whole images compared at multiple scales/phases; high gray
scores without geometry/source agreement did not establish matches. No complete
cycle, font identity or pixel-perfect reconstruction claim. No LETGO UI rerender
was needed because product source was unchanged.

## 7. Code review

Reuses canonical asset data and format tooling. New mapper performs no fetch,
auth replay, digest reversal or URL-space enumeration. Sensitive query inputs
are excluded; original resource URL strings are preserved. Graph traversal keeps
uncertain edges; hypothesis probabilities are explicit engineering judgments.
Vision paths/hash checks, bounded sampling and transparent geometry/motion scores
prevent hidden score-only confirmation. Runtime probes are foreground/app-UID
scoped, discard raw logs and omit non-theme personal media fields.

No purchases/equip/settings changes, rooting, private-cache reads, TLS interception,
release-debug enablement or APK implementation in app code. New decoder/render
tools were not attached where prerequisites were absent. Asset licensing remains
unverified, and research evidence does not grant product import rights.

## 8. Memory updated

docs/ai-memory/PROJECT_STATUS.md, KNOWN_ISSUES.md, WORK_LOG.md;
docs/design/reference-fidelity.md records authorized phone-navigation preference.
Existing research-isolation ADR still applies; no new app architecture decision.

## 9. Known issues and assumptions

- Actual dynamicImage/backgroundCutout/medalBottom values, current imageOrigin,
  resource URL/encoding/hash and exact modern/legacy DOM branch remain unknown.
- Static /api/svip/detail trace supersedes earlier generic emphasis on /api/svip/config.
  Android dynamicImage differs from old-iOS staticImage. Actual API response not read.
- Carousel may instantiate multiple image sources before selection; warm transition
  silence cannot establish no load. No first-load/cache reset experiment performed.
-0selected log fields is limited negative evidence. Old raw-line coverage was not
  counted; future probe now records counters/early exit. TLS peers do not give URLs.
- Package is not debuggable and no devtools socket exists; debug/GPU attachments
  unavailable. Perfetto/Ghidra/packet tooling not selected where they cannot resolve
  missing data inputs. Phone access does not override app sandbox restrictions.
-103URL candidates and90cache occurrences reuse prior inventory;0new originals.
  Six visual candidates lack corroborating identity evidence. No full-match claim.
- Other priority assets remain listed with prior evidence and three subjective
  origin hypotheses; they were not newly investigated in this single-target task.
- T065Unity/parser/font gaps remain historical open issues; not rerun here.

## 10. Next proposed task

Create an original LETGO hero-art prototype from the measured layer specification,
with separate background/pedestal/animated foreground, then compare it on the phone.
Clearly label it an independent reconstruction, not an extracted SUGO original.

## 11. Approval gate

This bounded hero investigation is complete at the documented practical access
limit. Work stopped at the AGENTS.md task gate pending approval of the next task.
