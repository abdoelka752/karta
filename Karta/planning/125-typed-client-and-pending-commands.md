# BACKEND-125 - typed local client and pending commands

2026-12-04. User continues after124. Deliverable: isolated typed transport/session prototype and executable client integration tests against real Kestrel+SQLite. No Unity/UI/art, backend/domain/SQLite/API source or dependency changes. No public service, real auth, Android or automatic offline flush.

## Construction

New client/Jalsa.Client targets net10and references framework only, not server/rules/storage. Immutable PlayIntent has six protocol fields, no actor/seat/deck/score; UUID created once before I/O. Public snapshot DTO copies readonly arrays; strict protocol/match/rules/schema/duplicate/card bounds. Snapshot pending-hit card bundle uses the full40card bound rather than assuming a small hit count bounds captured cards. Server remains rule authority.

LoopbackRondaTransport fixes origin127.0.0.1and synthetic selector for its lifetime, pooled HttpClient, no proxy/redirect or generic retry middleware. Application code sends once per explicit operation; underlying connection handling is not an exactly-once network guarantee.16KiB/depth8response cap, explicit schema/type/range checks, versioned original-revision acknowledgements. Header/request timeout8seconds, separate body deadline8seconds, connect3seconds. No metrics/latency claims from these proposed bounds. Bounded safe error codes; no raw private payload/selector logging.

RondaClientSession fixes session scope label/match/supported ruleset. One nonqueued operation, one immutable pending intent. Ambiguous failure/cancel retains pending; definite rejection clears it and requires a fresh view. Acknowledgement clears pending, never fabricates board/score/hand updates. GET can refresh state but never attributes a committed move to the pending ID. Accepted duplicate revision may be older than current view without lowering the snapshot high-water mark. Retry-After gates explicit operations using monotonic time; no background retry or autonomous reconnect loop.

Close clears local private references and invalidates late completions. It cannot undo an accepted server move and does not necessarily stop in-flight I/O. New account/room needs a new context/transport, dropping old captured views.401/404access loss clears private state and disables current context. Pending is process-memory only, not durable client storage. See [module guide](../client/Jalsa.Client/README.md).

## Verification

PASS23focused client groups, locked Release0warnings/0errors: [result](backend/client-test-result.json), [source/preservation](backend/client-preservation.json). Real Kestrel sockets and real SQLite files; same-origin server restart while retaining client context/intent. Loss/cancellation/malformed response after ACTUAL server commit, exact-byte retry identity, snapshot after another actor's later move, no automatic resend, duplicate-input Busy/no new ID, monotonic retry cooldown, actual429hint, definitive rejection, access loss, safe Close/late view/late ACK, observer isolation, response header/body deadline, malformed/unknown/duplicate/oversize response rejection, redirect refusal and36move two-actor round through typed snapshots. Explicit handler/clock faults simulate boundary failures; no packet-loss/mobile claim.

Initial standalone/client/test builds PASS. Source review broadened pending-hit bundle bound to40cards before final suite; no server rule changed or test weakened. Final23PASS on first full executable client suite. Existing123/124standalone suites and500round replay evidence are historical unchanged-source evidence, not rerun or recounted as new125tests. Tests do not export raw pending bodies/selectors/private snapshots.

## Research and limits

Official HttpClient lifetime guidance, unsafe POST retry warning and ResponseHeadersRead body-timeout semantics recorded in14-engineering-research/backend research. No new NuGet package: test lock preserves existing SQLite10.0.15/PCLRaw2.1.13graph. net10is a desktop protocol/lifecycle proof, NOT Unity Mono/IL2CPP/AOT compatibility. No production auth/session issuance/TLS/WAN/public deployment, secure credential storage, client-process recovery, realtime subscription, background audio, device/UI/Android validation or performance benchmark.

Next bounded slice: portable client contracts/controller compatible with existing Unity target, plus Unity-native transport/lifecycle adapter and focused editor-local tests. Research existing serialization/tooling first; preserve accepted UI and do not import net10/server/native SQLite assemblies into Assets. Android/APK and public identity/hosting remain separate.
