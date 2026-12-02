param([string]$UnityData = 'C:\Program Files\Unity\Hub\Editor\6000.3.29f1\Editor\Data')
$ErrorActionPreference = 'Stop'
$workspace = Split-Path $PSScriptRoot -Parent
$output = Join-Path $PSScriptRoot 'rules-build'
New-Item -ItemType Directory -Force -Path $output | Out-Null
$evidencePath = Join-Path $workspace 'planning\backend\ronda-practice-test-result.json'
@{status='RUNNING';date=(Get-Date -Format 'o');scope='Validation started; earlier PASS invalidated'} | ConvertTo-Json | Set-Content -Encoding UTF8 $evidencePath
$compilerHost = Join-Path $UnityData 'NetCoreRuntime\dotnet.exe'
$compiler = Join-Path $UnityData 'DotNetSdkRoslyn\csc.dll'
$runtime = 'C:\Program Files\dotnet\shared\Microsoft.NETCore.App\8.0.10'
if (!(Test-Path -LiteralPath $runtime)) { throw 'Expected installed .NET 8.0.10 test runtime missing; do not silently change the validation baseline.' }
$sources = @(Get-ChildItem -LiteralPath (Join-Path $workspace 'packages\com.jalsafamily.rules\Runtime') -Recurse -Filter '*.cs')
if ($sources | Select-String -Pattern '\bUnityEngine\b|\bUnityEditor\b') { throw 'Rules must not depend on Unity.' }
$unityRefs = @(
    Get-ChildItem -LiteralPath (Join-Path $UnityData 'UnityReferenceAssemblies\unity-4.8-api') -Filter '*.dll'
    Get-ChildItem -LiteralPath (Join-Path $UnityData 'UnityReferenceAssemblies\unity-4.8-api\Facades') -Filter '*.dll'
)
function Compile([string]$name, [string[]]$flags, $refs, $files) {
    $response = @('/nologo','/langversion:9','/nostdlib+','/warnaserror+') + $flags
    $response += $refs | ForEach-Object { '/reference:"' + $_.FullName + '"' }
    $response += $files | ForEach-Object { '"' + $_.FullName + '"' }
    $path = Join-Path $output ($name + '.rsp')
    [IO.File]::WriteAllLines($path, $response, [Text.UTF8Encoding]::new($false))
    & $compilerHost $compiler ('@' + $path)
    if ($LASTEXITCODE -ne 0) { throw "Compilation failed: $name" }
}
$library = Join-Path $output 'Jalsa.Rules.dll'
Compile 'rules' @('/target:library',('/out:"' + $library + '"')) $unityRefs $sources
$testAssembly = Join-Path $output 'Jalsa.Rules.Tests.dll'
$testRefs = @('System.Private.CoreLib.dll','System.Runtime.dll','System.Console.dll','System.Collections.dll','System.Linq.dll','System.ObjectModel.dll','System.Runtime.Extensions.dll','netstandard.dll','mscorlib.dll' | ForEach-Object { Get-Item -LiteralPath (Join-Path $runtime $_) }) + @(Get-Item -LiteralPath $library)
Compile 'tests' @('/target:exe',('/out:"' + $testAssembly + '"')) $testRefs @(Get-Item -LiteralPath (Join-Path $workspace 'tests\Jalsa.Rules.Tests\Program.cs'))
[IO.File]::WriteAllText((Join-Path $output 'Jalsa.Rules.Tests.runtimeconfig.json'), '{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"8.0.10"}}}')
$result = @(& 'C:\Program Files\dotnet\dotnet.exe' $testAssembly 2>&1)
$testExit = $LASTEXITCODE
$result | ForEach-Object { Write-Output $_ }
$result | Set-Content -Encoding UTF8 (Join-Path $output 'results.txt')
if ($testExit -ne 0) { throw 'Rules executable specifications failed.' }
$replay = [regex]::Match(($result -join "`n"), 'DETAIL replay rounds=(\d+) commands=(\d+)')
if (!$replay.Success) { throw 'Missing replay evidence in test output.' }
$evidence = [ordered]@{
    status='PASS'; date=(Get-Date -Format 'yyyy-MM-dd'); scope='Local Ronda rules, opening replacement and practice; no server/device/SDK/NUnit claim'
    compiler='Installed Unity 6000.3.29f1 Roslyn, C#9, no Unity engine references'; runtime='Microsoft.NETCore.App 8.0.10'
    sdkBuildTested=$false; netStandard21SdkBuildTested=$false; nunitDiscoveryTested=$false
    passed=@($result | Where-Object { "$_" -like 'PASS *' }).Count
    replayRounds=[int]$replay.Groups[1].Value; replayCommands=[int]$replay.Groups[2].Value
    sources=@($sources + @(Get-Item -LiteralPath (Join-Path $workspace 'tests\Jalsa.Rules.Tests\Program.cs')) | ForEach-Object { @{path=$_.FullName.Substring($workspace.Length+1).Replace('\','/');sha256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLower()} })
    results=@($result | ForEach-Object { "$_" })
}
$evidence | ConvertTo-Json -Depth 6 | Set-Content -Encoding UTF8 $evidencePath
Write-Output 'PASS: pure C# source compiled without engine references; executable specifications ran. SDK restore, NUnit, IL2CPP, server and devices remain untested.'
