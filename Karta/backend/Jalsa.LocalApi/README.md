# Loopback API - explicit local test mode

This is an interactive local backend prototype over the SQLite adapter, not production authentication or a deployable public service. It binds IPv4 127.0.0.1 only, accepts that Host, rejects browser Origin headers, does not enable CORS/forwarded headers, and clears inherited URL/Kestrel settings. A new in-memory configuration provider allows framework settings without importing machine endpoints. No TLS/provider credentials or external service needed.

From the project root:

```powershell
powershell -ExecutionPolicy Bypass -File tooling/run-local-api.ps1 -SeedDemo
```

Explicitly seeds synthetic demo-match only if absent, using a deterministic test deck, actors A/B and observer. It never resets an existing match. Default port5088, override with -Port. Local DB: ignored .tools/local-api/demo.db. Stop with Ctrl+C. Direct executable startup requires --local-test-only and --database <absolute-file>; --seed-demo is explicit. Production mode does not exist. No startup tokens/private state are logged.

The fixed demo strings below are synthetic session selectors, not production secrets or authentication. Server-owned LocalTestSessions maps Authorization Bearer demo-a/demo-b/demo-observer to A/B/observer. It copies at most16registered entries. Actor/seat fields and X-Actor-Id cannot override the registered synthetic session; extra command fields are rejected. Real session verification must replace this adapter before public or real-user deployment.

```powershell
$demoHeaders = @{ Authorization = 'Bearer demo-b' }
$demoView = Invoke-RestMethod http://127.0.0.1:5088/v1/matches/demo-match -Headers $demoHeaders
$demoMove = @{ protocolVersion=1; matchId='demo-match'; commandId='manual-1'; rulesetVersion=$demoView.rulesetVersion; expectedRevision=$demoView.revision; cardId=$demoView.ownHand[0] } | ConvertTo-Json
Invoke-RestMethod http://127.0.0.1:5088/v1/matches/demo-match/commands/play -Method Post -Headers $demoHeaders -ContentType 'application/json; charset=utf-8' -Body $demoMove
```

B is the first player in the seeded two-player round. To play the next turn select demo-a and a fresh view/new command ID. Retrying an unknown outcome must reuse the exact original command ID and payload, even after restart. Query a fresh view separately; an accepted retry returns its original revision.

| Route | Contract |
| --- | --- |
| GET /v1/health | Anonymous local-test mode/protocol only. |
| GET /v1/matches/{matchId} | Synthetic session required; explicit filtered card-ID snapshot. Player gets own hand, observer none. Never a stored state/deck/roster/journal. |
| POST /v1/matches/{matchId}/commands/play | Six exact JSON fields: protocolVersion, matchId, commandId, rulesetVersion, expectedRevision, cardId. Returns applied/original revision after commit. |

Commands require plain application/json, optional UTF-8 charset, no compression. Application limit4096assembled body bytes with an8192byte Kestrel backstop (permits a clean413/drain just over the application budget), depth4, exact names/types, no duplicates/extra fields/trailing content. Malformed/invalid400, invalid session401, observer play403, denied/missing404, unsupported media415, body413, rule/version/stale/conflict409, per-actor budget429, retry/storage503, internal500. Errors expose one stable error code, no stack/payload/deck/database path/revision. All responses use no-store/nosniff. Wrong methods405 and unknown routes404 have bounded errors when handled by the application; low-level Kestrel rejection bodies can be empty.

Per-actor fixed-window120requests/minute, no limiter queue, at most16connections, finite header/keepalive limits. Synthetic identity resolves before rate-limit partitioning; tokens mapping to the same actor share its budget. These local limits are not production DDoS, distributed-rate, queue fairness or performance proof. Storage exceptions may be unknown commits: Retry-After and retry/query the SAME command ID. Cancellation/response loss must follow the same rule.

Run actual network specifications:

```powershell
powershell -ExecutionPolicy Bypass -File tooling/test-http.ps1
```

Uses real Kestrel sockets and SQLite files with synthetic data, no in-memory HTTP TestServer. No Unity UI/client integration, production identity, HTTPS/TLS, WAN/realtime/voice/payment, load benchmark or Android claim. Private DB/journals stay server-side and out of Assets/Git. See planning/124-local-http-api.md and prior123limits.
