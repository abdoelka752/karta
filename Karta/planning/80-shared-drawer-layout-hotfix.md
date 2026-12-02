# Patch 10.4.2.1 — shared room drawer layout hotfix (2026-12-01)

Apply over 10.4.2. User screenshot: 366 repeated UI Toolkit `Layout update is struggling to process current layout` errors while Room Settings is open; Tools screenshot also supplied (no error count visible there). No database error is shown. Prior 10.2.7 fixed only details/member list. Source inspection of 10.4.2 found the remaining shared RoomManagementScroll content GeometryChangedEvent -> sheet height feedback loop in settings, tools, mic settings, participant actions and audience. This is a plausible cause, not a reproduced native diagnosis.

## Changes
- Remove content-driven height callback from the shared helper entirely; all 13 callers use independent USS sizing or an explicit compact height budget. Keep existing max-height rules, scroll viewport flex and hidden scrollbars.
- Settings 480 logical units; Tools 224/272/320 by staff access; mic settings 166/214 by invite availability; audience 220–660 from logical row count; participant options 250–660 based on initial action count with two spare rows. These are initial design budgets, not measured native sizes; excess content scrolls. No repeated geometry-driven sheet sizing.
- Details, registered members, game/mic invite lists, restrictions, voice tools, private messages and management directory retain their existing bounded USS sizing.
- Native review now explicitly flags recursive layout diagnostics (including if logged as warning), adds settings/tools height stability checks and aligns stale participant action row check to 44-unit compact spec.
- No assets, artwork, USS, permissions, game logic, photo picker, fonts, Input System or Android settings changed. Existing swipe/scroll behavior intended to remain.

## Research
Unity layout events: https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uie-events/reference/uie-layout-events
Unity discussion on geometry callbacks invalidating layout: https://discussions.unity.com/t/layout-update-is-struggling-to-process-current-layout-904857/904857

## Verification
Static review: source bytes checked against available recent patch archives before modification, all shared helper call sites inspected, old fitContent argument and recursive callback absent, ZIP checked for integrity. Native Unity compilation, Play Mode, layout warning resolution, Android build NOT RUN. User should clear Console, open settings/tools and leave each open 20 seconds, scroll to bottom, test 360/390/430 and shorter displays, then test mic lock and participant actions. If error persists, capture full stack and UI Toolkit Layout Debugger before further change. Do not treat as confirmed native fix.
