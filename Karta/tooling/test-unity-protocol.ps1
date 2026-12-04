$ErrorActionPreference='Stop'
$workspace=Split-Path $PSScriptRoot -Parent
$cli=Join-Path $PSScriptRoot 'dotnet.ps1'
$json=Get-ChildItem (Join-Path $workspace 'tooling/unity-smoke-test/Library/PackageCache/com.unity.nuget.newtonsoft-json*/Runtime/Newtonsoft.Json.dll')|Select-Object -First 1
if(!$json){throw 'Installed Unity Newtonsoft required; no automatic installation'}
& $cli build (Join-Path $workspace 'tests/Jalsa.UnityProtocol.Tests/Jalsa.UnityProtocol.Tests.csproj') --configuration Release --artifacts-path (Join-Path $workspace '.tools/artifacts') --disable-build-servers --nologo -warnaserror ('-p:UnityNewtonsoftPath='+$json.FullName)
if($LASTEXITCODE -ne 0){throw 'Protocol specifications build failed'}
$output=@(& $cli (Join-Path $workspace '.tools/artifacts/bin/Jalsa.UnityProtocol.Tests/release/Jalsa.Client.Unity.dll'));$testExit=$LASTEXITCODE
$output|ForEach-Object {Write-Output $_}
[ordered]@{status=$(if($testExit -eq 0){'PASS'}else{'FAIL'});passed=@($output|Where-Object {"$_" -like 'PASS *'}).Count;results=@($output|ForEach-Object {"$_"});scope='Shared native codec on .NET10 with installed Unity Newtonsoft3.2.2; actual Unity request probe reported separately'}|ConvertTo-Json -Depth 5|Set-Content -Encoding UTF8 (Join-Path $workspace 'planning/backend/unity-client-protocol-result.json')
if($testExit -ne 0){throw 'Protocol executable specifications failed'}
