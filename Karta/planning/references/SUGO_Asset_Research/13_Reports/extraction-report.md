# T047 — Original SUGO asset extraction

## 1. Task and scope

Performed the user's authorized Android asset-research workflow on Windows.
Verified installed package `com.voicemaker.android`, decoded app label `SUGO`,
version `2.52.0.2` / code `327`, Android 14 / API 34, ARM64. Preserved all five
installed APKs, totaling **272,540,530 bytes**, plus selected accessible original
cache resources. No app UI, dependencies, native configuration or business state
was changed by this task.

Current catalog: **8,172 unique resource files**, **8,375 source occurrences**,
**203 duplicate occurrences**, **226 standalone animation files**. These counts
include compiled XML and other resources; they are not a claim of 8,172 images.
The inspector includes **3,842 separate thumbnails**.
There are **76 PAG**, **58 Lottie**, **90 animated WebP**, **one SVGA v2** and
**one MP4**. All 76 PAG and 58 Lottie originals decoded in the local viewer.

Deliverables:

- [Local gallery](http://127.0.0.1:8766/gallery.html)
- [Asset directory](../../SUGO_Asset_Research/)
- [Manifest](../../SUGO_Asset_Research/manifest.json)
- [Repeatable scripts and instructions](../../tools/sugo-assets/README.md)
- Local `13_Reports/`: APK inventory, animations, duplicates, unknown formats,
  access results, decoder logs, visual observations, level/gender candidates,
  native-library names, Android drawable metadata, cache inventories and deltas.

## 2. Reference screens inspected

Original mobile-reference screenshots: **not applicable**; this task extracts
resources and builds a research inspector, without redesigning a mobile screen.
No SUGO screenshot crop or generated replacement is presented as an original asset.

The reference directory currently contains **134 JPEGs and one ZIP**. Mapping to
screen IDs remains unverified because `sugo_screen_by_screen_analysis.md` is
missing. The other missing root documents are `README_AI_START_HERE.md`,
`MASTER_AI_CODING_PROMPT.md`, `sugo_inspired_app_architecture_and_flows.md`, and
`REPEATABLE_TASK_GATE_PROMPT.md`. Their existing deletions were preserved.

Actually opened: desktop/mobile gallery captures, PAG and Lottie viewer captures,
the 44-item media-art contact sheet and the 13-item PAG-cache contact sheet.
Thirty-three decorative badge/medal files have hash-keyed visual observations;
their visible numbers do not establish a level family, gender or entitlement.

## 3. Files changed

- `.gitignore`: excludes local proprietary research output and Python bytecode.
- `tools/sugo-assets/`: Python collection/signature/metadata/decoder tools,
  Android XML inspection, tests, PowerShell workflow, gallery/player templates,
  isolated Chrome verifier, reviewed-asset observations and README.
  The exact 16-file list and copied-script hashes are in local
  `13_Reports/tool-script-hashes.json`.
- `docs/asset-research/T047-report.md` and ADR `0012`.
- The four project-memory files listed below.
- Generated, gitignored `SUGO_Asset_Research/`: requested folder structure,
  unchanged APK/resource/cache originals, organized review copies, manifest,
  gallery, previews, reports, portable tools and copies of repeatable scripts.

## 4. Acceptance criteria

| Criterion | Result | Evidence / limit |
|---|---|---|
| Correct installed application and every APK path verified | PASS | Five package-manager paths; label SUGO; host/device APK SHA-256 match |
| Original bytes/extensions/source provenance retained | PASS | Full scanner hash verification; each source occurrence traceable |
| Selected cache resources collected through normal permissions | PASS | 86 cache/archive-member occurrences; no protected-data bypass |
| Signature detection, deduplication, metadata, gallery and repeatable scripts | PASS | Manifest, source inventories, tests and local browser checks |
| Animation originals and supported composition previews | PASS with limits | 134 PAG/Lottie compositions decoded; encoded MP4 metadata read; two sampled stills transparent |
| User-assisted discovery workflow | PASS with limits | User reported browsing previews; unchanged earlier allowlist; expanded signature sweep found PAG `.cnt` originals |
| Complete server-side asset catalog / exact tier-gender mapping | NOT TESTED | Only installed/currently accessible files; associations remain unconfirmed |
| SVGA composition, Unity unpacking and native Android XML animation rendering | NOT TESTED | Originals preserved; no full visual renderers provided for these formats |
| Protected private directories | NOT TESTED | Permission denied; app not debuggable; no bypass attempted |

## 5. Verification evidence

Actual commands and results (device-serial arguments are omitted here to avoid
putting a persistent device identifier in project memory):

```text
adb version                              1.0.41 / platform-tools 37.0.1
adb devices -l                           authorized Android device detected
adb shell pm list packages com.voicemaker.android
adb shell pm path com.voicemaker.android  five APK paths
adb shell dumpsys package com.voicemaker.android
adb shell run-as com.voicemaker.android id
                                         package not debuggable
adb shell ls /data/user/0/com.voicemaker.android/cache
                                         permission denied
python tools/sugo-assets/download_tools.py
                                         official release SHA-256 verified
python tools/sugo-assets/download_players.py
                                         official npm SHA-512 integrity verified
python tools/sugo-assets/collect.py --serial <redacted> --mode initial --feature baseline
python tools/sugo-assets/collect.py --serial <redacted> --mode cache --feature <recorded-context>
                                         session inventories and deltas saved
python tools/sugo-assets/decode.py         all five APKs: Apktool and JADX exit 0
python tools/sugo-assets/scan.py           original hashes verified; catalog generated
node tools/sugo-assets/verify_gallery.mjs  desktop/mobile/filter checks passed;
                                         134 compositions decoded, zero decode failures
python -m unittest discover -s tools/sugo-assets -p 'test_*.py' -v
                                         10 tests PASS
python -m compileall -q tools/sugo-assets  PASS
PowerShell Language.Parser::ParseFile     Research.ps1 syntax PASS
powershell -NoProfile -File SUGO_Asset_Research/scripts/Research.ps1 -Action Gallery
                                         PASS; local server health check and gallery launch
npm.cmd run typecheck                    PASS
npm.cmd run lint                         PASS, no warnings
npm.cmd test -- --runInBand               53 suites / 401 tests PASS, 264.588 s
git diff --check                         PASS; existing CRLF notices
```

Portable versions actually checked: Python 3.13.4, Pillow 13.0.0, Java 17,
JADX 1.5.6, Apktool 3.0.3, scrcpy 5.0.1, lottie-web light 5.13.0 and libpag 4.3.33.
The app remains on its existing Expo SDK 58 setup; no Expo/RN APIs were changed.
No native/release build was applicable to this isolated research-tool change.

The same-policy repeat scan returned zero new/changed paths. After the user's
reported preview browsing, an expanded header sweep found 13 PAG originals in
`.cnt` files: ten new content hashes and three duplicates already represented
elsewhere. Fourteen newly inventoried paths included one opaque runtime record
that was not retained. This is not proof that a particular screen downloaded
any particular file. Earlier/later snapshots and timestamps remain in reports.

Ordinary failures were handled: sandbox Node path resolution required an
authorized retry; JADX initially tried AppData until local config/cache paths
were supplied; a full-APK targeted-code probe exhausted its heap, while an
isolated original DEX allowed the targeted resource-path inspection to finish.
Apktool skipped Windows-invalid Kotlin META-INF names; untouched APKs retain them.
The first WebP timing test failed, prompting ANMF timing parsing; all final tests
pass. PAG thumbnail capture was moved before Chrome clears its WebGL buffer.

## 6. Visual review

Opened and inspected local `13_Reports/gallery-desktop.png` (1440×1050),
`gallery-mobile.png` (390×844), `pag-player.png`, `lottie-player.png`,
`cache-art-contact-sheet.png` and `pag-cache-contact-sheet.png`.
Desktop/mobile had no horizontal overflow; search and combined cache/animation
filters populated correctly. Original WebP/MP4 playback and PAG/Lottie composition
links are available. Thumbnails are separate stills, not replacement originals.

PAG/Lottie poster frames sample 35% of the original timeline. Two stills are fully
transparent at that position; `blank-sampled-previews.json` identifies them.
Full native visual parity is unverified. The MP4 is the original encoded video
(1500×1334, approximately 13.034667 seconds), without applying its separate
application-specific composition/alpha configuration. Its FPS/frame count remain
unverified. PAG frame counts are derived from duration × nominal frame rate;
WebP FPS is an average, with original per-frame durations retained.

The Computer Use helper did not expose a targetable scrcpy window, despite the
mirror streaming successfully. No agent-driven SUGO UI inspection is claimed.
The user supplied the preview-browsing step. No phone screenshots containing
private communications or personal account data were collected for the gallery.

## 7. Code review

Reviewed the bounded tooling delta for provenance, safe paths, duplicate handling,
privacy and performance. Package verification precedes collection; Windows-safe
storage names retain original archive names in metadata. Content-addressed
directories preserve previous discoveries. Original SHA-256 mismatches stop the
scanner. ZIP/path traversal is rejected. The gallery escapes source markup,
loads cards incrementally, and starts animations on demand. The read-only server
is bound to loopback and scoped to the research directory.

Personal/messaging/recording/temporary-photo/log/database directories were excluded.
No traffic interception, credentials, security changes, purchases, gifts, app
uninstall or cache clearing was performed. No extracted APK code is executed.
No app source/dependency/native/business-state changes; unrelated work remains.
The isolated PAG player permits its official runtime's generated bindings; other
external origins remain blocked. No production security policy was changed.

## 8. Memory updated

- `docs/ai-memory/PROJECT_STATUS.md`
- `docs/ai-memory/WORK_LOG.md`
- `docs/ai-memory/KNOWN_ISSUES.md`
- `docs/ai-memory/ARCHITECTURE_DECISIONS.md`, linking
  [ADR 0012](../decisions/0012-local-asset-research-isolation.md)

## 9. Known issues and assumptions

Private cache access is denied, and the shared-media/OBB directories are absent.
Generic photo caches, per-user storage and opaque runtime records were excluded.
There are 194 unknown-format bundled files and five preserved Unity bundles.
Compiled Android XML is retained with separately decoded drawable metadata;
the exact source-matched index includes 102 vectors, 22 animated vectors,
six frame-animation lists and seven animated selectors, alongside other drawables.
No device-identical rendering of those resources is claimed. SVGA v2 dimensions,
timing and frame metadata were parsed, but a composition player is not included.
Known standalone fonts are `BebasNeue.otf` and `optimistic_vf.ttf`; finding them
does not authenticate SUGO's body font. Additional font-related Unity bundles are
preserved without claiming extracted font files.

Filename-based VIP/SVIP, wealth/charm and other category suggestions remain
candidates. Observed badge digits, decorative shapes and gender-related filenames
do not establish tier, level-family or gender-variant mappings. Empty category
folders indicate unconfirmed coverage, not an assertion those assets do not exist.
Proprietary artwork remains reference material, outside the shipped application.

## 10. Next proposed task

Validate the extracted VIP/SVIP and level badge associations against visible,
labelled SUGO previews, recording exact file hashes and confirmed labels.

## 11. Approval gate

Research outputs are available for review. Work has stopped; the next task and
any app integration require explicit approval. Branch `main`, base `6838d61`;
no commit or push was made. Existing unrelated edits/deletions were preserved.
