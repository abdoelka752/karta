$ErrorActionPreference='Stop'
$workspace=Split-Path $PSScriptRoot -Parent
$cli=Join-Path $PSScriptRoot 'dotnet.ps1'
$artifacts=Join-Path $workspace '.tools/artifacts'
$evidencePath=Join-Path $workspace 'planning/backend/client-core-test-result.json'
$evidence=[ordered]@{status='RUNNING';sdk='10.0.404';scope='Portable netstandard2.1 client core consumed by .NET10 transport, real loopback Kestrel/SQLite plus explicit injected reply/clock faults; no Unity/AOT/auth/WAN/client-process persistence proof'}
$evidence|ConvertTo-Json -Depth 5|Set-Content -Encoding UTF8 $evidencePath
try {
 & $cli build (Join-Path $workspace 'tests/Jalsa.Client.Tests/Jalsa.Client.Tests.csproj') --configuration Release --artifacts-path $artifacts --disable-build-servers --nologo -warnaserror -p:RestoreLockedMode=true
 if($LASTEXITCODE -ne 0){throw 'Client locked SDK build failed'}
 $output=@(& $cli (Join-Path $artifacts 'bin/Jalsa.Client.Tests/release/Jalsa.Client.Tests.dll'));$testExit=$LASTEXITCODE
 $output|ForEach-Object {Write-Output $_}
 $evidence.results=@($output|ForEach-Object {"$_"});$evidence.passed=@($output|Where-Object {"$_" -like 'PASS *'}).Count
 if($testExit -ne 0){throw 'Client executable specifications failed'}
 $evidence.status='PASS'
} catch {$evidence.status='FAIL';$evidence.error=$_.Exception.Message;throw}
finally {$evidence|ConvertTo-Json -Depth 5|Set-Content -Encoding UTF8 $evidencePath}
