# SDK-121 - project-local backend toolchain

2026-12-04. User explicitly requests installing the missing SDK for working backend builds/tests. Scope: toolchain setup and real builds of existing code; preserve Unity, UI/art, domain rules and user package edits.

## Installation and use

Pinned Microsoft .NET SDK10.0.404 Windows x64, runtime10.0.15. Official package: https://builds.dotnet.microsoft.com/dotnet/Sdk/10.0.404/dotnet-sdk-10.0.404-win-x64.zip . SHA512 verified before extraction:

`330ddd2665b43cd2e428216a0d8ea1ac7bb19b5434fdc530e62010dc3b52823a620bf95489d628e1ed6f5122401793ee4887cca4a019122361a1231497f632ee`

Microsoft metadata checked2026-12-04: https://builds.dotnet.microsoft.com/dotnet/release-metadata/10.0/releases.json . SDK10.0.404 is latest in active10LTS; support ends2028-11-14. Includes ASP.NET runtime; no web service implemented/deployed here.

SDK lives in ignored .tools/dotnet. global.json requires the exact stable SDK; tooling/setup-dotnet.ps1 provides repeatable checksum-verified setup. tooling/dotnet.ps1 provides local CLI with scoped environment/cache isolation. tooling/test-backend-sdk.ps1 builds Release with warnings-as-errors and runs both existing console specification suites. Application/test output uses .tools/artifacts. The existing rules Directory.Build.props retains tooling/rules-build/bin/rules and obj/rules; both locations are ignored and outside the local UPM source package. No SDK binaries, downloads, generated DLLs, user data or credentials belong in Git.

Commands from the project root:

```powershell
powershell -ExecutionPolicy Bypass -File tooling/setup-dotnet.ps1
powershell -File tooling/dotnet.ps1 --info
powershell -ExecutionPolicy Bypass -File tooling/test-backend-sdk.ps1
```

ExecutionPolicy above applies to that process only. No machine PATH, system execution policy, Unity packages/toolchain or Android changes.

## Verification

PASS: both actual SDK Release builds, zero warnings/errors; 23application groups and 68rules/practice groups, including500deterministic rounds/18000replay moves. Repeat setup detects the exact installed version without downloading. CLI --info/version/runtime commands PASS after fixing PowerShell advanced-parameter ambiguity for --info; final full rerun PASS. See backend/sdk-test-result.json for runtime and individual executable specifications. SDK build/run does not prove test-adapter discovery, HTTP/auth/DB/voice/network/deployment or device performance. Prior120Roslyn evidence is retained as historical/fallback evidence.

Operational notes: initial PowerShell download was slow; native curl completed the same official package faster. Hash verified before extraction. The obsolete download was stopped. An attempted archive rename while extraction held it open failed safely; installation continued from the verified archive. No source/domain change required by these download issues.

Next bounded slice: host/persistence command contracts and local transport; maintain verified identity, filtered hands and atomic durable command semantics before production hosting.

SDK first-run created an untrusted local ASP.NET development certificate automatically; no trust command or service was run. Existing Unity package hashes remain 895fc0837ee525b22a81d494281cdac6edc8186c1185d97767fbc7284f5bffd4 /913491f4894915a9841adafc993a7d21feca4b7c6e28eb089ca3592d6a774aac. Existing domain/UI source and user edits preserved.
