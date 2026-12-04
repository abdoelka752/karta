param([string]$UnityExe='C:\Program Files\Unity\Hub\Editor\6000.3.29f1\Editor\Unity.exe',[switch]$SkipApiBuild)
$ErrorActionPreference='Stop'
$workspace=Split-Path $PSScriptRoot -Parent
$project=Join-Path $PSScriptRoot 'unity-smoke-test'
if(Get-Process Unity -ErrorAction SilentlyContinue){throw 'Existing Unity editor detected. Run explicit probe there; never open a second editor.'}
$cli=Join-Path $PSScriptRoot 'dotnet.ps1'
if(!$SkipApiBuild){
& $cli build (Join-Path $workspace 'backend/Jalsa.LocalApi/Jalsa.LocalApi.csproj') --configuration Release --artifacts-path (Join-Path $workspace '.tools/artifacts') --disable-build-servers --nologo -warnaserror -p:RestoreLockedMode=true
if($LASTEXITCODE -ne 0){throw 'Locked local API build failed'}
}
if(!(Test-Path (Join-Path $workspace '.tools/artifacts/bin/Jalsa.LocalApi/release/Jalsa.LocalApi.dll'))){throw 'Build the local API before using -SkipApiBuild'}
$run=Join-Path $workspace ('.tools/unity-client-runs/'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Force $run|Out-Null
function Free-Port {$listener=[Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback,0);$listener.Start();$port=$listener.LocalEndpoint.Port;$listener.Stop();return $port}
$apiPort=Free-Port;$faultPort=Free-Port
while($apiPort -eq $faultPort){$faultPort=Free-Port}
$api=$null;$fixture=$null;$unity=$null
$settingsPath=Join-Path $project 'ProjectSettings/ProjectSettings.asset'
$settingsBefore=[IO.File]::ReadAllBytes($settingsPath)
try {
 $api=Start-Process -WindowStyle Hidden -FilePath (Join-Path $workspace '.tools/dotnet/dotnet.exe') -ArgumentList @(('"'+(Join-Path $workspace '.tools/artifacts/bin/Jalsa.LocalApi/release/Jalsa.LocalApi.dll')+'"'),'--local-test-only','--database',('"'+(Join-Path $run 'private.db')+'"'),'--port',$apiPort.ToString(),'--seed-demo') -WorkingDirectory $workspace -RedirectStandardOutput (Join-Path $run 'api.log') -RedirectStandardError (Join-Path $run 'api-error.log') -PassThru
 $fixture=Start-Process -WindowStyle Hidden -FilePath (Get-Command python).Source -ArgumentList @(('"'+(Join-Path $PSScriptRoot 'unity-client-fixture.py')+'"'),'--port',$faultPort.ToString(),'--api-port',$apiPort.ToString(),'--result',('"'+(Join-Path $run 'fixture-result.json')+'"')) -WorkingDirectory $workspace -RedirectStandardOutput (Join-Path $run 'fixture.log') -RedirectStandardError (Join-Path $run 'fixture-error.log') -PassThru
 $ready=$false
 for($i=0;$i -lt 40;$i++){try {$health=Invoke-RestMethod -Uri ('http://127.0.0.1:'+$apiPort+'/v1/health') -TimeoutSec 1;$ready=$true;break}catch{Start-Sleep -Milliseconds 250}}
 if(!$ready){throw 'Owned loopback API did not become ready'}
 $null=Invoke-RestMethod -Uri ('http://127.0.0.1:'+$apiPort+'/v1/matches/demo-match') -Headers @{Authorization='Bearer demo-observer'} -TimeoutSec 30
 [ordered]@{api=('http://127.0.0.1:'+$apiPort+'/');fixture=('http://127.0.0.1:'+$faultPort+'/');output=(Join-Path $run 'native-result.json')}|ConvertTo-Json|Set-Content -Encoding UTF8 (Join-Path $workspace '.tools/unity-client-probe.request.json')
 $unity=Start-Process -WindowStyle Hidden -FilePath $UnityExe -ArgumentList @('-batchmode','-nographics','-projectPath',('"'+$project+'"'),'-executeMethod','Jalsa.Client.Unity.Editor.LocalTransportProbe.Run','-logFile',('"'+(Join-Path $run 'unity.log')+'"')) -PassThru
 $deadline=[DateTime]::UtcNow.AddMinutes(12)
 while(!$unity.HasExited -and [DateTime]::UtcNow -lt $deadline){Start-Sleep -Milliseconds 500;$unity.Refresh()}
 if(!$unity.HasExited){throw 'Owned editor probe exceeded twelve-minute deadline'}
 if(!(Test-Path -LiteralPath (Join-Path $run 'native-result.json'))){throw ('Editor exited before probe result; inspect '+(Join-Path $run 'unity.log'))}
 $result=Get-Content -Raw -Encoding UTF8 (Join-Path $run 'native-result.json')|ConvertFrom-Json
 $fault=Get-Content -Raw -Encoding UTF8 (Join-Path $run 'fixture-result.json')|ConvertFrom-Json
 if($result.status -ne 'PASS' -or $unity.ExitCode -ne 0){throw 'Actual Unity client checks failed; retain diagnostic run'}
 if($fault.proxyPosts -ne 2 -or $fault.bodyHashes[0] -ne $fault.bodyHashes[1] -or $fault.redirectTargetHits -ne 0){throw 'Retry identity or redirect safety fixture verification failed'}
 $result|ConvertTo-Json -Depth 5|Set-Content -Encoding UTF8 (Join-Path $workspace 'planning/backend/unity-client-native-result.json')
 [ordered]@{status='PASS';proxyPosts=$fault.proxyPosts;identicalPostBodies=($fault.bodyHashes[0] -eq $fault.bodyHashes[1]);redirectTargetHits=$fault.redirectTargetHits;scope='Synthetic local fixture forwarded first POST to real API then dropped its reply; no raw bodies retained'}|ConvertTo-Json|Set-Content -Encoding UTF8 (Join-Path $workspace 'planning/backend/unity-client-fixture-result.json')
 Write-Output ('PASS actual Unity client '+$result.passed+' checks. Exact-body retry and no redirect forwarding verified. Ignored diagnostics: '+$run)
} finally {
 foreach($owned in @($unity,$fixture,$api)){if($null -ne $owned){$owned.Refresh();if(!$owned.HasExited){Stop-Process -Id $owned.Id -Force}}}
 # Installed App UI may add an Android editor-only define on startup. Revert only that proven sole delta.
 $original=[Text.Encoding]::UTF8.GetString($settingsBefore).Replace("`r`n","`n")
 $current=[IO.File]::ReadAllText($settingsPath).Replace("`r`n","`n")
 $withoutStartupDefine=$current.Replace("    Android: APP_UI_EDITOR_ONLY`n",'')
 if($current -ne $original -and $withoutStartupDefine -ceq $original){[IO.File]::WriteAllBytes($settingsPath,$settingsBefore)}
}
