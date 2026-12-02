# Patch 10.2.5.1 — USS slice-scale unit hotfix (2026-12-01)

## Evidence and scope
User console screenshot reports seven warnings in RoomSocial.uss, lines 386, 396, 407, 438, 476, 521, 545: expected a length but found a unitless decimal. Zero compiler errors shown. Base: 10.2.5. Only USS and handoff documentation changed.

## Fix and research
Unity 6000.3 USS documentation declares `-unity-slice-scale` as a length and describes pixel-valued scales: https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-uss/properties/supported-properties (consulted 2026-12-01).
All seven declarations now use `0.42px` or `0.40px`, preserving the original numerical values. Do not change the C# `StyleFloat` API or other slice dimensions. No art, fonts, gameplay, input settings or layout edits.

## Verification
PASS: exactly seven replacements, matching reported line numbers; all original numeric values retained; all other USS text identical after masking the seven values; archive integrity checked. Previous patch USS declarations inspected for context. NOT RUN: native Unity import, compilation, Play Mode and visual comparison. Expected: seven reported warnings disappear on reimport, and appearance remains consistent. User should reimport RoomSocial.uss if needed, clear Console and verify drawer borders and buttons.
