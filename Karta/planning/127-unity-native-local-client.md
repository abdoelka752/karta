#127 - Unity-native local transport and lifecycle boundary

2026-12-04. Fetched frontend2dbe6b07/develop before work. Existing approved UI, artwork, local practice and server/rules sources retained. No Android/APK, public hosting, auth or artwork generation.

## Delivered

Registered local com.jalsafamily.client-core and com.jalsafamily.client-unity in the same Unity6000.3.29f1project. Explicit Newtonsoft Json3.2.2 dependency matches the already installed package; no new SDK/engine upgrade or net10/server/SQLite DLL imported into Assets. Core gains only a friend reference for its native adapter; its controller/domain behavior is unchanged. Package staging excludes pre-existing user AI package additions.

UnityLoopbackRondaTransport enqueues bounded main-thread dispatch (4operations maximum), pumps native requests/Abort on the owning thread and accepts only literal HTTP127.0.0.1test endpoints/synthetic selectors. Default8s monotonic total deadline includes body consumption; streamed response storage is capped at16KiB. Cancellation/disposal abort work, redirects are disabled, payloads/selectors are not logged. No automatic command retry or offline queue; existing session controller retains exact pending intent on ambiguous outcomes.

LocalProtocol uses explicit typed field reads and bounded Json.NET tokens, preceded by strict JSON/Unicode syntax validation to reject parser extensions/coercion and malformed surrogate sequences. Duplicate/unknown fields, wrong scope, oversized/deep/invalid UTF8 payloads and unsupported acknowledgement revisions are rejected. No polymorphic deserialization or reflective DTO construction. LocalRondaConnection is an opt-in component: Update pumps; Close/OnDisable/OnDestroy closes publication before disposal. It is NOT attached to scenes and does not replace existing local gameplay. Keep its eventual host alive while room visuals minimize.

## Verification

PASS17actual Unity Editor native request groups: [native result](backend/unity-client-native-result.json). Real loopback ASP.NET/SQLite owns the two-player fixture; a separate explicitly synthetic fault server forwards the first POST to that API and drops the accepted response. Exact-body replay produces the original revision, confirmed by2identical POST bodies and0redirect target hits: [fixture](backend/unity-client-fixture-result.json). Private player/observer views, second-actor play, wrong-turn rejection, worker enqueue, Close/late private read, pre-send and in-body cancellation, disposal, body cap, total-body timeout, redirect refusal,429hint and unknown-session access loss are covered. The probe runs in edit mode, not a player or scene interaction test.

PASS5desktop codec specification groups including10,000deterministic syntax mutations compared with System.Text.Json, actual linked native codec and installed Unity Newtonsoft: [protocol](backend/unity-client-protocol-result.json). Covers six-field deterministic encoding, private-extra/scope/coercion/escaped-duplicate rejection, malformed UTF8/surrogates, valid Unicode pairs, depth/size and exact acknowledgement shape. This desktop suite does not itself prove native requests.

PASS installed compiler/API binding for core/native/editor assemblies, plus actual registered Unity assembly compilation: [source](backend/unity-client-source-result.json). Locked Release API build and protocol executable build0warnings/errors. Actual Unity retains2pre-existing Studio CS0108warnings (visible member hiding), outside this scope; no clean-all-project warning claim. Older25client/39application/68rules groups are unchanged historical evidence, not rerun or recounted here.

PASS955pre-existing backend/rules/UI/art hashes and all previous package dependency entries retained: [preservation](backend/unity-client-preservation.json). The installed App UI package added an Android editor-only define on startup; only that verified sole settings delta was removed, with the same guarded cleanup in the runner. No Android setting change retained. No screenshots: no UI construction, asset, scene or visual layout changed. Test-owned API/fault/editor processes stop in finally; private DBs/raw logs remain ignored under .tools.

## Diagnostics and corrections

- Initial standalone checker accidentally included overlapping UnityEditor facade/CoreModule definitions. Corrected its references; final source binding passed.
- First batch exceeded a6minute startup/import allowance before the probe ran. Runner now permits12minutes; this is editor startup time, not a network timeout increase.
- Next startup cleared Temp before executeMethod could read config. Request moved to ignored project .tools and is consumed explicitly.
- Initial actual probe [8PASS/9FAIL](backend/unity-client-native-initial.json) lacked its first private snapshot, causing dependent assertion failures; its initial transport reason was not captured, so the cause is not asserted as proven. Added harmless observer match readiness to the owned server, startup settling and bounded diagnostic reasons. Final17/17passed with the same production8s timeout and0.25s delayed-body test; no transport retry was added.
- Initial desktop codec [4PASS/1FAIL](backend/unity-client-protocol-initial.json) exposed Json.NET's replacement of lone escaped surrogates. Strict lexical surrogate validation now rejects malformed sequences and preserves valid pairs. Final5/5passed; tests were retained/expanded.

## Limits and exact next task

No production identity/TLS/public URL, matchmaking, realtime subscriptions, client-process pending persistence, background voice/audio, full four-player network match, scene-host OnDisable/minimize interaction, MonoBehaviour runtime Update-loop integration, player/IL2CPP/AOT, Android/device/UI screenshot or latency/performance benchmark proof. The actual tested pump uses EditorApplication.update; the component's scene lifecycle remains to be exercised when it is composed.

Next bounded slice: opt-in local-server Ronda presentation/command bridge using the existing approved table, card drag and UI states. Explicit synthetic test mode, fresh immutable snapshots, own-hand identity and pending/retry/close states; preserve normal local practice and all other games. Validate only that composed room interaction before broader integration. No APK/public service or new visual design.
