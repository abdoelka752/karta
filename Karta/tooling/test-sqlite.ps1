$ErrorActionPreference='Stop'
$workspace=Split-Path $PSScriptRoot -Parent
$cli=Join-Path $PSScriptRoot 'dotnet.ps1'
$evidencePath=Join-Path $workspace 'planning/backend/sqlite-test-result.json'
$artifacts=Join-Path $workspace '.tools/artifacts'
$evidence=[ordered]@{status='RUNNING';sdk='10.0.404';provider='Microsoft.Data.Sqlite10.0.15';scope='SQLite local disk, connection/process races and abrupt writer termination; no power-loss/HTTP/production proof'}
try {
 & $cli build (Join-Path $workspace 'tests/Jalsa.Infrastructure.Tests/Jalsa.Infrastructure.Tests.csproj') --configuration Release --artifacts-path $artifacts --disable-build-servers --nologo -warnaserror -p:RestoreLockedMode=true
 if($LASTEXITCODE -ne 0){throw 'SQLite locked SDK build failed'}
 $output=@(& $cli (Join-Path $artifacts 'bin/Jalsa.Infrastructure.Tests/release/Jalsa.Infrastructure.Tests.dll'));$testExit=$LASTEXITCODE
 $output|ForEach-Object {Write-Output $_}
 $evidence.results=@($output|ForEach-Object {"$_"});$evidence.passed=@($output|Where-Object {"$_" -like 'PASS *'}).Count
 if($testExit -ne 0){throw 'SQLite executable specifications failed'}
 $evidence.status='PASS'
} catch {$evidence.status='FAIL';$evidence.error=$_.Exception.Message;throw}
finally {$evidence|ConvertTo-Json -Depth 5|Set-Content -Encoding UTF8 $evidencePath}
