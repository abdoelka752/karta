$ErrorActionPreference='Stop'
$workspace=Split-Path $PSScriptRoot -Parent
$cli=Join-Path $PSScriptRoot 'dotnet.ps1'
$artifacts=Join-Path $workspace '.tools/artifacts'
$evidencePath=Join-Path $workspace 'planning/backend/sdk-test-result.json'
$evidence=[ordered]@{status='RUNNING';sdk='10.0.404';target='net10.0';scope='SDK Release builds and console executable specifications; no HTTP/database/Android proof';suites=@()}
$evidence|ConvertTo-Json -Depth 6|Set-Content -Encoding UTF8 $evidencePath
try {
 $actualSdk=& $cli --version
 if($LASTEXITCODE -ne 0 -or $actualSdk -ne $evidence.sdk){throw 'Pinned SDK version mismatch'}
 $evidence.runtime=@(& $cli --list-runtimes)
 foreach($name in @('Jalsa.Application.Tests','Jalsa.Rules.Tests')){
  & $cli build (Join-Path $workspace "tests/$name/$name.csproj") --configuration Release --artifacts-path $artifacts --disable-build-servers --nologo -warnaserror
  if($LASTEXITCODE -ne 0){throw "SDK build failed: $name"}
  $dll=Join-Path $artifacts "bin/$name/release/$name.dll"
  $output=@(& $cli $dll);$testExit=$LASTEXITCODE
  $output|ForEach-Object {Write-Output $_}
  $evidence.suites+=@{name=$name;exitCode=$testExit;passed=@($output|Where-Object {"$_" -like 'PASS *'}).Count;results=@($output|ForEach-Object {"$_"})}
  if($testExit -ne 0){throw "Specifications failed: $name"}
 }
 $evidence.status='PASS'
} catch {$evidence.status='FAIL';$evidence.error=$_.Exception.Message;throw}
finally {$evidence|ConvertTo-Json -Depth 6|Set-Content -Encoding UTF8 $evidencePath}
