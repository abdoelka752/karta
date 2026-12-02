# Ronda seats and room cleanup — 2026-11-30

The room shell is superseded by the [garden/line-icon social revision](37-room-social-reference.md). This document retains the preceding layout and evidence history; its table/hand behavior continues.

## Deliverable and acceptance

User-directed room revision: a taller Ronda table, image-only player circles with score/captured groups beneath, overlapping hands beside each seat and separate from community cards. Both two-player and four-player layouts must work. Remove the secondary room/public/capacity strip, audience caption, mic caption/action and chat sample heading. Keep the actual room identity toolbar.

Below the table, show at most ten audience avatars. If more are present, `+N` opens the full scrollable read-only list for any visitor. Enlarge the ten microphone circles, with the action on the circle and existing local permissions preserved. One toolbar exit trigger opens one Keep/Exit pair; it is hidden while the choices are open. Keep, floating restore/drag/X and the left-edge swipe preserve their existing semantics.

## Implementation

- `RondaTable.cs` / `JalsaV4.uss`: the table grows into freed vertical space; native felt has rounded ends. Top/bottom seats in two-player mode, four sides in four-player mode. The local hand is a selectable fan outside the community surface; other hands show backs only. Scores and captured counts read the rule projection; four-player teammates share the same team totals, not separate invented scores.
- A two/four selector explicitly starts a new local practice. `RondaPracticeSession` now supports the already implemented four-seat rules, one local player and three computers, each restricted to its own observation. Turn/dealer rotation uses the actual seat count. This is offline practice, not multiplayer or server authorization.
- `RoomAudience.cs`: existing original generic profile art is reused as a placeholder. Default session fixtures remain four audience IDs. Overflow captures/checks use explicitly anonymous review-only fixtures; no reference photos, real visitors or network presence are claimed.
- `RoomWireframe.cs`: larger circles replace separate mic text controls. A visitor still cannot self-grant a mic; an owner/member can take a local preview slot. Header cleanup and audience changes apply to all seven room/table previews.
- `RoomIdentity.cs` / `FloatingRoom.cs`: the duplicate toolbar minimize control is removed; the sole exit trigger opens the existing choices and hides until dismissal. Minimized presence, mute and mic state remain session-only. Leaving never deletes the owned room.
- All forty supplied card PNGs and existing art sources remain unchanged. No SDK, dependency, external service or device media feature was added.

## Evidence

Independent rule/practice checks: **PASS, 38 groups**, including four-seat practice, card conservation, dealer wrap and team-score continuity; existing **500 complete rounds / 18000 replay commands** also pass. See [rule evidence](backend/ronda-practice-test-result.json).

Native renderer review: **PASS, 102 captures / 91 local UI checks**, Unity6000.3.29f1, Darija/French/English, logical widths360/390/430. Covers all seven tables plus two/four-seat Ronda, selection, ten-card community surface, round completion, audience overflow/list and one exit menu. Geometry checks separate the local hand from the community surface; behavior checks cover audience0/10/11/43, visitor access, mic permissions, exit dismissal and three scheduled computer replies. [Native evidence](ui-evidence/verification-result.json).

Visually reviewed: [two seats/selected hand](ui-evidence/Darija-Ronda-Selected-390.png), [four seats at360](ui-evidence/Darija-Ronda-FourPlayers-360.png), [French four seats](ui-evidence/French-Ronda-FourPlayers-390.png), [ten community cards](ui-evidence/Darija-Ronda-Crowded-390.png), [ten avatars and overflow](ui-evidence/Darija-LiveRoom-AudienceOverflow-360.png), [audience list](ui-evidence/Darija-LiveRoom-AudienceList-390.png), [exit choices](ui-evidence/Darija-LiveRoom-ExitOptions-390.png). These are editor captures, not device screenshots.

Also visually reviewed the default Darija Hez2, Quinza, Touti, Draughts, Chess and Parchisi captures after the shared room changes: their table, audience, microphone and composer regions remain visible. Their existing game layouts remain previews.

Actual touch/fan selection, system gestures, safe-area cutouts, screen readers, Android/iPhone export, IL2CPP and device performance remain **NOT TESTED**. No claim of real voice, background audio, backend, auth or economy validation.

## Next task

User review of these native room/table captures, followed by actual Android readability/touch/build/performance verification. Keep services and the other game-rule implementations deferred.
