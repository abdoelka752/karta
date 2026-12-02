param([string]$UnityData = 'C:\Program Files\Unity\Hub\Editor\6000.3.29f1\Editor\Data')
$ErrorActionPreference = 'Stop'
$workspace = Split-Path $PSScriptRoot -Parent
$project = Join-Path $PSScriptRoot 'unity-smoke-test'
$output = Join-Path $PSScriptRoot 'ui-compile-check'
New-Item -ItemType Directory -Force -Path $output | Out-Null
$references = @(
    Get-ChildItem -LiteralPath (Join-Path $UnityData 'UnityReferenceAssemblies\unity-4.8-api') -Filter '*.dll'
    Get-ChildItem -LiteralPath (Join-Path $UnityData 'UnityReferenceAssemblies\unity-4.8-api\Facades') -Filter '*.dll'
    Get-ChildItem -LiteralPath (Join-Path $UnityData 'Managed\UnityEngine') -Filter '*.dll' | Where-Object { $_.Name -notin @('UnityEngine.dll','UnityEditor.dll') }
)
$assemblyPath = Join-Path $output 'JalsaUi.dll'
$response = @('/nologo','/target:library','/langversion:9','/define:UNITY_EDITOR','/nostdlib+',('/out:"' + $assemblyPath + '"'))
$response += $references | ForEach-Object { '/reference:"' + $_.FullName + '"' }
$response += Get-ChildItem -LiteralPath (Join-Path $project 'Assets\JalsaFamily') -Recurse -Filter '*.cs' | ForEach-Object { '"' + $_.FullName + '"' }
$response += Get-ChildItem -LiteralPath (Join-Path $workspace 'packages\com.jalsafamily.rules\Runtime') -Recurse -Filter '*.cs' | ForEach-Object { '"' + $_.FullName + '"' }
$responsePath = Join-Path $output 'compile.rsp'
[IO.File]::WriteAllLines($responsePath, $response, [Text.UTF8Encoding]::new($false))
& (Join-Path $UnityData 'NetCoreRuntime\dotnet.exe') (Join-Path $UnityData 'DotNetSdkRoslyn\csc.dll') ('@' + $responsePath)
if ($LASTEXITCODE -ne 0) { throw 'UI source compilation failed.' }
Write-Output 'PASS: C# source binds to the installed Unity API references. This is not a renderer, player build or device test.'
