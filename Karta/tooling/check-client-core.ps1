param([string]$UnityData = 'C:\Program Files\Unity\Hub\Editor\6000.3.29f1\Editor\Data')
$ErrorActionPreference='Stop'
$workspace=Split-Path $PSScriptRoot -Parent
$runtime=Join-Path $workspace 'packages/com.jalsafamily.client-core/Runtime'
$output=Join-Path $PSScriptRoot 'client-core-build/compatibility'
New-Item -ItemType Directory -Force -Path $output|Out-Null
$evidencePath=Join-Path $workspace 'planning/backend/client-core-compatibility.json'
$evidence=[ordered]@{status='RUNNING';scope='C#9 source binding to installed Unity 6000.3.29f1 netstandard2.1 reference assemblies only; not editor/player execution or AOT proof'}
try {
 $references=@(Get-ChildItem -LiteralPath (Join-Path $UnityData 'NetStandard/ref/2.1.0') -Filter '*.dll')
 if($references.Count -eq 0){throw 'Installed Unity netstandard2.1 references not found'}
 $sources=@(Get-ChildItem -LiteralPath $runtime -Filter '*.cs')
 $arguments=@('/nologo','/target:library','/langversion:9','/warnaserror+','/nostdlib+',('/out:"'+(Join-Path $output 'Jalsa.Client.Core.dll')+'"'))
 $arguments+=$references|ForEach-Object {'/reference:"'+$_.FullName+'"'}
 $arguments+=$sources|ForEach-Object {'"'+$_.FullName+'"'}
 $responsePath=Join-Path $output 'compile.rsp'
 [IO.File]::WriteAllLines($responsePath,$arguments,[Text.UTF8Encoding]::new($false))
 $result=@(& (Join-Path $UnityData 'NetCoreRuntime/dotnet.exe') (Join-Path $UnityData 'DotNetSdkRoslyn/csc.dll') ('@'+$responsePath))
 $exit=$LASTEXITCODE;$result|ForEach-Object {Write-Output $_}
 if($exit -ne 0){throw 'Portable client Unity API binding failed'}
 $evidence.status='PASS';$evidence.compilerExit=$exit;$evidence.sourceFiles=$sources.Count
 $evidence.referenceSet='Unity 6000.3.29f1 NetStandard/ref/2.1.0';$evidence.referenceCount=$references.Count
 $evidence.sources=@($sources|ForEach-Object {[ordered]@{name=$_.Name;sha256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant()}})
 Write-Output 'PASS: portable client C#9 binds to installed Unity netstandard2.1 APIs without UnityEngine or net10 references. Runtime/AOT not tested.'
} catch {$evidence.status='FAIL';$evidence.error=$_.Exception.Message;throw}
finally {$evidence|ConvertTo-Json -Depth 6|Set-Content -Encoding UTF8 $evidencePath}
