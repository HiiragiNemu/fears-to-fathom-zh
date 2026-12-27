param([switch]$Live)
$ErrorActionPreference = 'Stop'
$parent=(Resolve-Path -LiteralPath ([IO.Path]::GetTempPath())).Path
$leaf='ftf-test-'+[guid]::NewGuid().ToString('N')
$root=Join-Path $parent $leaf
$proc = [Diagnostics.Process]::GetCurrentProcess()
$old = $proc.PriorityClass
$oldTemp = $env:TEMP; $oldTmp = $env:TMP
$null = New-Item -ItemType Directory -Path $root
try {
    $proc.PriorityClass = 'BelowNormal'
    [IO.File]::WriteAllText((Join-Path $root "test.sentinel"),$leaf)
    $env:TEMP = $env:TMP = $root
    $exe = Join-Path $root 'check.exe'
    $csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
    & $csc /nologo /langversion:5 /warnaserror+ /target:exe "/out:$exe" "$PSScriptRoot\..\src\SteamLocator.cs" "$PSScriptRoot\LocatorTests.cs"
    if ($LASTEXITCODE) {throw 'Compilation failed'}
    'csc /langversion:5 /warnaserror+ exit=0'
    $homeDir = Join-Path $root 'Steam\steamapps\common\Home'
    $null = New-Item -ItemType Directory -Path $homeDir
    $null = New-Item -ItemType Junction -Path (Join-Path $root 'LinkedSteam') -Target (Join-Path $root 'Steam')
    $null = New-Item -ItemType Junction -Path (Join-Path $root 'Steam\steamapps\common\Alias') -Target $homeDir
    & $exe $root
    if ($LASTEXITCODE) {throw 'Tests failed'}
    'check.exe <scratch> exit=0'
    if ($Live) {
        & $exe --live
        if ($LASTEXITCODE) {throw 'Discovery failed'}
        'check.exe --live exit=0'
    }
} finally {
    $env:TEMP = $oldTemp; $env:TMP = $oldTmp
    $proc.PriorityClass = $old
    $resolved = (Resolve-Path -LiteralPath $root).Path
    if ($resolved -ceq $root -and (Split-Path $resolved -Leaf) -ceq $leaf -and [IO.File]::ReadAllText((Join-Path $resolved 'test.sentinel')) -ceq $leaf) {
        foreach ($link in @('LinkedSteam','Steam\steamapps\common\Alias')) {
            $p = Join-Path $resolved $link
            if (Test-Path -LiteralPath $p) { [IO.Directory]::Delete($p) }
        }
        Remove-Item -LiteralPath $resolved -Force -Recurse
        if (Test-Path -LiteralPath $resolved) { throw 'Cleanup failed' }
        'scratch removed'
    }
}
