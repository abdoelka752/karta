# Backend application foundation

First implemented slice: `Jalsa.Application/Matches/InMemoryRondaMatch.cs`. Pure application boundary around the existing shared Ronda rules; no Unity reference, transport, database or new dependency. SDK project targets netstandard2.1; production host target remains .NET10 LTS. The pinned local SDK builds these libraries and net10 executable specifications; Unity tools remain separate. No production host is implemented.

A future host must authenticate callers and pass its verified actor ID separately from PlayCardRequest. Implement IMatchAccessPolicy against current authorized match/room access. Never bind the actor parameter or seat roster directly from request JSON. IDs and rosters are trusted server configuration; prepared deck/dealer come from future server-owned opening/entropy, never the client. No authentication is implemented here. CanAccess must be fast, thread-safe and side-effect-free; do not call a network/database while the match lock is held.

The session owns one finite round and immutable seat mapping. A per-instance lock serializes reads/commands in one process. Actor-scoped in-round retry/conflict/revision handling reuses the existing engine; duplicate replies retain original committed revision. Fetch a separate authorized snapshot for current state. Revocation is checked before duplicate execution. Players receive only their own hand; authorized observers receive no hand. No raw round/state/deck object is exposed.

This does not implement durable idempotency, multi-host coordination, restart/reconnect recovery, a bounded server request mailbox, rate limiting, auth tokens, authoritative shuffle, match rotation, database transactions/outbox, wallets, voice, deployment or HTTP endpoints. Do not wire it as a production service. The recovery seam below is now implemented; a durable provider and verified local API adapter remain next.

Run `powershell -File tooling/test-application.ps1` for executable application tests and `powershell -File tooling/test-rules.ps1` for existing rules regression. No package restore or install is performed.

## Local .NET SDK

SDK 10.0.404 is pinned by global.json. On Windows x64 run `powershell -ExecutionPolicy Bypass -File tooling/setup-dotnet.ps1` from the project root. The official Microsoft ZIP is SHA512 checked. SDK, CLI home, NuGet cache and build output stay under ignored .tools; no machine PATH, Unity toolchain or system execution-policy changes.

Build and run both executable suites:

```powershell
powershell -ExecutionPolicy Bypass -File tooling/test-backend-sdk.ps1
```

Inspect with `powershell -File tooling/dotnet.ps1 --info`. Use this wrapper instead of system dotnet. For manual builds pass `--artifacts-path .tools/artifacts` to keep generated C#/DLLs outside Unity's local rules package. Process environment variables are restored afterwards. Evidence: planning/backend/sdk-test-result.json. These are console specifications, not test-adapter discovery. Older Roslyn runners remain fallback checks.

## Recoverable command boundary (122)

`RecoverableRondaMatch` loads a consistent server-only `StoredRondaMatch`, validates its schema/ruleset and accepted history, then rehydrates the existing rule engine. Current authorization governs new commands and filtered reads; historical accepted plays can be replayed even if an old actor is now revoked. No recovery access escapes the reconstructed owner.

`IRondaMatchStore.TryCommit` must compare the expected generation and atomically persist the immutable definition/history, accepted result and corresponding outbox invalidation. A failed comparison writes nothing; coordinator reload/re-evaluation is bounded to three attempts. Existing retries return the original accepted revision before stale checks. Exceptions around commit have an unknown outcome: query/retry the same command ID, never invent a new one.

The stored definition/deck/actors/history are private server persistence records, not transport DTOs or log content. Only `MatchChanged` (match ID, revision, stable event ID) may be delivered as invalidation; recipients must fetch a newly authorized filtered snapshot. Match IDs must never be reused. Outbox relay/ack retention, provider transactions/constraints, authorization-revision races and restart recovery on real storage remain unimplemented.

The conformance store exists only in tests and stays in memory. Coordinator replacement/fault injection tests demonstrate the contract, not process-crash/disk durability or multi-host database correctness. One round has at most36 accepted plays; replay is bounded, not a throughput benchmark. There is no external service, wallet, HTTP endpoint or new package in this stage.


## Local durable adapter (123)

Jalsa.Infrastructure.Sqlite now implements the atomic store contract on real local SQLite files. See its README and `planning/123-local-sqlite-persistence.md`; run `powershell -ExecutionPolicy Bypass -File tooling/test-sqlite.ps1`. This server-only native dependency stays outside Unity. Actual reopen/independent-process/abrupt-writer tests now pass; power-loss/production/PostgreSQL/network/auth/outbox delivery remain unverified. Next: loopback HTTP adapter with explicit trusted test identity, input/privacy/error contracts and integration tests; no public/auth-service claim.


## Loopback HTTP (124)

Jalsa.LocalApi now exposes strict local command/query contracts over the existing SQLite store. Run `powershell -ExecutionPolicy Bypass -File tooling/run-local-api.ps1 -SeedDemo`; test with `powershell -ExecutionPolicy Bypass -File tooling/test-http.ps1`. See its README for demo selectors/routes and124for actual evidence. Explicit synthetic sessions are not real authentication; host is127.0.0.1only, no public mode. Unity UI/transport remain unchanged. Next typed client and safe pending-command/reconnect handling.


## Typed client prototype (125)

Standalone `client/Jalsa.Client` consumes this local API with immutable public DTOs and explicit pending-command/session handling. Run `powershell -ExecutionPolicy Bypass -File tooling/test-client.ps1`. See its README/125report. net10proof only: not loaded into Unity; no client-process durable queue/real auth/public endpoint. API/domain/SQLite source stays unchanged.
