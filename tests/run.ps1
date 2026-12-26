# Source-only tests. No Unity install, native game, save data or Steam API.
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path "$PSScriptRoot\..").Path
$compiler = "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (!(Test-Path -LiteralPath $compiler)) { throw 'Windows x64 .NET Framework compiler not found.' }
$testDir = Join-Path $root 'build\tests'
New-Item -ItemType Directory -Force -Path $testDir | Out-Null
$exe = Join-Path $testDir 'ReadAndSwitch.exe'
& $compiler /nologo /target:exe /main:Run /define:EP2 /codepage:65001 /optimize+ "/out:$exe" `
    "/resource:$root\locale\ep2.tsv,zh.tsv" "/resource:$root\locale\ep2-local.tsv,local.tsv" "$root\src\LocalChinese.cs" "$root\src\Chinese.cs" "$root\src\Clues.cs" "$root\src\Broadcast.cs" "$root\src\Menu.cs" "$root\src\Hall.cs" `
    "$PSScriptRoot\ViewDoubles.cs" "$PSScriptRoot\ReadingTests.cs" "$PSScriptRoot\LanguageTests.cs" "$PSScriptRoot\MenuTests.cs" "$PSScriptRoot\HallTests.cs" "$PSScriptRoot\ReentryTests.cs" "$PSScriptRoot\TransitionTests.cs" "$PSScriptRoot\WorldSignTests.cs" "$PSScriptRoot\CarryTests.cs" "$PSScriptRoot\RoadMessageTests.cs"
if ($LASTEXITCODE) { throw 'Test build failed.' }
& $exe
if ($LASTEXITCODE) { throw 'Reading or language regression.' }
