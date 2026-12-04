param([string]$UnityData='C:\Program Files\Unity\Hub\Editor\6000.3.29f1\Editor\Data')
$ErrorActionPreference='Stop'
$workspace=Split-Path $PSScriptRoot -Parent
$output=Join-Path $workspace '.tools/unity-client-compile'
New-Item -ItemType Directory -Force $output|Out-Null
$refs=@(Get-ChildItem (Join-Path $UnityData 'UnityReferenceAssemblies/unity-4.8-api') -Filter '*.dll';Get-ChildItem (Join-Path $UnityData 'UnityReferenceAssemblies/unity-4.8-api/Facades') -Filter '*.dll';Get-ChildItem (Join-Path $UnityData 'Managed/UnityEngine') -Filter '*.dll')
$json=Get-ChildItem (Join-Path $workspace 'tooling/unity-smoke-test/Library/PackageCache/com.unity.nuget.newtonsoft-json*/Runtime/Newtonsoft.Json.dll')|Select-Object -First 1
if(!$json){throw 'Existing Unity Newtonsoft3.2.2 not found; no automatic package install'}
function Compile-Assembly($name,$sources,$references){
 $response=@('/nologo','/target:library','/langversion:9','/warnaserror+','/nostdlib+',('/out:"'+(Join-Path $output ($name+'.dll'))+'"'))
 $response+=$references|ForEach-Object {'/reference:"'+$_.FullName+'"'}
 $response+=$sources|ForEach-Object {'"'+$_.FullName+'"'}
 $file=Join-Path $output ($name+'.rsp');[IO.File]::WriteAllLines($file,$response,[Text.UTF8Encoding]::new($false))
 & (Join-Path $UnityData 'NetCoreRuntime/dotnet.exe') (Join-Path $UnityData 'DotNetSdkRoslyn/csc.dll') ('@'+$file)
 if($LASTEXITCODE -ne 0){throw ('Unity client source binding failed: '+$name)}
}
Compile-Assembly 'Jalsa.Client.Core' @(Get-ChildItem (Join-Path $workspace 'packages/com.jalsafamily.client-core/Runtime') -Filter '*.cs') $refs
$core=Get-Item (Join-Path $output 'Jalsa.Client.Core.dll')
Compile-Assembly 'Jalsa.Client.Unity' @(Get-ChildItem (Join-Path $workspace 'packages/com.jalsafamily.client-unity/Runtime') -Filter '*.cs') @($refs+$core+$json)
$native=Get-Item (Join-Path $output 'Jalsa.Client.Unity.dll')
Compile-Assembly 'Jalsa.Client.Unity.Editor' @(Get-ChildItem (Join-Path $workspace 'packages/com.jalsafamily.client-unity/Editor') -Filter '*.cs') @($refs+$core+$native)
Write-Output 'PASS core/native/editor C#9 source binding; actual editor execution is separate.'
