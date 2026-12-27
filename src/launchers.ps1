# Windows .NET Framework 4.x; one immutable episode ID and default action per EXE.
$ErrorActionPreference='Stop'
$root=(Resolve-Path "$PSScriptRoot\..").Path
$compiler="$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$build=Join-Path $root 'build'
function Digest([string]$path){ (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash }
foreach($n in 1,2){
    $runtime=Digest "$build\ep$n\Magius.FTF.dll"
    $cecil=Digest "$build\Mono.Cecil.dll"
    $font=if($n -eq 1){Digest "$build\MagiusSC.ttf"}else{'unused'}
    $output=Join-Path $build "launch$n"
    New-Item -ItemType Directory -Force $output|Out-Null
    $constants='internal static class Bundle {internal const string Runtime="'+$runtime+'", Font="'+$font+'", Cecil="'+$cecil+'";}'
    [IO.File]::WriteAllText("$output\Bundle.cs",$constants,[Text.Encoding]::ASCII)
    foreach($part in @(@('一键安装','AUTO'),@('手动安装','MANUAL'),@('卸载汉化','UNINSTALL'),@('校验安装','CHECKFILES'))){
        $filename=$part[0];$kind=$part[1]
        & $compiler /nologo /target:winexe /optimize+ /langversion:5 /codepage:65001 "/define:EP$n;$kind" "/out:$output\$filename.exe" "/reference:$build\Mono.Cecil.dll" /r:System.Windows.Forms.dll "$PSScriptRoot\SteamLocator.cs" "$PSScriptRoot\Patch.cs" "$output\Bundle.cs"
        if($LASTEXITCODE){throw "EP$n $filename failed"}
    }
}
