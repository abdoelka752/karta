param([string]$UnityData='C:\Program Files\Unity\Hub\Editor\6000.3.29f1\Editor\Data')
$ErrorActionPreference='Stop'
$workspace=Split-Path $PSScriptRoot -Parent
$output=Join-Path $PSScriptRoot 'application-build'
New-Item -ItemType Directory -Force -Path $output | Out-Null
$evidencePath=Join-Path $workspace 'planning/backend/application-test-result.json'
trap { @{status='FAIL';scope='Application source validation';error=$_.Exception.Message} | ConvertTo-Json | Set-Content -Encoding UTF8 $evidencePath; throw }
@{status='RUNNING';scope='Application boundary source tests; no HTTP/database/device'} | ConvertTo-Json | Set-Content -Encoding UTF8 $evidencePath
$runtime='C:\Program Files\dotnet\shared\Microsoft.NETCore.App\8.0.10'
if(!(Test-Path -LiteralPath $runtime)){throw 'Existing local test runtime missing; install nothing automatically.'}
$hostCompiler=Join-Path $UnityData 'NetCoreRuntime/dotnet.exe'
$compiler=Join-Path $UnityData 'DotNetSdkRoslyn/csc.dll'
$rules=@(Get-ChildItem (Join-Path $workspace 'packages/com.jalsafamily.rules/Runtime') -Recurse -Filter '*.cs')
$app=@(Get-ChildItem (Join-Path $workspace 'backend/Jalsa.Application') -Recurse -Filter '*.cs' | Where-Object { $_.FullName -notmatch '[\\/](bin|obj)[\\/]' })
if(@($rules+$app) | Select-String -Pattern '\bUnityEngine\b|\bUnityEditor\b'){throw 'Application/rules must remain engine independent'}
$refs=@(Get-ChildItem (Join-Path $UnityData 'UnityReferenceAssemblies/unity-4.8-api') -Filter '*.dll')+@(Get-ChildItem (Join-Path $UnityData 'UnityReferenceAssemblies/unity-4.8-api/Facades') -Filter '*.dll')
function Compile([string]$name,[string]$target,$references,$files){
 $dll=Join-Path $output ($name+'.dll')
 $compileArgs=@('/nologo','/langversion:9','/nostdlib+','/warnaserror+',('/target:'+$target),('/out:"'+$dll+'"'))
 $compileArgs+=@($references | ForEach-Object {'/reference:"'+$_.FullName+'"'})
 $compileArgs+=@($files | ForEach-Object {'"'+$_.FullName+'"'})
 $rsp=Join-Path $output ($name+'.rsp');[IO.File]::WriteAllLines($rsp,$compileArgs,[Text.UTF8Encoding]::new($false))
 & $hostCompiler $compiler ('@'+$rsp)
 if($LASTEXITCODE -ne 0){throw ('Compilation failed: '+$name)}
}
Compile 'Jalsa.Rules' 'library' $refs $rules
$rulesDll=Get-Item (Join-Path $output 'Jalsa.Rules.dll')
Compile 'Jalsa.Application' 'library' ($refs+@($rulesDll)) $app
$tests=@(Get-ChildItem (Join-Path $workspace 'tests/Jalsa.Application.Tests') -Filter '*.cs')
$testRefs=@('System.Private.CoreLib.dll','System.Runtime.dll','System.Console.dll','System.Collections.dll','System.Linq.dll','System.ObjectModel.dll','System.Runtime.Extensions.dll','System.Threading.dll','System.Threading.Tasks.dll','System.Threading.Tasks.Parallel.dll','netstandard.dll','mscorlib.dll' | ForEach-Object {Get-Item -LiteralPath (Join-Path $runtime $_)})+@($rulesDll,(Get-Item (Join-Path $output 'Jalsa.Application.dll')))
Compile 'Jalsa.Application.Tests' 'exe' $testRefs @($tests)
[IO.File]::WriteAllText((Join-Path $output 'Jalsa.Application.Tests.runtimeconfig.json'),'{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"8.0.10"}}}')
$result=@(& 'C:\Program Files\dotnet\dotnet.exe' (Join-Path $output 'Jalsa.Application.Tests.dll') 2>&1);$testExit=$LASTEXITCODE
$result | ForEach-Object {Write-Output $_}
$evidence=[ordered]@{status=$(if($testExit -eq 0){'PASS'}else{'FAIL'});scope='Pure application/rules executable source specs; no authentication/HTTP/database/durability/device proof';compiler='Installed Unity6000.3.29f1 Roslyn C#9';runtime='Existing .NET8.0.10 test runtime only, not production target';sdkBuildTested=$false;httpTested=$false;passed=@($result|Where-Object {"$_" -like 'PASS *'}).Count;results=@($result|ForEach-Object {"$_"});sources=@($rules+$app+@($tests)|ForEach-Object {@{path=$_.FullName.Substring($workspace.Length+1).Replace('\','/');sha256=(Get-FileHash $_.FullName -Algorithm SHA256).Hash.ToLower()}})}
$evidence|ConvertTo-Json -Depth 6|Set-Content -Encoding UTF8 $evidencePath
if($testExit -ne 0){throw 'Application boundary specifications failed'}
