> Historical 10.5 candidate, superseded by consolidated 10.5.1; see 85-independent-room-10.5.1.md for the new admission policy and current verification.

# Patch 10.5 — Room lifecycle (local source candidate, 2026-12-02)

Base: cumulative 10.4.5, accepted by the user for the next step. Reassembled original RAR source plus 21 ordered patches; read AGENTS, STATUS, 25, 77–83 and related seat/lobby/authority rules. The existing Keep/Exit, swipe and draggable mini-room card were already implemented: this patch strengthens their logic rather than introducing duplicate controls or replacing the approved art.

## Behavior and decisions

| Action | Local behavior |
| --- | --- |
| Minimize / browse | Same listening room, roster instances, mic and listener state, chat history/draft, lobby and match; no seat release. Room card retains normalized drag position; one card only. |
| Restore | Re-check room existence, restrictions and presence; tick invitation/seat deadlines; resume existing game/lobby route without a new practice instance. |
| Exit / X | Mark self absent; release self from mic, game roster and distinct lobby-consent roster; cancel own incoming/outgoing pending seat offers; clear local publishing state. No room deletion, membership loss or owner transfer. |
| Re-enter | Revalidate restrictions, restore presence, do not claim the old seat or unmute. If a match exists, retain engine and use spectator view until valid seat admission; existing bot-until-boundary rule applies. |
| Enter another room | Explicit existing switch confirmation; dismissing it preserves current room. Re-check target restriction and original session at click time before releasing current room. |
| Owner / staff exit | Permanent Owner and accepted role data stay; roster presence removes departed actor. Existing present delegated staff permissions remain. No automatic promotion, new host election or real remote presence service. |
| App suspension | Use OnApplicationPause, not keyboard focus as disconnect. Cancel drag/pause bot callback, retain in-memory models. On resume tick deadlines and only rebuild current room if seat state changed and no sheet is open; defer to sheet close otherwise. Native photo picker remains openable and returned image still guarded by current active staff. |

Keep role offers alive for Notifications until existing TTL/authorization changes; they are not mic/game invites. Mic offers still have no fixed TTL; game offers remain 60 seconds; role offers 300 seconds by default. No room level or permission cap change. Local Ronda is deliberately paused while minimized/suspended; on restore, existing eligible bot turn can resume, guarded by room, root, engine and revision. No background game engine, simulated remote game progress, automatic real reconnection or actual audio. Existing reconnect grace rules in SeatRoster unchanged; app suspension is not fabricated network disconnect. If the OS kills the application, volatile state is lost; persistence is a later stage. Private room access remains the existing explicitly labeled preview, not a real access code/server gate.

## Source changes
- FloatingRoom.cs: shared session helpers, presence release for each roster, validated restore, bounded card scheduling and cleanup. Geometry changes only queue a position update when the root dimensions change, never when the card's own layout changes. Existing visuals unchanged.
- SocialWireframe.cs: checked switch, same-session restore, explicit re-entry; reset review-only state flags.
- JalsaApp.cs: use centralized navigation helper; guard both portal practice and matchmaking preview launch against replacing a running match. The preview start now goes through the same owned-room entry/consent path (Ronda local practice or existing game selection) rather than directly opening an arbitrary room/game. Legacy room creation cannot overwrite a running game's route. No new matchmaking implementation.
- RoomSeats.cs: reuse explicit-room provisioning so leaving does not provision a different active room.
- RondaTable.cs: guard scheduled bot and user move on suspension; guard stale callbacks; no engine rules changed.
- RoomPhotoPicker.cs: current room screen and presence/permission guard, no photo picker changes otherwise.
- UiReviewCapture.cs: extend existing lifecycle checks for exact roster/history/draft identity, cancel switch, stale restriction, released invitations vs retained role offers, re-entry, active match minimize/restore, simulated pause, bot cover and hidden private hand after re-entry.

## Research
Unity 6.3: https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/monobehaviour/onapplicationpause (Android keyboard focus differs from pause); https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/uielements/uievents/reference/uie-layout-events (geometry events); https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/uielements/ivisualelementscheduleditem (element-scoped scheduler). No new SDK, no Android/input settings changes.

## Verification and acceptance
Source/ZIP checks only, see adjacent static-review JSON. C# compiler, Unity compilation, editor coroutine, Android build, actual phone pause and network/voice NOT RUN. Test 1) keep while on mic, open Home/Messages/Profile, drag/tap card, verify same mic/mute/draft; 2) cancel a room switch, confirm another switch, check old seat free; 3) exit from card and room, re-enter without claiming seat; 4) start agreed Ronda, minimize and restore, then leave/rejoin as spectator, check no private hand; 5) phone Home/back with keyboard and photo picker, no unexpected exit; 6) repeat open/minimize/restore across short/normal screens, Console clean; 7) check room roles, notifications, background picker, chat and original art unchanged. Only continue to room progression after user acceptance.
