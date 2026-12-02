# 42 — Responsive room candidate (2026-12-01)

Status: **source candidate, static checks only; Unity compilation and Android build NOT RUN**. The original archive is untouched. Unity is not installed in the current environment and its download host could not be resolved. Do not interpret this release as a verified APK or a complete seven-game product.

Changes: reserve room height for fixed chrome and scrollable chat; on short logical viewports reserve 124px minimum chat instead of 180px (fixed composer retained), prioritize the table. Inset board previews from corner chairs. Choose card face dimensions across possible row counts rather than forcing five cards per row. Retain private hand, drag target and all existing art and game rules. Improved geometry error messages include file, viewport and element bounds. Fresh capture runs write a timestamped directory, preserving historical evidence. Added editor menus to open the scene, run the existing review, and build a development APK with installed Android support.

Static checks: see `42-responsive-delivery-static-checks.json`. Original core files verified against archive CRCs; only four intentional edits and two new editor files. The math checks are not UI Toolkit geometry or C# compilation. The previously saved 20 native errors and inconsistent evidence are not marked fixed until new native tests pass.

To open: extract the entire archive. Add `Karta/tooling/unity-smoke-test` in Unity Hub, editor 6000.3.29f1. Do not move the project separately from `packages`. In the editor select Jalsa Family > Open game scene and press Play. Jalsa Family > Run fresh UI review produces `planning/ui-evidence-runs/<timestamp>/unity-ui-review.json`. Android Build Support (SDK, NDK, OpenJDK) and active Android target are needed for Jalsa Family > Build Android test APK. No APK is bundled.

Scope: Ronda 2/4 local practice only; Ronda3 and six other games remain previews. Real online services, voice, persistence, economy and device verification are outstanding. No new paid dependencies.
