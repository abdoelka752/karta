$ErrorActionPreference='Stop'
$ProgressPreference='SilentlyContinue'
$workspace=Split-Path $PSScriptRoot -Parent
$tools=Join-Path $workspace '.tools'
$destination=Join-Path $tools 'dotnet'
$version='10.0.404'
$expected='330ddd2665b43cd2e428216a0d8ea1ac7bb19b5434fdc530e62010dc3b52823a620bf95489d628e1ed6f5122401793ee4887cca4a019122361a1231497f632ee'
if(Test-Path (Join-Path $destination 'dotnet.exe')){
 $installed=& (Join-Path $destination 'dotnet.exe') --version
 if($LASTEXITCODE -eq 0 -and $installed -eq $version){Write-Output "SDK $version already available.";exit 0}
 throw 'Existing local SDK differs or is incomplete; inspect it before replacement.'
}
New-Item -ItemType Directory -Force $tools | Out-Null
$zip=Join-Path $tools "dotnet-sdk-$version-win-x64.zip"
if(!(Test-Path $zip)){Invoke-WebRequest -UseBasicParsing "https://builds.dotnet.microsoft.com/dotnet/Sdk/$version/dotnet-sdk-$version-win-x64.zip" -OutFile $zip}
if((Get-FileHash $zip -Algorithm SHA512).Hash.ToLower() -ne $expected){throw 'Microsoft SDK SHA512 mismatch; no extraction performed.'}
Expand-Archive -LiteralPath $zip -DestinationPath $destination
& (Join-Path $destination 'dotnet.exe') --list-sdks
if($LASTEXITCODE -ne 0){throw 'SDK verification failed'}
