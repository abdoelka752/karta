# Painted icons and blank buttons — review V1

Latest continuation: [42 cleaned derivatives](cleaned/README.md) now remove exterior specks while preserving retained visible colors/alpha and every source file. See [before/after](edge-cleanup-before-after.png), [light/dark and small-size review](cleaned-light-dark-review.png), [checks and hashes](cleaned-manifest.json), and [download package](painted-icons-cleaned-v1.zip). Pixel checks and desktop visual review PASS; Unity/device integration remains NOT TESTED. Historical outstanding-cleanup notes below are superseded by this step.

Latest step: the user's `next` authorized cutting. [42 transparent exports](sliced/README.md), [contact sheet](sliced-contact-sheet.png), [gallery](sliced-gallery.html) and [slice coordinates / verification](sliced-manifest.json) are now saved. Master pixels are unchanged; no Unity replacement. Historical no-crop notes below describe the initial generated sheet, superseded only by this explicit slicing step. Source edge cleanup and runtime integration remain outstanding.

2026-11-30. Generated with built-in image_gen using all four retained user references directly. This replaces the flat-icon direction for this artwork study; it does not change the current Unity interface.

[Transparent PNG sheet](icons-buttons-sheet.png) · [Exact generation prompt](generation-prompt.txt) · [Reference analysis](../../references/rush-royale/STYLE-ANALYSIS.md) · [Alpha inspection](verification-result.json).

The sheet visually contains36 icons in six rows, plus6 blank buttons in its last row. PNG is1162×1353 RGBA, alpha0–255, with45.82% fully transparent pixels. Background is genuinely transparent, not a baked checkerboard. Each button's center is empty for later localized labels.

Rows left to right:

1. Home, room door, chat, friends, profile, settings.
2. Back, cards, die, draughts tokens, chess knight, microphone.
3. Coin, trophy, sword, club, plus, lock.
4. Bell, heart, tools grid, share, speaker, muted speaker.
5. Headphones, minimize, power, tasks, calendar, crown.
6. Level shield, people group, check, close, play, shop.
7. Blank buttons: purple, cyan, green, coral, yellow, disabled gray/violet.

## Review and limits

Visible result has chunky shaded volumes, plum-colored edges, top-left highlights and a coherent bright game-art palette. It is more glossy and uniformly rounded than some hand-painted source icons; approval is still needed on that interpretation. No characters, frames, boards or branding were copied from the source images.

The component inspection found43 large connected regions at alpha128 versus42 visually intended assets: some objects have disconnected pieces. Therefore this is NOT a certified ready-to-import sliced atlas. Gutters are narrower than the requested24px in places, and small edge/fringe pixels need review before final cutting. Nothing has been cropped, cleaned, repainted, packed or imported into Unity in this task. Preserve the master and alpha for a later non-destructive slice pass after visual review.

The6-row ordering is a visual inventory, not guaranteed exact grid coordinates. Script `inspect_sheet.py` only reads pixels and stores bounding-region diagnostics; it does not alter the PNG. Small-size readability, touch targets, pressed-state button artwork,9-slice behavior and device rendering remain untested. Cup may later reuse Trophy; UI behavior and rights remain defined by existing project decisions.
