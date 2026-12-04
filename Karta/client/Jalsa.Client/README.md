# Typed local Ronda client boundary

A standalone .NET10client prototype for the124loopback contract. It references only framework libraries: no Unity, rule engine, server application, database, native SQLite or added NuGet package. This assembly is NOT Unity/IL2CPP compatible by assertion; portable contracts/controller and a Unity transport need separate version-matched work before editor/client wiring. No UI/artwork changes here.

- Contracts.cs: immutable six-field PlayIntent, explicit public RondaSnapshot and transport/result types.
- LoopbackRondaTransport.cs: pooled per-instance HttpClient, fixed127.0.0.1origin and explicit synthetic selector. No proxy/redirect following, per-request Authorization, no generic POST retry policy.16KiBresponse cap/depth8, exact/duplicate-checked schemas and validated arrays/versions/identity. Eight-second header/request timeout plus a separate eight-second body deadline; connect timeout3seconds. Limits are local safeguards, not measured performance guarantees.
- RondaClientSession.cs: one fixed non-secret scope label +match+supported ruleset. One immediate operation at a time; duplicate input returns Busy, never queued. Pending intent is created before send and remains unchanged until a definite result, access loss or context Close. Monotonic Retry-After gate; no timer or background/autonomous retry loop.

Usage against the explicitly started demo API:

```csharp
using var transport = new LoopbackRondaTransport(new Uri("http://127.0.0.1:5088/"), "demo-b");
var session = new RondaClientSession("local-demo-B", "demo-match", supportedRuleset, transport);
await session.RefreshAsync();
// Check result/State first. Card choice comes from the current immutable own-hand snapshot.
var outcome = await session.PlayAsync(session.State.Snapshot.OwnHand[0]);
// If State.Pending exists, resolve with RetryPendingAsync using the EXACT stored intent.
// Respect RetryDeferred/RetryNotBefore; do not build a replacement intent or infer success from GET.
```

supportedRuleset is the explicitly supported version supplied by composition, not blindly adopted from a response. All plays still require server validation; local own-hand/terminal checks only prevent invalid interaction. A success acknowledges an original revision, clears the pending intent and requires a fresh snapshot before another move. No optimistic game-state mutation, client deck/shuffle/score authority or hidden-hand data.

| Situation | Behavior |
| --- | --- |
| Timeout/response loss/cancellation after starting POST | Preserve exact pending ID/body; outcome is unknown. No automatic retry. |
| Fresh GET while pending | May refresh authorized state but cannot prove that this command committed; pending still blocks new play. |
| Accepted retry after later moves | Accept original result revision; high-water snapshot revision never decreases. Refresh separately. |
| Definitive rule/schema rejection | Clear pending, require fresh server snapshot/user intent. Never silently reissue with a new ID. |
|429/503|Keep pending and enforce bounded Retry-After via monotonic time before another explicit operation. |
|401/404session/match access loss|Clear private state/pending and disable that context; require a new authorized context. |
| Account/room switch | Close old context, drop old references and create new transport/context; late responses cannot publish into the closed context. |

Cancellation before reservation creates no intent. Cancellation after reservation is conservatively unknown even if bytes never left the client. Close invalidates publication and clears local references; it does not roll back/cancel an already accepted server move or necessarily stop its in-flight network call. Await outstanding work and dispose the transport when its context is no longer used. Consumers must drop previously captured private snapshot references on account switch.

Pending state is memory-only. It survives network/server disconnect in the SAME client process/context, not client-process termination. No credential storage, durable offline queue, automatic reconnect flush, secure auth, TLS/public URL or production session issuance. Public demo selectors remain fixtures. Never log selectors/private snapshots/pending payloads.

Run `powershell -ExecutionPolicy Bypass -File tooling/test-client.ps1` from the project root. Tests combine actual Kestrel+SQLite with explicitly injected loss/cancellation/body/clock faults. Other fixtures and private DBs remain ignored under .tools/cli-home/client-specs. See planning/125-typed-client-and-pending-commands.md for exact evidence and limits.
