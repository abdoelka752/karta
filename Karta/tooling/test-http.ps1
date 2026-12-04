$ErrorActionPreference='Stop'
$workspace=Split-Path $PSScriptRoot -Parent
$cli=Join-Path $PSScriptRoot 'dotnet.ps1'
$artifacts=Join-Path $workspace '.tools/artifacts'
$evidencePath=Join-Path $workspace 'planning/backend/http-test-result.json'
$evidence=[ordered]@{status='RUNNING';sdk='10.0.404';scope='Actual loopback Kestrel HTTP with SQLite and explicit synthetic test sessions; no production auth/TLS/WAN/Unity/Android proof'}
try {
 & $cli build (Join-Path $workspace 'tests/Jalsa.Http.Tests/Jalsa.Http.Tests.csproj') --configuration Release --artifacts-path $artifacts --disable-build-servers --nologo -warnaserror -p:RestoreLockedMode=true
 if($LASTEXITCODE -ne 0){throw 'HTTP locked SDK build failed'}
 $output=@(& $cli (Join-Path $artifacts 'bin/Jalsa.Http.Tests/release/Jalsa.Http.Tests.dll'));$testExit=$LASTEXITCODE
 $output|ForEach-Object {Write-Output $_}
 $evidence.results=@($output|ForEach-Object {"$_"});$evidence.passed=@($output|Where-Object {"$_" -like 'PASS *'}).Count
 if($testExit -ne 0){throw 'HTTP executable specifications failed'}
 $evidence.status='PASS'
} catch {$evidence.status='FAIL';$evidence.error=$_.Exception.Message;throw}
finally {$evidence|ConvertTo-Json -Depth 5|Set-Content -Encoding UTF8 $evidencePath}
