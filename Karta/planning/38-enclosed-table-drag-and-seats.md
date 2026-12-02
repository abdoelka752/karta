# Enclosed table, drag play and seat invitations — 2026-11-30

## Deliverable and confirmed requests

User requested a larger opaque table enclosing the players and their cards; footer microphone limited to mute/unmute; natural drag-and-drop card play without a second Play button; invitations from room owner/members into vacant game chairs with recipient consent and full-table rejection; spectator invitations to microphones; and a replacement policy when a player leaves.

This revision supersedes [the preceding social-room table](37-room-social-reference.md). The garden, transparent header, private chat gates and floating-room flow remain. Seven game layouts receive an opaque table surface; functional card dragging and admission-to-round wiring apply to the existing Ronda practice. Other six games remain previews.

## Implemented local policy, proposed for product review

These timings and replacement choices are **proposals**, not Moroccan card-game rules or an online service:

- Game capacity is2or4. Owner and accepted room members can invite a present fixture into an available chair. One pending invitation reserves one chair and one target; consent, expiry and inviter role/presence are checked again at acceptance. Full, already occupied, queued or reserved chairs reject another join. Invitations expire after60seconds and can be declined or cancelled before acceptance. History is bounded to40 entries.
- Microphones have a separate ten-seat roster. Owner can invite a spectator; recipient consent is required. An accepted room member/owner can still take an available mic directly through its circle. A game invitation never grants mic or room membership; a mic invitation never grants a game chair. Publisher mute and listener Room Mute are separate states.
- The footer microphone never joins/leaves a chair or changes permission. While seated it toggles only the local publisher mute flag; outside a mic chair it explains that a chair is required. New mic joins are muted by default. Leaving a mic remains an explicit action in the seat sheet.
- A four-seat local lobby opens with P1/P2 fixtures and two empty chairs. Accept two invitations, or explicitly fill vacant chairs with practice computers, then the owner starts. Recipient responses in this one-client preview are explicitly labelled simulations; other game seats are played by the local computer. No invitation is delivered to another account.
- During a round, voluntary departure leaves the chair controlled by the computer until that round ends. Accepted replacement is queued; it receives the seat at the next round boundary, never the departed player's active private hand. Existing team scores remain team scores. A queued recipient can leave the queue. No coins, ranking or settlement change.
- A simulated disconnection reserves the same identity/chair for30seconds. Timely reconnect restores that reservation; expiry releases it and the same round-boundary replacement policy applies. The local model checks time on commands/view refresh. It is not network detection, a reconnect transport, a background presence timer or durable reservation.
- Leaving a game does not delete the owned room. Keep preserves the session. X/Exit ends local room presence and releases the local game/mic seat. Room ownership is independent of game-chair occupancy.

## Implementation and gesture acceptance

`SeatRoster.cs` is engine-independent admission policy in `Jalsa.Rules.Sessions`, separate from Ronda card/scoring rules and transport. It uses explicit actor IDs, provisioned presence/member snapshots and caller-supplied monotonic milliseconds. The future trusted host must resolve authenticated actors, own the clock, serialize commands, persist outcomes and enforce cross-client visibility. In-memory checks do not establish server security or distributed idempotency.

`RoomSeats.cs` wires session-only fixture rosters and recipient preview sheets. Spectator rows and mic participants open actions; empty game chairs open eligible spectator/mic participants. Current-player cards remain allowlisted to the local seat; an absent/disconnected local player sees the public projection while the computer covers it. `RondaPracticeSession.PlayComputer(includeLocalSeat)` supports that explicit local spectator fallback using only the current actor's observation.

`RondaFelt` covers the whole table, including player groups, own fan and controls; opaque surfaces prevent the garden showing between game elements. `RondaCardDrag.cs` captures one pointer, shows a live face ghost, highlights valid drop area, and issues one existing domain command on release. Tap only selects. Outside release, cancellation, capture loss, overlay, navigation, disable or stale revision returns/removes the drag without a move. Actual keyboard Enter on a focused card is an alternative; no touch Play button remains. Community cards and the private fan stay in separate layout areas within the same enclosing felt.

## Evidence

**PASS:** source binding and actual Unity6000.3.29f1 compilation; [46 independent rule/practice/admission groups](backend/ronda-practice-test-result.json), including500 complete deterministic rounds/18000 replay commands. Admission cases cover roles/presence, consent, duplicate reservation/acceptance, cancellation/decline/expiry, full-table capacity, queued replacement, grace/late reconnect, game/mic separation and bounded history. An initial null-identity departure bug was caught and corrected.

**PASS:** [118 native captures / 112 local UI checks](ui-evidence/verification-result.json), Darija/French/English and360/390/430 logical widths. Includes table containment, valid/outside/cancelled/stale drags, navigation/sheet cleanup, keyboard alternative, round continuation, four-seat lobby consent/start/full rejection, membership gates, independent mute, spectator-to-mic consent and replacement promotion. Local departure/disconnection hides the private hand; computer takeover and timely reconnect are checked. Starting, restarting and changing game capacity require the owner. The practice continuation fixture explicitly selects the owned room. The Arabic lobby count has a separate LTR numeric label.

Visually reviewed [opaque Ronda table](ui-evidence/Darija-Ronda-390.png), [drag in progress](ui-evidence/Darija-Ronda-DragHold-390.png), [two vacant chairs at360](ui-evidence/Darija-Ronda-LobbyFour-360.png), [game consent](ui-evidence/Darija-Ronda-GameInviteReply-390.png), [mic consent](ui-evidence/Darija-Ronda-MicInviteReply-390.png), [queued replacement](ui-evidence/Darija-Ronda-ReplacementQueued-390.png), French/English lobby and all seven table surfaces. The garden and40 supplied card PNGs remain unchanged.

**NOT TESTED:** physical touch/hit-testing, simultaneous real touch pointers, software keyboard/IME, screen readers/cutouts, device performance/export/IL2CPP, SDK build/NUnit, network invitations/audio/rejoin, durable concurrency/idempotency, host migration, auth or economy. Synthetic Editor events verify handlers, not a phone experience. No service, SDK or paid integration was added.

## Next task

User review of the enclosing table, drag experience and proposed seat policy; then actual Android touch/hit-testing, keyboard and resource/build verification. Online reservations/notifications/audio and their authority/reconnect policies remain deferred.
