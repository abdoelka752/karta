# Painted icons — cleaned derivatives

2026-11-30. 36 transparent icons on 256×256 canvases and six blank buttons on 256×128 canvases. Original master and raw cuts are preserved. These exports are artwork preparation, not a Unity integration.

`../clean_edges.py` reproduces these files from the raw sliced manifest. It retains alpha>=128 components of at least64 pixels, expands their support by two pixels, and removes exterior specks. Retained visible RGB and alpha are unchanged; fully transparent pixels are zero-filled. There is no resampling or repainting. Faint exterior shadows outside that support are intentionally removed, so the original cuts remain available for comparison.

Validation PASS:42 files, unchanged source hashes, no retained-core loss, unchanged visible RGB, no alpha increases, and at least8px transparent padding. Desktop visual review covered every asset on light/dark backgrounds and static32/48px previews; shapes remain distinguishable. Speaker retains its detached sound waves. This is not a formal contrast or mobile usability certification.

NOT TESTED: Unity import/rendering, device readability/performance, touch targets, pressed states and button9-slicing. Use native localized labels over blank buttons. Do not stretch icons or bake text into them. Calendar and Tasks are visually similar and still need labels in navigation.

The accompanying archive includes42 PNGs, this README and `cleaned-manifest.json`. Review sheets are evidence only; never crop runtime assets from them. Runtime adoption is the next bounded task, preserving existing navigation and local preview behavior.
