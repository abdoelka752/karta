# Local SQLite persistence adapter

Server-side .NET10 adapter for IRondaMatchStore; never add this native dependency or database to the Unity client. Microsoft.Data.Sqlite10.0.15 is pinned on the existing10LTS line; packages.lock.json records all transitive versions/content hashes. This local adapter does not select the production database or provide authentication.

Create SqliteRondaMatchStore with an absolute private local file path, then TryCreate a trusted prepared StoredRondaMatch with an empty journal. Existing match IDs are never replaced/reused. Load and TryCommit implement the122contract. Use RecoverableRondaMatch for commands and filtered reads; storage records must never become HTTP response DTOs.

Schema1: matches(snapshot/generation), commands(unique match+actor+command and unique match+revision), outbox(unique event ID/revision, foreign key to command). Strict bounded JSON stores only explicit primitive DTOs with unknown fields rejected, pinned schema/ruleset and deterministic history validation. Result is the original Applied revision. Each append uses an immediate transaction, validates the existing consistent snapshot and immutable definition/history prefix, then commits command/result index, outbox and state together. Rejected/stale CAS does not write. Outbox retains the entire finite round; no relay/ack/deletion API yet.

Connections are separate/private, pooling disabled, foreign keys enabled, synchronous=FULL and finite3second SQLite command/default lock timeout. Native engine tested3.53.3 with rollback-journal defaults. Busy/IO/commit exceptions are not reported as success: outcome may be unknown; retry/query the SAME command ID. No unbounded outer retry, network-share support, throughput target or power-loss guarantee is claimed. Normal coordinator CAS reloads are bounded to3.

The file and its journal contain private prepared deck/hand history in plaintext. Keep them in server-private storage outside Assets/Resources/version control; tests use ignored .tools/cli-home/sqlite-specs. No real user data is used. Production encryption/access/backups/retention/migration/authorization revision controls remain separate work.

Run from the project root:

```powershell
powershell -ExecutionPolicy Bypass -File tooling/test-sqlite.ps1
powershell -ExecutionPolicy Bypass -File tooling/test-backend-sdk.ps1
```

SQLite runner uses locked restore and tests local reopen,8independent connection writers,2independent process writers, abrupt process termination inside actual provider transactions/after commit, rollback on a failing outbox insert, unique constraints, privacy and full-round reopen. Internal fault callbacks are friend-test-only; no runtime/client switch enables them. See planning/123-local-sqlite-persistence.md. No public host or external DB service is started.
