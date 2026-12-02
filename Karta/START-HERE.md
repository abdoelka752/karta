# Jalsa Family — Unity test candidate

1. Extract the whole Karta folder. Keep `packages` beside `tooling`.
2. In Unity Hub add `Karta/tooling/unity-smoke-test`. Use Unity **6000.3.29f1**.
3. After import/compilation, choose **Jalsa Family > Open game scene**, then Play.
4. Optional: **Jalsa Family > Run fresh UI review**. Results are in `planning/ui-evidence-runs`.
5. Android: install Android Build Support + SDK/NDK/OpenJDK for the same editor; select Android in File > Build Profiles and switch platform. Choose **Jalsa Family > Build Android test APK**.

This is a source candidate, not a verified APK or complete game. New C# and Unity layout changes have not been compiled in Unity in the handoff environment. Ronda 2/4 has existing local gameplay; other game modes are previews. See `planning/42-responsive-delivery.md` for changes and limitations. Original reference art, rules, and historical evidence included. Generated Unity cache files are intentionally excluded.
