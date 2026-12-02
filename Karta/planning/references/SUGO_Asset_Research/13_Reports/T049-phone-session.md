# T049 — Phone control, cache clearing and resource loading

## 1. Task and scope

Performed the user's authorized phone-control session: clear only SUGO cache,
navigate asset previews, collect accessible resources and update the local library.
User completed Xiaomi's separate USB-debugging security prompts and reconnected.
Normal ADB screenshots, taps and swipes then worked. SUGO2.52.0.2 remained signed
in. No purchases, gifts/messages sent, room joins or profile/equipment changes.

Cache clearing PASS: Android app-info UI displayed2.85 MB before and0 B after
selecting **Clear cache** and confirming **Clear cache?**. The **Clear all data**
option was never selected. The separate user-data store remained about4.82 GB.
Computer originals were preserved before clearing the phone's temporary cache.

Preview loading/control succeeded. **Adding new unique originals was not achieved:**
the final accessible snapshot contains duplicates/previously preserved content.
Catalog remains8,172 unique files and226 standalone animations, with8,376 source
occurrences/204 duplicate occurrences. No claim that this is all remote SUGO art.

## 2. Reference screens inspected

Actual phone screenshots inspected after state changes: Android developer-options,
SUGO app-info/storage/cache confirmation, Me, VIP1–16 tier pages, VIP6 benefit
carousel, SVIP1/2 benefits/vehicle previews, store category lists and previews,
and wealth/charm level pages. No product UI was designed or modified.

No source JPEG was altered. Original reference mapping unavailable: the five
required root docs remain missing: README_AI_START_HERE.md,
MASTER_AI_CODING_PROMPT.md, sugo_inspired_app_architecture_and_flows.md,
sugo_screen_by_screen_analysis.md and REPEATABLE_TASK_GATE_PROMPT.md.
Live screen observations are reported without invented reference IDs.

## 3. Files changed

- `tools/sugo-assets/collect.py`: continue collection when an animation download
  disappears during stat/header/pull/hash; record incomplete ZIPs without preserving
  them. Keep authorization, disconnection and other failures visible.
- `tools/sugo-assets/test_assets.py`: regressions for disappearance at four read
  stages, preserving another valid archive, permission errors and incomplete ZIPs.
- `tools/sugo-assets/README.md`: explain temporary-download behavior.
- This report and PROJECT_STATUS.md, KNOWN_ISSUES.md and WORK_LOG.md.
- Local research outputs: session inventories, manifest/gallery, tool copies/hashes
  and separate cropped evidence screenshots. No app/dependency/native changes.

## 4. Acceptance criteria

- PASS: remote screenshots/taps/swipes verified after manual phone authorization.
- PASS: cache-only clear visually verified0 B; app storage/account retained.
- PASS: asset pages and actual animation previews loaded without transactions.
- PASS: accessible-resource collection/rebuild retained previous originals.
- NOT ACHIEVED: new unique originals added;0 new unique files/animations exposed
  in the checked accessible locations during this session.
- PASS: transient-download failure fixed and covered by13 Python tests.
- PASS: final rebuild has0 scanner errors; all8,172 organized files exist;
  all18 packaged tool hashes match source; local gallery reopened successfully.

## 5. Verification evidence

Actual operational commands used (device serial omitted from the written record):

```text
adb devices -l
adb -s DEVICE_SERIAL exec-out screencap -p
adb -s DEVICE_SERIAL shell am start -a android.settings.APPLICATION_DETAILS_SETTINGS -d package:com.voicemaker.android
adb -s DEVICE_SERIAL shell input tap X Y
adb -s DEVICE_SERIAL shell input swipe X1 Y1 X2 Y2 DURATION
adb -s DEVICE_SERIAL shell cmd package resolve-activity --brief -a android.intent.action.MAIN -c android.intent.category.LAUNCHER com.voicemaker.android
adb -s DEVICE_SERIAL shell am start -n com.voicemaker.android/com.voicemaker.splash.SplashActivity
python tools/sugo-assets/collect.py --serial DEVICE_SERIAL --mode cache --feature FEATURE
python tools/sugo-assets/scan.py
```

Session records under `13_Reports/sessions/`:

| Session UTC | Feature | Result |
| --- | --- | --- |
|20261029T212016388218Z|T049-before-cache-clear|87 cache occurrences;1 new PAG path duplicates existing content;8,376 preserved sources|
|20261029T214529409375Z|T049-vip1-16-svip1-2|14 cache occurrences;2 new paths; no new preserved source identity|
|20261029T214936504873Z|T049-store-general-frames|14 occurrences;1 new path; no new unique content|
|20261029T215616614157Z|T049-store-frames-vehicles-backgrounds-mic|15 occurrences;2 new paths; no new unique content|
|20261029T215955086497Z|T049-final-wealth-charm-store|15 occurrences;0 new/changed paths;8,376 preserved sources|

The two first store collection attempts failed because libxdownload files vanished
between enumeration/stat/pull. Fixed those precise missing-file races; subsequent
store and final collection completed successfully. A40-second read-only watch of
that temporary download directory captured0 complete ZIPs; no unknown archive was
added to the library. Private storage remains inaccessible under normal permissions.

The phone advertised `pm clear --cache-only`, but cache-only shell requests stalled.
Stopped the owned pending requests; verified no such command remained. Used the
observed Android UI instead, with0 B cache as the completion evidence. Initial
input failures/manual setup/disconnection are retained in the work-log history.

Actual checks:

```text
npm.cmd run typecheck                         PASS (final resumed-session run)
npm.cmd run lint                              PASS (final resumed-session run)
npm.cmd test -- --runInBand                    PASS53 suites/401 tests,103.322s
python -m unittest discover -s tools/sugo-assets -p test_*.py -v
                                             PASS13 tests,2.269s
python -m compileall -q tools/sugo-assets       PASS
```

Jest ran during this same T049 session before the Python-only collector change;
the new Python regressions ran after that change. No new Expo/RN API or native
build involved. Node checks used authorized escalation for known sandbox EPERM.
Final `python tools/sugo-assets/scan.py` PASS, all8,376 source hashes verified:
8,172 unique files,204 duplicates,226 animations,3,842 thumbnails,
145,472,381 unique bytes. JSON/path verification:0 scanner errors,0 missing
organized files. All18 packaged scripts matched source SHA-256. Packaged
`Research.ps1 -Action Gallery` exit0 and reopened the refreshed library.
`git diff --check` PASS with existing CRLF notices. Compared collector changes
against the previous packaged version before updating it; no unrelated refactor.

## 6. Visual review

Observed VIP1–16 badge/frame cards, VIP6 frame/badge/entrance/background benefit
carousel, SVIP1 frame/badge/entrance/horse/bubble/mini-card previews and SVIP2 wolf
vehicle playback. Multiple store frame pages loaded; opened the cat-frame preview,
winged-warrior/gold-car vehicle playback, a castle room background and a gold-wing
microphone effect. Wealth milestones1–50 and charm milestones1/5/8/10/12 displayed.
Other SVIP tiers, all store pages and the gift catalog were not exhaustively browsed.

Saved evidence under `13_Reports`: T049-cache-cleared.png, T049-vip6-frame.png,
T049-svip1-frame.png, T049-store-background-preview.png, T049-store-mic-effect.png.
Cropped captures illustrate visible UI only; they are not extracted originals,
not new library assets and not shipped application artwork. Temporary current-screen
files were overwritten rather than collecting conversations/notification history.

## 7. Code review

Small collector change stays within existing read-only paths, strict archive layout,
size limits, hash/provenance checks and privacy allowlists. Missing temporary files
produce inventory diagnostics and do not abort unrelated valid records. Permission
errors still abort. Partial ZIPs are not imported. Tests confirm another stable
archive survives each failure stage; no broad error suppression or dependency added.

Cache clearing was a separate explicitly authorized Android UI operation; the
collector still does not clear cache or mutate phone resources. No Windows UI
automation was used. No root, traffic interception or private-storage bypass.
No automatic location grant: declined SUGO's location prompt because these asset
previews do not require it. No account/profile/balance business state was fabricated.
Unrelated repository work and source screenshots preserved.

## 8. Memory updated

`docs/ai-memory/PROJECT_STATUS.md`, `KNOWN_ISSUES.md`, `WORK_LOG.md`.
ARCHITECTURE_DECISIONS.md unchanged: no product architecture decision;
existing ADR0012 research isolation still applies. Branch main/base6838d61;
no commit or push.

## 9. Known issues and assumptions

Newly visible artwork did not appear as new originals in the allowlisted accessible
locations. Some may be in private storage or memory; the session does not prove
the exact storage mechanism for each preview. Phone control permission does not
grant private-file access. Cache-only clearing does not erase the large separate
user-data/download store, and full storage clearing was not authorized/performed.

Existing SVGA/Unity/native Android XML full-rendering limits remain. Source counts
include historical files retained on the computer after phone-cache deletion.
Location remains denied; Home people discovery requests it, while the inspected
preview pages worked without it. Current library has not lost any originals.

## 10. Next proposed task

Browse the remaining SVIP tier previews in another bounded collection session.

## 11. Approval gate

Phone operations for this bounded session have stopped, with SUGO back on Me.
Cache clearing and navigation completed; the new-originals limitation is explicit.
Await review before starting another research slice. No further phone actions,
data clearing or app integration will start automatically.
