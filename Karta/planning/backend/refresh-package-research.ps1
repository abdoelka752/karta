param([switch]$Refresh)
$ErrorActionPreference='Stop'
if(-not $Refresh){throw 'Use -Refresh explicitly to refresh public NuGet research metadata. No installation occurs.'}
$items=@(
    @{id='microsoft.entityframeworkcore';major='10';role='server persistence'},
    @{id='npgsql.entityframeworkcore.postgresql';major='10';role='server PostgreSQL provider'},
    @{id='npgsql';major='10';role='server PostgreSQL driver'},
    @{id='nunit';major='5';role='external domain tests only'},
    @{id='microsoft.net.test.sdk';major='18';role='external test host only'},
    @{id='nunit3testadapter';major='6';role='external test adapter only'},
    @{id='opentelemetry.extensions.hosting';major='1';role='optional server observability'}
)
$rows=foreach($item in $items){
    $indexUrl='https://api.nuget.org/v3-flatcontainer/'+$item.id+'/index.json'
    $stable=(Invoke-RestMethod -Uri $indexUrl).versions | Where-Object {$_ -notmatch '-'}
    $candidate=$stable | Where-Object {$_.StartsWith($item.major+'.')} | Select-Object -Last 1
    if(-not $candidate){throw ('Missing compatible candidate for '+$item.id)}
    $specUrl='https://api.nuget.org/v3-flatcontainer/'+$item.id+'/'+$candidate+'/'+$item.id+'.nuspec'
    $spec=Invoke-RestMethod -Uri $specUrl
    $licenseNode=$spec.SelectSingleNode("//*[local-name()='metadata']/*[local-name()='license']")
    if(-not $licenseNode){throw ('Missing license metadata for '+$item.id)}
    $groups=@(foreach($group in $spec.SelectNodes("//*[local-name()='dependencies']/*[local-name()='group']")){
        @{targetFramework=$group.GetAttribute('targetFramework');dependencies=@(foreach($dependency in $group.SelectNodes("./*[local-name()='dependency']")){
            @{id=$dependency.GetAttribute('id');version=$dependency.GetAttribute('version')}
        })}
    })
    [pscustomobject]@{id=$item.id;latestStable=$stable[-1];candidate=$candidate;role=$item.role;indexSource=$indexUrl;metadataSource=$specUrl;license=$licenseNode.InnerText;dependencyGroups=$groups;installed=$false;restoreVerified=$false}
}
$snapshot=@{checkedOn=[TimeZoneInfo]::ConvertTimeBySystemTimeZoneId([DateTime]::UtcNow,'Morocco Standard Time').ToString('yyyy-MM-dd');status='RESEARCH_CANDIDATES_NOT_INSTALLED';packages=@($rows);note='Official NuGet index/nuspec metadata only. Restore, vulnerability audit, discovery and runtime compatibility NOT TESTED.'}
[IO.File]::WriteAllText((Join-Path $PSScriptRoot 'nuget-candidates.json'),($snapshot | ConvertTo-Json -Depth 10),[Text.UTF8Encoding]::new($false))
$rows | Select-Object id,latestStable,candidate,license | ConvertTo-Json
