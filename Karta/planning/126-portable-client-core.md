# BACKEND-126 - portable client core /2026-12-04

Completed the portability prerequisite from125. Moved public contracts/snapshot validation and the pending-command controller into `packages/com.jalsafamily.client-core`, netstandard2.1/C#9, with a noEngineReferences asmdef. The desktop net10 adapter references this one assembly. Replaced TimeProvider with IClientClock/Stopwatch and newer ASCII helper with equivalent explicit ASCII checks. No HTTP/JSON/UnityEngine/server/rules/storage dependency in core. Internal decoded-wire construction is limited to existing desktop adapter and test friend assemblies.

The local UPM package is prepared, **not registered in the Unity manifest or composed with gameplay yet**. Existing user-owned manifest/lock and installed AI packages remain byte-for-byte untouched. No net10 DLL is copied into Assets. This stage deliberately completes portability before native transport; it is not a claim of Unity connection or editor execution.

## Acceptance and evidence

- PASS25 executable client groups against the built netstandard2.1 assembly through the desktop net10 adapter: [result](backend/client-core-test-result.json). Includes the23 existing real Kestrel/SQLite and injected-fault groups, plus assembly dependency/target/ASCII checks and independent forward/backward wall-clock jumps during cooldown. Same pending intent is retained; no background retry. Full two-actor36move round still passes.
- PASS locked Release build,0warnings/errors. Existing NuGet graph unchanged except the local core ProjectReference in the test lock. Stage125's original23-group result is retained separately.
- PASS C#9 compiler binding against the installed Unity6000.3.29f1 netstandard2.1 reference set with `/nostdlib+ /warnaserror+`: [compatibility](backend/client-core-compatibility.json). No net10 or UnityEngine reference is supplied. This is compiler/API evidence, **not editor/player execution**.
- PASS preserved backend/rules/Unity UI/artwork/package bytes: [preservation](backend/client-core-preservation.json). No screenshots are appropriate because no visual source or assets changed. Unrelated existing work remains uncommitted.

First25-group run passed. Review then changed default elapsed-time conversion to truncate to ticks instead of runtime-dependent FromSeconds rounding; final compatibility/client reruns are the linked evidence. No failure was hidden or test weakened. Older application/HTTP/storage/rules suites were not independently rerun or recounted.

## Research and boundary

Official [Unity6.3 C# compiler](https://docs.unity3d.com/6000.3/Documentation/Manual/csharp-compiler.html) documents C#9 limitations; [API compatibility](https://docs.unity3d.com/6000.3/Documentation/Manual/dotnet-profile-support.html) documents .NETStandard2.1. Checked2026-12-04 and confirmed against the installed reference/compiler files. Newtonsoft3.2.2 is already transitively installed, but no serializer dependency is added to core and no transport decision depends on AI packages. Relevant native DownloadHandlerScript/Abort APIs were inspected as future candidates, not implemented or validated here.

No running Unity process was present on inspection. Native Unity transport, package registration, lifecycle/main-thread dispatch, serializer/AOT behavior, actual editor HTTP, Android/APK, production auth/TLS/public hosting, client-process persistence and device performance are **NOT TESTED**. Approved local practice remains the active game path.

Next bounded task: a separate Unity-native local transport and opt-in composition/lifecycle harness, strict shared protocol behavior, capped response/body deadline, cancellation on main thread and safe Close. Register the local core without staging unrelated user package changes. Validate actual Unity-to-loopback reads/plays/retries/privacy/cancellation before replacing any gameplay path. Preserve UI/artwork and no APK.

Documentation validation: an intermediate Windows encoding write failed before completion. Original documents were recovered from unchanged HEAD, new notes written explicitly as UTF8, and original content retention checked. No project decisions were lost.
