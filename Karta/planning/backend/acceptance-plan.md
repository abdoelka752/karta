## Typed client evidence -2026-12-04

125verifies23focused client groups against real loopback API/SQLite plus explicit injected faults: unknown-outcome same-ID/body resolution, same-origin host restart, late-result/session isolation, bounded decoding/deadlines, rate hint, readonly view and36move typed round. No Unity/AOT/mobile/client-process persistence, production identity/TLS/WAN, background/realtime or performance gate passed. See ../125-typed-client-and-pending-commands.md; existing server suites are unchanged-source historical evidence.

## Loopback HTTP evidence -2026-12-04

124verifies22actual local Kestrel/CLI+SQLite integration groups: private views, strict malformed/oversize body rejection, version/retry/conflict/restart semantics, bounded errors and synthetic session/rate/revocation behavior. This is NOT production auth/TLS/WAN, Unity/AOT, public hosting or load proof. Domain/SQLite source unchanged;123evidence remains historical. See ../124-local-http-api.md; next typed client retry/reconnect boundary.

## Local persistence evidence -2026-12-04

123verifies a local SQLite provider: actual disk reopen, independent process/connection races, killed writer rollback/commit recovery, SQL uniqueness/outbox rollback and integrity.20groups PASS alongside39application/68rules. This advances S02/S03/S04/S11locally only; production DB/Postgres, power-loss/backup/restore, identity/authorization-revision atomicity, relay, hosting and network gates remain open. See ../123-local-sqlite-persistence.md.

## Implemented evidence refresh -2026-12-04

121 verifies real SDK builds;122 adds tested recovery/store contracts (39application groups,68rules groups), with a memory-only conformance adapter. Historical SDK/L01 gaps below are not current. S02/S03/S04/S11 have bounded in-memory/coordinator-replacement evidence only; real provider transactions, process restart, outbox delivery and hosting gates remain open. See ../122-recoverable-command-contract.md; no production durability claim.

# Logic/backend acceptance and measurement plan

2026-11-30. Proposed checks, not executed tests. Related [architecture](../33-backend-and-logic.md), [primary-source register](research.md), [rule coverage and gaps](../rules/batch-review.md). Existing UI88captures/66checks do not validate any server behavior below.

## Command and recovery contract — no API endpoints implemented

A future command envelope carries protocolVersion, commandId, matchId, rulesetVersion, expectedRevision and a concrete bounded payload. Actor identity comes from a verified session, never a client-supplied playerId. Client clock, balances, winners, shuffled decks and dice outcomes are not authoritative inputs.

1. Verify session, object/action authorization, payload schema/size and rate budget.
2. Look up a durable command result scoped to actor+match+commandId. A repeat with the same canonical payload fingerprint returns its committed result; the same ID with different content is rejected. Duplicate lookup precedes stale-revision rejection for a legitimate retry.
3. Serialize accepted work per match using a bounded mailbox. Verify DB revision/ownership before committing; memory synchronization alone cannot protect two hosts.
4. Validate rule state/seat/turn and the pinned ruleset. Resolve server entropy only after validation. Apply a deterministic transition with an injected clock/outcome; never use client animation completion as evidence.
5. In one short transaction persist the state/revision, command result, required ledger effects and outbox records. Financial operations use distinct unique business-operation IDs, constraints and locks/conditional updates. On conflict return an explicit stale/retry result; bounded transaction retries must not become extra rolls or payments.
6. Publish only after commit, projecting events/snapshots separately for each authorized recipient. Public broadcast must never contain the full state or rely on a UI hidden flag to conceal hands.

Delivery is at-least-once with deduplication; no exactly-once network guarantee. Outbox messages can repeat and receivers deduplicate by event ID/revision. Initial durable design can store each small turn snapshot plus a private audit of resolved outcomes; full event sourcing is not required.

Reconnect sends last seen revision and resumes a verified session. Server authenticates and rechecks current permissions, then returns authorized deltas or a fresh filtered snapshot if the retained window is unavailable. A gap, unknown schema or old ruleset is explicit. Do not blindly flush queued moves after reconnect: query a committed command result or restore state, then submit a still-legal intent. Clear old subscriptions and queued work on account/room switch. Hidden-state persistence and backup access are server-only; no hands/seeds in diagnostic logs.

Timekeeping uses a server monotonic elapsed clock during execution and persisted UTC deadlines for restart recovery. Client countdown is an estimate synchronized to the server. Deadline adjudication and a move near expiry must share the same serialization/revision boundary. Grace-period lengths, forfeits, draws and bot takeover still follow the unresolved product decisions; this document does not choose them.

## Security/correctness scenarios

| ID | Scenario | Required result |
| --- | --- | --- |
| S01 | User changes match/room/conversation ID to another user's object | Access denied for command, query, history and subscription; no data leaked in error details. |
| S02 | Two move commands race from the same seat or device sessions | At most one transition for the expected revision; loser gets recoverable stale status. |
| S03 | Accepted command is retransmitted after response loss or server restart | Same committed result; no extra card draw, die roll, turn, debit or reward. |
| S04 | A duplicate ID has a different payload/account | Reject conflict; no cross-account cache lookup or overwrite. |
| S05 | Client submits another hand, score, future RNG or winner | Reject untrusted fields; rules/state remain server authoritative. |
| S06 | Player becomes spectator, blocked, unjoined or loses mic grant on an open connection | Enforce revocation on subsequent reads/messages/subscriptions and active media publishing; room following alone grants no seat/mic/DM. |
| S07 | A friendship or follow disappears during a DM send | Both parties' current block/relationship policy is checked atomically/with a consistent authorization revision at the send decision; later reads follow the approved retention policy. |
| S08 | Simultaneous private-room joins at9/10 participants | One additional unique participant at most; presence and reservations cannot overbook. Permanent ownership is distinct from the active host. |
| S09 | Two matches reserve the same wallet's last coins | All-or-none valid reservations; no negative wallet, partial participant charge, integer overflow or double use of escrow. Lock ordering/retry behavior tested on real Postgres. |
| S10 | Settlement worker crashes before/after commit, then receives duplicate job | Exactly one business settlement; ledger, wallet projection and final match status reconcile. Unknown draw/forfeit policy prevents live settlement. |
| S11 | Server crashes after state commit before fanout | State and command result recover; outbox eventually republishes without duplicate effects. |
| S12 | Oversized/fragmented JSON, deep nesting, invalid UTF8, unknown command kind | Bounded total assembled message and work; reject safely without hanging/crashing the match loop. No arbitrary polymorphic type activation. |
| S13 | Flooded chat/code guesses/reconnect attempts or slow reader | Per-account/object/IP limits as appropriate, bounded queues, fair budgets and explicit retry/backoff; no unbounded allocation or global starvation. |
| S14 | Owner leaves, Keep minimizes or floating X exits | Host handoff does not transfer permanent ownership, change a hidden hand or delete the owned room. X leaves presence and revokes relevant grants; Keep preserves only the authorized session. |
| S15 | Expired/replayed identity or voice token, account switch during reconnect | Deny/refresh through trusted provider; issuer/audience/expiry/key rotation validated. Socket/grant lifetime follows account changes. No provider secret on client. |
| S16 | Low-entropy6-digit invitation code is enumerated | Expiry, scoped attempts, rate limits and rotation; code alone never grants owner/ledger authority. Final deep-link/code policy deferred. |

HTTPS/WSS, standard TLS validation and provider-supported auth are baseline. Persistent tokens eventually use platform secure storage, not plaintext PlayerPrefs. Admin permissions, backup access and redacted logs require their own checks. No custom cryptography, end-to-end-encryption claim or penetration-test/compliance claim is made here.

## Rules and bot tests

- Convert the planned94case IDs to executable tests without changing their expected rule decisions. Record coverage by ruleset/version; unresolved cases remain explicit gaps and are excluded from live modes, not counted as passes.
- Add invariants: deck multiset conserved; no duplicate card ownership; legal seat/turn; score accounting; terminal state cannot accept moves; rejected commands leave state unchanged; exactly two dice where the ruleset requires them.
- Replay captured synthetic inputs/clock/outcomes and require the same canonical state/revision. Keep serializer/schema versions explicit; no dependence on dictionary enumeration or animation frames. Seeds used in tests do not become online public shuffle seeds.
- Test per-seat/spectator projections for every private field. A bot accepts its observation plus legal actions; perturbing an unseen opponent hand must not expose that change through the input contract. Statistical bot strength is a separate experiment, not a rules test.
- Chess includes special moves, repetitions/counters, legal mating potential/terminal positions and chosenFIDEprocedures. Draughts includes maximum capture, multiple capture paths, king/promotion timing and25/16/5counters. Legal rules and AI strength have separate acceptance.
- Uniform bounded RNG range and permutation preservation get deterministic checks. A chi-square-style distribution run is diagnostic only; passing it is not proof of cryptographic security/fairness. Secure entropy uses framework APIs; no time-seeded online shuffle.

## Lag/performance experiment

No universal lag target or CCU capacity is established. The initial budgets below are **proposals to measure**, not passed SLOs:

| Measurement | Initial test budget / scenario |
| --- | --- |
| Server accepted-command service time | p95<=50ms for validation+DBcommit under the stated load; separate queue, handler and DB spans; exclude WAN transit. |
| End-to-end visible acknowledgement | p95<=measured round-trip+100ms in a single-region baseline; also publish p50/p99 and errors. Do not hide reconnects or rejected commands from reports. |
| UI |30fps/33.3ms budget on the chosen low-end phone;60fps/16.7ms stretch target. Profile GC/layout/bot work in an actual player with voice both off and on. |
| Load ramp |10,50,100rooms ×10participants, then only increase if resources permit. Separate generator limits from server capacity; this PC running Unity is not production benchmark hardware. |
| Network conditions | RTT50/150/300ms; jitter0/30/100ms; loss0/1/5%; disconnect5/30/90s; WiFi↔mobile switch; slow reader and server restart. These are simulation conditions, not chosen gameplay timeouts. |
| Message/queue limits | Start with16KiB total assembled application message, JSONdepth16, per-match64pending commands, bounded outbound bytes; tune with legit payloads. Limits must apply across fragments and after upgrade. No silent dropping of accepted commands. |
| Bot budget | Begin with a cancellable node/time budget and measure strength/CPU/allocations; bound transposition-table memory. Never block Unity rendering or the server socket loop during deep search. |

Measure cold/warm path, idle rooms, message fanout, database pool wait, allocations, CPU/memory growth, bandwidth, battery/thermal behavior and authorization failure rates. For text/presence, use batching/coalescing only where semantics permit; an accepted move, settlement or permission revocation is not disposable presence noise. Avoid sending timer or complete-state updates every frame.

Retries use bounded exponential backoff with jitter and respect server retry-after, but non-idempotent operations are not automatically reissued under a new ID. Server ownership/restart and timeout races are fault-injection scenarios. Optimize packet formats, pooling, Burst/Jobs or storage indexes only after identifying a bottleneck; JSON and small snapshots are the initial baseline, not a permanent performance assertion.

## Required gates before external use

| Gate | Evidence required | Current state |
| --- | --- | --- |
| Shared domain | SDK build, executable rule tests, Unity no-engine-reference assembly, deterministic replay | Local Ronda specs/opening repair/practice/Unity consumption PASS; SDK build and network host integration NOT TESTED. See [current evidence](../35-ronda-local-practice-and-table.md). |
| Dependency compatibility | locked restore, advisory audit incl.transitives, license notices, NUnit discovery | NOT TESTED / not installed |
| Database | migrations+rollback strategy, constraints, race/retry cases, restore-from-backup drill | NOT TESTED / not installed |
| Unity transport | Android+iPhoneIL2CPP/AOT/stripping, suspend/resume, TLS failure, account switch, reconnect | NOT TESTED |
| Voice |10participants and simultaneous authorized mics, revoke/kick, echo/headphones, Keep/X, native background mode | NOT TESTED / postponed |
| Hosting | provider/region and egress budget, measuredWANlatency, hard-limit/overage behavior, recovery runbook | NOT SELECTED |
| Public release | approved rule/payout policies, abuse controls and human product/privacy review | NOT READY |

The next deliverable isL01: independent rule package and a tested Ronda contract slice, with the known rules questions recorded. API/service construction is later. No numerical pass in this file can be inferred from a documentation/link check.
