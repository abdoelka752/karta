# BACKEND-122 - recoverable Ronda command/store contract

2026-12-04. User says next after SDK121. Deliverable: executable recovery coordinator and atomic persistence seam over the existing Ronda application owner; no UI/domain rewrite, provider installation, API, cloud or paid service.

## Construction

- Server-only immutable StoredRondaMatch carries schema1, pinned ruleset, prepared deck/roster/dealer and at most36accepted plays. Accepted result is represented by original Applied revision plus exact request/actor; replay validates each transition and monotonic revision. Unknown schema/ruleset and corrupt/conflicting/duplicate history fail closed.
- Current policy denies access before storage lookup and is rechecked for live reads/commands/retries. Historical accepted actions replay using a temporary private recovery policy disabled before any live access. Public observer has no hand; actor-seat mapping remains unchanged.
- Coordinator derives a candidate from a loaded consistent snapshot, then commits through generation compare-and-swap. At most3reload/re-evaluation attempts. Concurrent hosts cannot safely share only a process lock; the provider must enforce the CAS/immutable prefix/match identity in storage.
- Store transaction MUST atomically persist state/history, accepted command result and outbox. No success acknowledged from speculative memory. An exception can be an unknown commit; retry the SAME actor/match/command ID. Identical retry returns original revision without another commit; changed content conflicts before stale handling.
- Outbox carries match/revision/event ID only, with at-least-once delivery and no private hand/deck/request. Delivery/ack/retention not implemented. Stable IDs depend on never reusing a match ID. Clients fetch currently authorized snapshots after invalidation.

## Validation

PASS actual .NET10.0.404 Release builds, zero warnings/errors;39application groups (23existing+16recovery),68unchanged rules/practice groups,500deterministic rounds/18000replay moves. PASS existing Unity Roslyn C#9 fallback:39groups. [SDK result](backend/sdk-test-result.json), [fallback](backend/application-test-result.json), [preservation/source evidence](backend/recovery-preservation.json).

Recovery cases: before-commit failure, lost response after commit and later moves,32competing coordinators with duplicate/distinct requests, retry exhaustion/recovery, revoked actors, observer/private four-seat views, unknown schema/ruleset, corrupt revision/repeated/wrong-match history, immutable stored copies, finite bound, public outbox allowlist and36move round with coordinator replacement at every move. Tests use a locked in-memory conformance double only.

Initial SDK build caught an invalid SpanishCard != comparison in a new test; corrected to compare card IDs. Final SDK and fallback runs pass. Existing domain/application owner/UI/art source unchanged; no test expectation weakened.

NOT TESTED/NOT IMPLEMENTED: actual database transaction/unique constraints, process/disk restart, real concurrent hosts, backup/restore, serialization/migrations, network auth, atomic authorization-revision changes, outbox relay, public hosting, Android, native UI or performance. These tests must not be described as production durability. Exact original reply reconstruction is tied to pinned supported rules/schema; unsupported versions fail closed.

## Research and next step

Checked2026-12-04: PostgreSQL https://www.postgresql.org/docs/current/transaction-iso.html requires whole-transaction retries for serialization conflicts; https://learn.microsoft.com/en-us/power-platform/architecture/reference-architectures/transactional-outbox-pattern describes state+outbox in the same local transaction. These support the storage contract, not a choice/install/verification of those providers. No new dependency.

Next bounded implementation: select/build a local persistence adapter and verify real commit/reopen, unique command keys, CAS races, fault/unknown-commit recovery and outbox transaction semantics before exposing the coordinator through a local HTTP host. Preserve this backend/UI separation; no public service activation.
