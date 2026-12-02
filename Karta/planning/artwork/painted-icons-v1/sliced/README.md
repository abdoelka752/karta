# Painted icon/button cuts

36 icons in `icons/`, six blank button images in `buttons/`. All are RGBA PNGs with fully transparent outer padding. Icons use256×256 canvases, buttons256×128. Artwork was NOT upscaled to fill these canvases; original pixels are centered at their native size.

The user's `next` authorized this cutting step after reviewing the generated master. Unity files and current runtime art are unchanged. This package is for asset review and subsequent integration, not a certified production import.

The master sheet remains unchanged outside this folder. Each crop preserves its source RGBA bytes exactly, including anti-aliasing and any existing edge/fringe pixels. No painted content was regenerated, no colors were altered, and no alpha threshold was applied to the output. The threshold128 is used only to find and group bounding regions. Speaker includes both its body and its disconnected wave shapes.

Source coordinates, centered offsets and hashes are in `../sliced-manifest.json`; rebuild with `python planning/artwork/painted-icons-v1/slice_sheet.py`. Inspect `../sliced-contact-sheet.png` and `../sliced-gallery.html`; the HTML includes32px/48px browser-scaled previews. Any resized or white-background contact sheet is evidence only, not a sprite source.

PASS:42 files, unchanged master hash, exact source-pixel preservation inside the crop, transparent export borders and valid alpha0–255 for every export. Visual review of the contact sheet and individual Speaker/Trophy/Friends confirms object assignment and grouping. The dark preview still exposes small colored source fringes; edge cleanup is outstanding before final production use.

NOT TESTED: Unity integration, actual small-size device readability, compression/mipmaps, localization on these blank buttons,9-slice stretching or pressed/hover/disabled behavior. Button images are six color variants, not a complete interaction-state set. No slices should silently activate new app features. Cup can reuse Trophy during a later explicit import.
