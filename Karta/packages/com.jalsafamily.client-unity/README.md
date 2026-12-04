# Unity loopback client (explicit local testing only)

Native UnityWebRequest adapter for the portable core. Local UPM packages are registered in the existing Unity project. Newtonsoft Json3.2.2 is an explicit dependency, matching the already installed Unity package; no desktop net10/server/SQLite DLL goes into Assets.

`UnityLoopbackRondaTransport` accepts only a literal HTTP127.0.0.1 root endpoint and bounded synthetic selector. No production identity or public endpoint mode. Construct/Tick/Dispose on the owning Unity main thread. Read/Play may enqueue from worker threads; Tick owns every Unity operation, including Abort. The bounded dispatch queue holds at most4operations and never replays failed commands. RondaClientSession still rejects duplicate user input instead of queuing it.

Every response is capped at16KiB while streaming. A monotonic total deadline includes response consumption; cancellation is polled on the main thread. Redirects are disabled. Explicit strict JSON syntax, duplicate/exact-field checks, strict UTF8/Unicode and typed primitive reads prevent Json.NET coercion/extensions or polymorphic DTO activation. Protocol decoding is separate from Unity request machinery. Retry-After is bounded to1day; only the session controller authorizes explicit same-intent retries. No automatic command resend, optimistic board mutation or pending persistence.

`LocalRondaConnection` is an opt-in composition component. OpenLocalTestOnly creates a fresh scoped session/transport; Update pumps requests. Close/OnDisable/OnDestroy closes private publication before disposing requests. It never connects automatically and is not attached to existing scenes. Put it on a session host that stays alive when the room view is minimized; hiding a visual panel must not close the kept room. Explicitly close on leave/account change and discard previously captured private snapshots. UI work must resume on Unity's main thread after awaiting controller operations.

Existing local practice remains the normal game path. The adapter is one-round Ronda protocol plumbing, not matchmaking, authentication, multiplayer launch, realtime subscriptions, chat/voice, payments or an offline queue.

## Engineering verification

`tooling/check-unity-client.ps1` checks source binding. `tooling/test-unity-protocol.ps1` runs the actual linked wire codec with the installed Unity Newtonsoft library on the desktop SDK, including deterministic syntax mutations. It does not execute Unity requests.

`tooling/test-unity-client.ps1` builds the local API and starts test-owned loopback API/fault fixture processes, then the SAME existing project in one hidden batch editor. It refuses to launch if an editor is already running. The explicit menu `Jalsa Family/Engineering/Run explicit local client probe` can be used inside the existing editor after preparing the ignored request/config and owned fixtures. The request lives in `.tools/unity-client-probe.request.json`, because Unity clears Temp on startup. Every process started by the runner is stopped in finally; diagnostics/private fixture DBs stay ignored under `.tools/unity-client-runs/`. `-SkipApiBuild` is only for rerunning an already verified unchanged API build.

No player build, IL2CPP/AOT, Android, device network/performance, native keyboard, screen layout or OS background behavior is claimed. No visual assets or scene settings are changed by the probe.
