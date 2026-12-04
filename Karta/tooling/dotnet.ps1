$ErrorActionPreference='Stop'
$workspace=Split-Path $PSScriptRoot -Parent
$dotnet=Join-Path $workspace '.tools/dotnet/dotnet.exe'
if(!(Test-Path -LiteralPath $dotnet)){throw 'Run tooling/setup-dotnet.ps1 first.'}
$names=@('DOTNET_ROOT','DOTNET_CLI_HOME','NUGET_PACKAGES','DOTNET_CLI_TELEMETRY_OPTOUT','DOTNET_SKIP_FIRST_TIME_EXPERIENCE','DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE')
$previous=@{};foreach($name in $names){$previous[$name]=[Environment]::GetEnvironmentVariable($name,'Process')}
try {
 $env:DOTNET_ROOT=Split-Path $dotnet
 $env:DOTNET_CLI_HOME=Join-Path $workspace '.tools/cli-home'
 $env:NUGET_PACKAGES=Join-Path $workspace '.tools/nuget'
 $env:DOTNET_CLI_TELEMETRY_OPTOUT='1';$env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1';$env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='1'
 Push-Location $workspace
 try { & $dotnet @args; $result=$LASTEXITCODE } finally {Pop-Location}
} finally {foreach($name in $names){[Environment]::SetEnvironmentVariable($name,$previous[$name],'Process')}}
exit $result
