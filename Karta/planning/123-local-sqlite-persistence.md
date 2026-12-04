# BACKEND-123 - local SQLite persistence

2026-12-04. User continues after122. One bounded deliverable: actual disk-backed IRondaMatchStore, pinned dependency graph and real transaction/reopen/race/failure verification. UI/art/domain and Unity packages preserved. No cloud, external DB service, paid account, production database selection, HTTP/auth or Android work.

## Implementation

New server-only net10Jalsa.Infrastructure.Sqlite: Microsoft.Data.Sqlite10.0.15, transitive SQLitePCLRaw2.1.13, observed native SQLite3.53.3. Retain10LTS line rather than switching to11just because available. Both infrastructure/test projects have locked dependencies/content hashes. Existing netstandard2.1 application remains provider-independent; only addition is ValidateForStorage, replay validation without exposing round state or granting live access.

Version1SQLite schema has a bounded private snapshot/generation plus actual unique actor/match/command and revision result index, and public-invalidation-only outbox. Immediate write transaction protects CAS and immutable definition/history; command/result index, outbox and state update commit together. Load sees one snapshot transaction and validates schema/ruleset/replay/generation/index/outbox agreement. Unknown DB versions, unversioned nonempty DBs, corrupt payloads/index/outbox and immutable prefix replacements fail closed. Parameterized values; strict explicit primitive JSON, no polymorphic type activation.

Private per-operation connections, FK enabled, pooling disabled, synchronousFULL, finite3second provider timeout. Rejected/stale operations write nothing; commit/IO exceptions retain unknown-outcome semantics and same-command retry. No native dependency or database enters Unity. Full finite outbox retained; acknowledgement/relay not yet implemented.

## Evidence

PASS20SQLite executable groups, locked Release build0warnings/0errors: [result](backend/sqlite-test-result.json). Real files are reopened,8independent connections race same/distinct moves,2separate processes race one command. Actual provider writer is abruptly killed after command insert, before commit and after commit. Precommit cases reopen at0with no command/outbox; postcommit reopens at1and retry does not duplicate. Separate process reads committed state. SQLite integrity_check passes all generated disk DBs.

Also verified failing-outbox SQL trigger rolls back command/state, actual unique constraints, immutable prefix, stale CAS, unknown/corrupt data, revoked actor/private4seat projections and36move round reopening every move. Test DBs contain synthetic fixtures and remain ignored under .tools.

PASS fresh39application groups+68rules/practice groups/500rounds/18000replay moves on pinned .NET10.0.404. [SDK](backend/sdk-test-result.json). [Preservation/source hashes](backend/sqlite-preservation.json). No domain/UI rewrite. No screenshot needed: no visual change.

Initial SQLite run passed15/failed4because child fixture selected deck[3], belonging to the other seat under dealer0distribution. Corrected to deck[0]for playerB; unchanged engine/rule expectations. Then19PASS; final20PASS adds native integrity/version evidence. No failed test silently counted as a pass.

Current NuGet advisory scan direct+transitive reports no known vulnerable dependencies, [audit](backend/sqlite-package-audit.json). Verified actual resolved graph and MIT/Apache2.0package metadata, inventory in adapter THIRD_PARTY_NOTICES.md. Lock files preserve hashes; this is not penetration/compliance proof.

## Limits and next

Tested abrupt process termination is not power-loss, kernel-crash, disk-corruption, backup restore or production durability proof. SQLite is a local single-writer adapter, not evidence for multi-node/Postgres capacity. Database/journals contain private plaintext state and require server-only access. Atomic authorization revision, real auth, migrations/rollback operations, relay/acks/retention, production encryption/backup/observability/performance and public deployment are NOT TESTED/NOT IMPLEMENTED.

Next bounded slice: loopback-only HTTP adapter over this store using explicitly trusted synthetic test identity, strict command/body limits, filtered snapshots, stable error semantics and real HTTP integration tests. No public listener/real identity provider/payment/voice work implied.
