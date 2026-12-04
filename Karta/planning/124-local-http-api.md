# BACKEND-124 - loopback HTTP prototype

2026-12-04. User continues after123. Bounded deliverable: actual local ASP.NET HTTP command/query adapter with strict inputs and private snapshots over existing SQLite persistence. No Unity UI/art/domain/SQLite source changes, cloud/public listener, real identity provider, payment/voice or Android work.

## Implementation and use

New server-only Jalsa.LocalApi and actual socket tests Jalsa.Http.Tests target existing net10SDK/runtime. Framework ASP.NET10.0.15, no new NuGet package graph beyond123; lock files retain existing SQLite10.0.15/PCLRaw2.1.13 versions/hashes. See [API contract/readme](../backend/Jalsa.LocalApi/README.md).

Run from project root: `powershell -ExecutionPolicy Bypass -File tooling/run-local-api.ps1 -SeedDemo`. Default127.0.0.1:5088, private ignored .tools/local-api/demo.db, optional-Port. Seeds deterministic synthetic demo-match once, does not reset/reuse IDs. Direct executable refuses startup without --local-test-only, requires absolute private DB path, does not offer production mode. `tooling/test-http.ps1` builds locked Release and runs actual Kestrel/SQLite specifications.

Explicit127.0.0.1Listen, PreferHostingUrls(false), isolated writable in-memory configuration and no inherited URL/Kestrel sources prevent public environment binding; actual wildcard-env override test passes. Strict Host/local peer checks; browser Origin rejected; no CORS/forwarded headers/static file routes. Logging providers disabled, no private payload/token/database details emitted. Synthetic test-session allowlist copied/bounded16maps bearer selectors to actors. This is a mock identity adapter, NOT authentication/token security or permission to expose real data. Caller actor/seat fields cannot override it.

GET health returns mode/protocol only. GET match uses explicit card-ID snapshot allowlist; player own hand only, observer none. POST play accepts six exact fields (no actor/seat/deck/score), duplicate/unknown/missing/type-invalid JSON rejected.4096byte assembled application budget,8192byte transport backstop, depth4, UTF8plainJSON/no compression. Original accepted revision returned only after commit; same ID/payload preserves result after restart/later moves. Denied/missing generic404; stable bounded error codes, no stacks/state leakage. Cache no-store/nosniff. Fixed-window120/min per resolved actor, queue0,16connections and finite header/keepalive bounds are local proposals, not production capacity/security proof.

## Verification

PASS final22actual HTTP groups, locked Release0warnings/0errors. [Final](backend/http-test-result.json), [preservation](backend/http-preservation.json). Tests cover explicit mode/config binding, separate CLI process, synthetic identity, explicit public/private view keys, denied/missing parity, restart/idempotent/later-move retry, stale/conflicting/ownership/observer rejection, header/body authority injection, malformed/deep/invalidUTF8/duplicate/type-overflow/unknown-version JSON, length and chunked oversize413, media/charset/compression, Origin/Host, shared actor rate budget429/Retry-After,8concurrent duplicates, revocation and before/after-commit storage503sanitization/safe retry, method/route errors.

Initial compile found missing hosting extension import and ambiguous BadHttpRequestException; fixed actual namespaces. First native HTTP run1PASS/21FAIL from clearing all configuration sources without adding a writable provider; retained [initial diagnostic](backend/http-initial-test-result.json). Added in-memory provider, next run21PASS/1FAIL: equal4096Kestrel/application limits could reset chunked upload before HttpClient received413; [body diagnostic](backend/http-body-limit-diagnostic.json). Kept4096application rejection, used8192transport backstop for bounded drain, final22PASS including unchanged413expectation. No test weakened/skipped.

Prior123SQLite20/application39/rules68/500rounds/18000replay evidence remains historical for unchanged sources, not rerun in124. Current verification is the focused actual HTTP suite with real SQLite transactions. No screenshot needed: no visual change.

## Limits and next

NOT TESTED/NOT IMPLEMENTED: real authentication/secure session issuance/expiry, production authorization atomicity, TLS/WAN/mobile/Unity transport, WebSockets/outbox delivery, distributed limits, stress/load/performance, public deployment, native keyboard or APK. Severe lower-level Kestrel protocol/transport violations may close a connection. The private SQLite file/journals remain plaintext/server-only; prior123backup/power-loss/production limits remain. Synthetic tokens are public fixture selectors only.

Next bounded slice: typed client transport and explicit pending-command/retry/reconnect handling against this loopback contract, keeping authoritative state private and Unity UI unchanged until the client boundary is tested. Production identity/public hosting remain separate decisions.
