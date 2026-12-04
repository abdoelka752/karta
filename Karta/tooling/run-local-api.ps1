param([int]$Port=5088,[switch]$SeedDemo)
$ErrorActionPreference='Stop'
$workspace=Split-Path $PSScriptRoot -Parent
$cli=Join-Path $PSScriptRoot 'dotnet.ps1'
$artifacts=Join-Path $workspace '.tools/artifacts'
$privateDirectory=Join-Path $workspace '.tools/local-api'
New-Item -ItemType Directory -Force $privateDirectory | Out-Null
& $cli build (Join-Path $workspace 'backend/Jalsa.LocalApi/Jalsa.LocalApi.csproj') --configuration Release --artifacts-path $artifacts --disable-build-servers --nologo -p:RestoreLockedMode=true
if($LASTEXITCODE -ne 0){throw 'Local API build failed'}
$serverArgs=@((Join-Path $artifacts 'bin/Jalsa.LocalApi/release/Jalsa.LocalApi.dll'),'--local-test-only','--database',(Join-Path $privateDirectory 'demo.db'),'--port',$Port.ToString([Globalization.CultureInfo]::InvariantCulture))
if($SeedDemo){$serverArgs+='--seed-demo'}
& $cli @serverArgs
exit $LASTEXITCODE
