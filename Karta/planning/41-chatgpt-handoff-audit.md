# 41 — ChatGPT handoff audit (2026-12-01)

## Scope
Read-only inspection of uploaded Karta.rar. Preserve the canonical Unity 6000.3.29f1 project at `tooling/unity-smoke-test` and the external local UPM package at `packages/com.jalsafamily.rules`. No runtime code, visual asset, rule or dependency changed. Do not move the Unity directory away from its parent workspace without maintaining the relative package reference.

## Confirmed baseline
- Main build scene: `Assets/JalsaFamily/Scenes/JalsaFamilyUI.unity`.
- Local Ronda 2/4 and lobby/consent/corner seating implementation present. Ronda3 and six other game engines remain previews. Social/voice/economy are not live backend systems.
- Rules saved result: PASS, 54 groups, 500 replay rounds and 18,000 commands. All 11 source hashes match the upload. Tests were not rerun here.
- UI summary: PASS, 134 captures/134 checks. However the raw native report is FAIL, with 166 frames, 134 checks and 20 errors. 90/134 image hashes in the summary do not match the uploaded captures. Treat the current UI baseline as unresolved, not PASS.
- The source includes a newer two-row lobby and compact portrait layout plus 360×640 cases, not fully described in STATUS.md. The raw report flags shared room layout and Parchisi corner overlap. Captures show Ronda community cards becoming very small on the shorter aspect ratio.

## Added deliverable
`tooling/audit-handoff.py` compares saved native/summary evidence and hashes without changing files. Run from the workspace with `python tooling/audit-handoff.py`. Exit 0 means saved evidence is internally consistent, 1 means inconsistent, 2 means unreadable/incomplete evidence. This is not a test runner. `planning/handoff-audit-result.json` records the actual result from this upload.

## Next bounded implementation
1. Diagnose native `Shared room layout failed` errors with individual table/stage/audience/chat geometry and the actual viewport height and variant; the current message does not distinguish the 360×780 and 360×640 cases.
2. Rebalance short room layout, preserve four physical corners, keep card faces readable, keep chat/footer accessible. Ensure Parchisi board is separated from all corner bounds. Do not just relax test thresholds to hide overlap. Preserve the approved garden and Home art and existing game rules.
3. Re-run Unity native capture suite across 360×640, 360×780, 390×844 and 430×932, all relevant modes and three languages. Require zero geometry errors, reachable mic/card targets, and an updated consistent evidence report. Do not overwrite old PASS evidence without a fresh run.
4. Android development build and real-device touch/drag, keyboard, safe areas, frame and memory measurements. No new backend or economy scope until this slice is reviewed.

## Limits
Unity Editor, Android device and .NET runtime not available in the handoff environment. No new Unity compilation, C# execution or APK verified. This audit supersedes the old PASS assertion only for the current uploaded UI evidence; it does not invalidate the historical rules evidence.
