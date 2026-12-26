# Additional integration test, independent of the native player.
# Use PowerShell 7 and the matching Windows Steam EP2 Data folder.
param(
    [Parameter(Mandatory=$true)][string]$Data,
    [string]$Runtime="$PSScriptRoot\..\build\ep2\Magius.FTF.dll",
    [string]$TempRoot=[IO.Path]::GetTempPath(),
    [string]$ProbeOnly
)
$ErrorActionPreference='Stop'
if($PSVersionTable.PSVersion.Major -lt 7){ throw 'Use PowerShell 7.' }
[Diagnostics.Process]::GetCurrentProcess().PriorityClass='BelowNormal'
$rel='StreamingAssets\aa\StandaloneWindows64\localization-string-tables-chinese(simplified)(zh-hans)_assets_all.bundle'
$original=Join-Path $Data $rel
$fingerprint='DBC5C4F225BFB2623033C5C5B539119D285639B9D10E0F4E19E0259C395443F5'
if((Get-FileHash -LiteralPath $original).Hash -ne $fingerprint){ throw 'Not the supported EP2 language file.' }
$base=(Resolve-Path -LiteralPath $TempRoot).Path
$leaf='FTF-local-'+[guid]::NewGuid().ToString('N')
$dir=Join-Path $base $leaf
$dataTest=Join-Path $dir 'Probe_Data'
$asset=Join-Path $dataTest $rel
$lib=Join-Path $dataTest 'Managed\Magius.FTF.dll'
$core=(Resolve-Path -LiteralPath (Join-Path $Data 'Managed\UnityEngine.CoreModule.dll')).Path
$index=Get-Content -LiteralPath "$PSScriptRoot\..\locale\ep2-local.tsv" -Encoding utf8
$sha=[Security.Cryptography.SHA256]::Create()
$plain=[Collections.Generic.Dictionary[string,string]]::new([StringComparer]::Ordinal)
$expected=[Collections.Generic.Dictionary[string,string]]::new([StringComparer]::Ordinal)
foreach($row in (Get-Content -LiteralPath "$PSScriptRoot\..\locale\ep2.tsv" -Encoding utf8)){
    $key,$value=$row.Split([char]9)
    $val=$value.Replace('\r',([string][char]13)).Replace('\n',([string][char]10))
    $plain.Add($key,[BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($val))).Replace('-',''))
    $expected.Add($key,$plain[$key])
}
$seen=[Collections.Generic.HashSet[string]]::new()
foreach($row in $index){
    $key,$offset,$rule,$want=$row.Split([char]9)
    if(!$seen.Add($key) -or !$plain.ContainsKey($key) -or $want -ceq $plain[$key] -or $want -cnotmatch '^[0-9A-F]{64}$'){throw 'Bad selection'}
    $expected[$key]=$want
}
if(!$index.Count -or $plain.Count -ne 638){throw 'Unexpected size'}
function Probe([string]$mode,[bool]$useLocal){
    $ctx=[System.Runtime.Loader.AssemblyLoadContext]::new('FTF-'+$mode,$true)
    try{
        $null=$ctx.LoadFromAssemblyPath($core)
        $asm=$ctx.LoadFromAssemblyPath($lib)
        $type=$asm.GetType('Magius.Chinese',$true)
        $flags=[Reflection.BindingFlags]'Static,NonPublic'
        $dataMap=$type.GetField('data',$flags).GetValue($null)
        $count=$type.GetField('LocalEntries',$flags).GetValue($null)
        $target=$plain
        $changed=0
        if($useLocal){$target=$expected;$changed=$index.Count}
        if($count -ne $changed -or $dataMap.Count -ne $target.Count){throw "$mode count=$count table=$($dataMap.Count)"}
        foreach($entry in $target.GetEnumerator()){
            $actual=[BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($dataMap[$entry.Key]))).Replace('-','')
            if($actual -cne $entry.Value){throw "$mode missed $($entry.Key)"}
        }
        "$mode local=$count verified=$($target.Count)"
    }finally{$ctx.Unload()}
}
if($ProbeOnly){
    $lib=(Resolve-Path -LiteralPath $Runtime).Path
    Probe $ProbeOnly ($ProbeOnly -ceq 'supported')
    $sha.Dispose()
    return
}
function Check([string]$mode){
    # Release the Windows file mapping before deleting the private copy.
    & "$PSHOME\pwsh.exe" -NoProfile -NonInteractive -File $PSCommandPath -Data $Data -Runtime $lib -ProbeOnly $mode
    if($LASTEXITCODE){throw "Probe failed: $mode"}
}
if(Test-Path -LiteralPath $dir){throw 'Temporary directory exists'}
try{
    $null=[IO.Directory]::CreateDirectory((Split-Path $lib))
    $null=[IO.Directory]::CreateDirectory((Split-Path $asset))
    Copy-Item -LiteralPath $Runtime -Destination $lib
    Check 'missing'
    $bytes=[IO.File]::ReadAllBytes($original)
    [IO.File]::WriteAllBytes($asset,$bytes)
    Check 'supported'
    $bytes[200]=$bytes[200] -bxor 1
    [IO.File]::WriteAllBytes($asset,$bytes)
    Check 'different'
    [IO.File]::WriteAllBytes($asset,[byte[]](1,2,3,4))
    Check 'short'
    if((Get-FileHash -LiteralPath $original).Hash -ne $fingerprint){throw 'Unexpected change to original'}
}finally{
    $sha.Dispose()
    # Remove only two files and the now-empty directories created above.
    foreach($p in $lib,$asset){if([IO.File]::Exists($p)){[IO.File]::Delete($p)}}
    foreach($sub in 'Managed','StreamingAssets\aa\StandaloneWindows64','StreamingAssets\aa','StreamingAssets'){
        $p=Join-Path $dataTest $sub
        if([IO.Directory]::Exists($p)){[IO.Directory]::Delete($p)}
    }
    foreach($p in $dataTest,$dir){if([IO.Directory]::Exists($p)){[IO.Directory]::Delete($p)}}
}
