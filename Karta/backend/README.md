# Backend application foundation

First implemented slice: `Jalsa.Application/Matches/InMemoryRondaMatch.cs`. Pure application boundary around the existing shared Ronda rules; no Unity reference, transport, database or new dependency. SDK project targets netstandard2.1; production host target remains .NET10 LTS. The pinned local SDK builds these libraries and net10 executable specifications; Unity tools remain separate. No production host is implemented.

A future host must authenticate callers and pass its verified actor ID separately from PlayCardRequest. Implement IMatchAccessPolicy against current authorized match/room access. Never bind the actor parameter or seat roster directly from request JSON. IDs and rosters are trusted server configuration; prepared deck/dealer come from future server-owned opening/entropy, never the client. No authentication is implemented here. CanAccess must be fast, thread-safe and side-effect-free; do not call a network/database while the match lock is held.

The session owns one finite round and immutable seat mapping. A per-instance lock serializes reads/commands in one process. Actor-scoped in-round retry/conflict/revision handling reuses the existing engine; duplicate replies retain original committed revision. Fetch a separate authorized snapshot for current state. Revocation is checked before duplicate execution. Players receive only their own hand; authorized observers receive no hand. No raw round/state/deck object is exposed.

This does not implement durable idempotency, multi-host coordination, restart/reconnect recovery, a bounded server request mailbox, rate limiting, auth tokens, authoritative shuffle, match rotation, database transactions/outbox, wallets, voice, deployment or HTTP endpoints. Do not wire it as a production service. Next slice: explicit host/durable command-store contracts and local API transport with verified actor adapter, using the supported local SDK.

Run `powershell -File tooling/test-application.ps1` for executable application tests and `powershell -File tooling/test-rules.ps1` for existing rules regression. No package restore or install is performed.

## Local .NET SDK

SDK 10.0.404 is pinned by global.json. On Windows x64 run `powershell -ExecutionPolicy Bypass -File tooling/setup-dotnet.ps1` from the project root. The official Microsoft ZIP is SHA512 checked. SDK, CLI home, NuGet cache and build output stay under ignored .tools; no machine PATH, Unity toolchain or system execution-policy changes.

Build and run both executable suites:

```powershell
powershell -ExecutionPolicy Bypass -File tooling/test-backend-sdk.ps1
```

Inspect with `powershell -File tooling/dotnet.ps1 --info`. Use this wrapper instead of system dotnet. For manual builds pass `--artifacts-path .tools/artifacts` to keep generated C#/DLLs outside Unity's local rules package. Process environment variables are restored afterwards. Evidence: planning/backend/sdk-test-result.json. These are console specifications, not test-adapter discovery. Older Roslyn runners remain fallback checks.