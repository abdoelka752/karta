# Desktop loopback adapter and portable client core

The public contracts, immutable snapshots and session controller now live in `packages/com.jalsafamily.client-core` (netstandard2.1, C#9). This net10 project references that single source assembly and retains only the desktop HttpClient/System.Text.Json adapter. Do not import its net10 DLL or server libraries into Unity. The local UPM core package is registered alongside the separate Unity-native loopback transport in com.jalsafamily.client-unity; existing gameplay remains on local practice.

`IClientClock` supplies monotonic elapsed time plus a UTC display hint. The default uses Stopwatch; testing clocks must preserve monotonic elapsed time independently of wall-clock adjustments. This replaces the .NET10-only TimeProvider constructor parameter.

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
