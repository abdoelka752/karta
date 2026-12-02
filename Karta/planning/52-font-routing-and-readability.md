# Patch 09.2 — mixed-script font routing (2026-12-01)

Prerequisite: Patch 09.1. User screenshots confirm installer accepted `NotoNaskhArabic-Regular.ttf` and reported ready; the profile shows a visibly serif P6 and small Arabic labels. This is consistent with Naskh being active, not proof of every text element's resolved font. Installer explicitly reported Latin font absent. The exact SUGO font remains unknown.

## Changes
- `tooling/unity-smoke-test/Assets/JalsaFamily/Scripts/JalsaApp.cs`: resolve optional font assets once per screen build; route common labels/buttons containing Arabic letters to Naskh, Latin-only labels to optional Roboto or original sans. Retain language default for empty and editable text. Emit `JALSA_UI_FONTS` on entering Play Mode to expose the loaded asset/source names. Preserve separate Home event display font and artwork logo. Mixed-script labels use Arabic font as a single run; not full per-glyph script routing.
- `.../Scripts/RoomIdentity.cs`: route preview labels on edits, preserve native input behavior.
- `.../UI/Room/RoomSocial.uss`: targeted Naskh mini-profile size/contrast improvements, with badge/tile heights adjusted to accommodate text. No global scale or game layout change.
- `.../Scripts/UiReviewCapture.cs`: optional font regression check for resolved Latin ID and Arabic status in profile screenshots.
- `AGENTS.md`, `planning/STATUS.md`, this note.

## Install / review
Extract above Karta, Replace All, stop/restart Play Mode after compilation. No need to reinstall Arabic if the generated `Resources/JalsaNaskhUI.asset` already exists. Check Console for `JALSA_UI_FONTS`. If Roboto is not installed, Latin uses the original Noto Sans Arabic font (verified glyph coverage for P6 and French accented samples in original TTF); obtain static Roboto Regular locally with license and run Install selected UI fonts if desired. Existing fonts, generated assets and user files are not overwritten by this patch. No binaries bundled.

## Verification and limits
Static source review and ZIP CRC only; no Unity installation/runtime here, compilation, resolved-style checks, glyph rendering, short-screen containment, chat input and mobile tests NOT RUN. User screenshots verify successful installer dialog and appearance on one screen, not full font coverage. No changes to icons, game rules, moderation, audio or account values. Next: user confirms Console line and mini-profile appearance in Arabic/French/English. Then revisit Phosphor icons/design if requested.
