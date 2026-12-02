# لوبي الطابلة والكراسي فالزوايا — 2026-11-30

## Delivered slice

Implements the local lobby/renderer slice from [plan39](39-table-lobby-and-game-modes.md), preserving the garden, original icons/card faces, room identity, private-chat gates, floating session and ten-person room-capacity decision. No backend, real voice permission, audio stream or invitation delivery was added.

Room entry shows four vacant physical corners and seven game choices inside the enclosing table. Selecting a game preserves people and does not start/deal. The old ten-mic strip is removed from the main table view; guest microphone previews remain in Tools and never count as game participants. A seated player's circle includes its own mute indicator. Footer mute changes only the local mute state, independently of seat occupancy and listener mute.

Physical corners are fixed across languages:0 bottom-right,1 top-right,2 top-left,3 bottom-left. A duel compacts the participating identities into0/2 without changing who owns each engine hand. Three/four-player views retain their selected corner mapping. Teams use opposite engine seats0+2 and1+3. Community cards, hidden backs, the private fan, top controls and bottom labels have separate space inside the opaque surface.

## Start, consent and mode gates

`Sessions.TableLobby` and `GameModeCatalog` are pure C# boundaries separate from card/scoring rules. A proposal snapshots game, mode, participants, physical-corner mapping and roster revision. Each participant agrees; the owner starts once. A changed roster, disconnection, removed presence, changed game or pending invitation invalidates/blocks starting. The UI explicitly labels other people's agreement as a local simulation. No fake recipient delivery or persisted readiness is claimed.

The per-game matrix is explicit: Parchisi2 duel/3 individuals/4 teams or individuals; Hez2 2/3/4 individuals; Ronda2 duel/3 individual preview/4 teams; Touti4 teams; Quinza provisionally2; chess/international draughts2. Only Parchisi4 offers the two-mode picker. A game restricted to two exposes the two diagonal vacancies; existing excess occupants remain visible so selecting a game cannot silently evict them. They must resolve seating before Start. Unknown games/counts/modes reject starting.

Only Ronda2/4 uses the existing practice engine. Other valid combinations open a labelled table/mode preview, including Ronda3; they do not call a two-player engine under a three-player label. Three-player Ronda rules, Parchisi board-map/engine and the other five engines remain deferred. This is a local policy/catalog, not a claim that every regional version shares these rules.

`RondaPracticeSession.LocalSeat` identifies the local engine actor explicitly (or-1 for a moderator observing). Its player projection and Play command use that actor; the practice computer skips that actor unless covering absence. Unity checks the current roster identity before exposing the hand. Session and round-boundary bookkeeping live on each preview room. A different room cannot reuse the previous room's hand/round. Explicit Return to game selection stops practice without rewards and reconstructs the seated identities in the lobby. Keep/restore preserves the current session; exit retains the existing departure policy.

## Evidence and limits

Source binding and logic tests pass: [54 executable groups](backend/ronda-practice-test-result.json), including500 deterministic rounds/18000 replay commands. Eight new groups cover the seven-game mode matrix, empty entry, owner selection, individual consent, stale/double starts, incompatible counts, pending reservations, fixed identity mapping and nonzero/observer local practice seats. Source hashes match the tested rules tree. This is not SDK build/NUnit/IL2CPP or an online-authority proof.

**PASS:** actual Unity6000.3.29f1 compilation and [134 native captures /134 checks](ui-evidence/verification-result.json), with Darija/French/English and360/390/430 samples. The fresh [native report](ui-evidence/unity-ui-review.json) was produced after the final source/layout changes with no errors. The harness writes RUNNING before capture so an interrupted review cannot retain an older PASS as current evidence.

Visually reviewed the [empty lobby](ui-evidence/Darija-LiveRoom-390.png), [French three-player lobby](ui-evidence/French-LiveRoom-TableThree-390.png), [English mode choice](ui-evidence/English-LiveRoom-TableModes-390.png), [four-player team preview](ui-evidence/Darija-LiveRoom-TableTeams-390.png), [four-corner Ronda at360](ui-evidence/Darija-Ronda-FourPlayers-360.png), [local seat-one hand](ui-evidence/Darija-Ronda-TableRondaSeatOne-390.png), and all seven table layouts. Geometry checks also reject a board overlapping a corner avatar. Forty unchanged supplied card faces and the19 original reference image hashes remain verified.

The native additions exercise empty entry, selection without starting, self seating/mute, invitation consent, diagonal duel, three-player preview, four-player mode choice, each chosen Parchisi mode, Hez2 individual gating, Touti/chess count gates, stale consent, Ronda seat-one drag, return to lobby, visitor restrictions, pending reservations, legal opposite-chair invitations, Ronda3 engine separation, guest voice separation and per-room private-hand restoration. Home practice obeys the existing one-room switch confirmation and cannot replace a running agreed match; practice mode/restart controls are disabled until returning to game selection. Capture geometry checks include physical corner placement, table containment and game-grid/count separation.

Issues caught during verification: Unity rejected a CSS-style recursive `:not(...)` selector, replaced with a simple room-scoped class selector; the initial flex grid could shrink beneath its last tile or over-expand when shrinking was disabled. It now has a fixed three-row height inside an inset central band, and native geometry rejects tile/count overlap or escape. Preview headings/actions and bottom-seat hidden backs were moved to keep clear of corner avatars. A capture fixture initially entered Ronda before its lobby proposal; it now follows the actual lobby/start path.

**NOT TESTED:** real touch/multitouch, software keyboard/IME, OS gesture conflicts/cutouts, screen readers, phone performance/export/IL2CPP, real audio or permission requests, distributed admission/idempotency, rejoin transport, auth, durable storage or economy. Editor pointer/keyboard events and geometry do not establish a phone experience. No new SDK or paid service.

## Next bounded task

User visual review of the lobby/corners/mode picker, then actual Android touch, private-card hit targets, input/gesture, export and resource verification in the same project. Ronda3 can follow as a separate explicit rules extension; do not automatically expand this slice into seven engines, online services or economy.
