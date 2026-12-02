# Jalsa rules 0.1.0

One pure C#9 source tree, consumed by local Unity UPM and a netstandard2.1 SDK project. No Unity, transport, serialization, audio, persistence or economy dependency.

Latest slice: [table lobby and corner seats](../../planning/40-table-lobby-and-corner-seats.md). `TableLobby` snapshots mode, participants and corner mapping and requires individual agreement before a single owner start. `GameModeCatalog` separates documented modes from implemented engines. Fifty-four executable groups pass, including explicit nonzero/observer `RondaPracticeSession.LocalSeat` projection and commands. Trusted actor/presence/time inputs and local simulation remain separate from real server authority; Ronda3 is not an implemented engine.

Current slice: deterministic Ronda rounds using `jalsa-ronda-0.1`, explicit opening replacement, and a separate offline two/four-seat practice host. See [implementation/evidence/limits](../../planning/36-ronda-seats-and-room-cleanup.md).

Latest bounded extension: [table dragging and seat admission](../../planning/38-enclosed-table-drag-and-seats.md). `Sessions.SeatRoster` separates game/mic admission, reserved invitations, consent, expiry, reconnect grace and next-round replacement from card rules. It accepts trusted actor/presence/member/time inputs; a future host must authenticate, serialize and persist them. This is local policy evidence, not an online room service. Forty-six executable groups now pass. The optional practice computer takeover of seat0 is used only when the local player is observing; it does not expose other hands.

The owning trusted application supplies a legal prepared permutation and dealer to `RondaRound.Start`. Public commands contain no score or capture result. `Execute(trustedSeat, command)` validates turn, ownership, ruleset and revision, and deduplicates accepted commands for this in-memory round. Use one serialized owner; the caller resolves the trusted seat from its verified session. This library is not authentication, durable idempotency, concurrency handling or a network boundary.

Only `SpectatorView` and `ViewForSeat(trustedSeat)` project state to readers. Never serialize the internal state or route arbitrary client seat requests to the trusted projection API.

`RondaOpening.Prepare` repairs only offending opening cards, preserving dealt hands, recording replacement permutations and validating card conservation. `Practice.RondaPracticeSession` provides two or four seats, one local player and one/three computers, with score/dealer continuity across rounds. Every computer reads only its own observation. Its seededSystem.Random and simple greedy policy are exclusively for practice. Unity consumes player/public projections and issues domain commands.

Online entropy, clocks, persistence, network host and strong bots remain deferred. Trusted fixture/replay permutations and explicit initial dealers can be supplied for reproducible local reviews; never expose those constructors as client-authoritative online actions.

Run `./tooling/test-rules.ps1` at repository root for the installed compiler/runtime fallback; evidence is `planning/backend/ronda-practice-test-result.json`. It invalidates earlier PASS evidence before execution. SDK builds and NUnit discovery have not run. Outputs stay under `tooling/rules-build`, outside the Unity-imported package; the SDK props apply the same output separation.
