param([string]$Version="0.1.0-preview.11")
$ErrorActionPreference='Stop'
if($Version -notmatch '^[a-zA-Z0-9][a-zA-Z0-9.-]{0,50}$'){throw 'Invalid version'}
$root=(Resolve-Path "$PSScriptRoot\..").Path
$build=Join-Path $root 'build'
$dist=Join-Path $root 'dist'
New-Item -ItemType Directory -Force $dist|Out-Null
Add-Type -AssemblyName System.IO.Compression.FileSystem
$utf=[Text.UTF8Encoding]::new($false)
foreach($n in 1,2){
    $game=if($n -eq 1){'Home-Alone'}else{'Norwood-Hitchhike'}
    $name="Fears-to-Fathom-EP$n-$game-zh-CN-$Version"
    $zip=Join-Path $dist "$name.zip"
    if(Test-Path -LiteralPath $zip){throw "Already packaged: $zip"}
    $launcher=Join-Path $build "launch$n"
    $list=[ordered]@{}
    foreach($part in '一键安装','手动安装','校验安装','卸载汉化'){
        $list["$part.exe"]=Join-Path $launcher "$part.exe"
    }
    $list["ep$n/Magius.FTF.dll"]=Join-Path $build "ep$n\Magius.FTF.dll"
    if($n -eq 1){
        $list['ep1/MagiusSC.ttf']=Join-Path $build 'MagiusSC.ttf'
        $list['ep1/OFL.txt']=Join-Path $build 'OFL.txt'
    }
    $list['Mono.Cecil.dll']=Join-Path $build 'Mono.Cecil.dll'
    $list['Mono.Cecil.LICENSE.txt']=Join-Path $build 'Mono.Cecil.LICENSE.txt'
    $list['使用说明.txt']=Join-Path $launcher 'guide.txt'
    $list['Feedback.html']=Join-Path $launcher 'Feedback.html'
    $guide=[IO.File]::ReadAllText("$root\docs\EP$n.txt").Replace('{version}',$Version)
    [IO.File]::WriteAllText($list['使用说明.txt'],$guide,[Text.UTF8Encoding]::new($true))
    $form=[IO.File]::ReadAllText("$root\docs\Feedback.html").Replace('let episode=1,',"let episode=$n,")
    if($Version -ne '0.1.0-preview.11'){$form=$form.Replace('<option value="other">','<option value="other" selected>')}
    [IO.File]::WriteAllText($list['Feedback.html'],$form,$utf)
    foreach($f in $list.Values){if(!(Test-Path -LiteralPath $f -PathType Leaf)){throw "Missing $f"}}
    $temp=Join-Path $dist ("pending-"+[guid]::NewGuid().ToString('N')+'.zip')
    try{
        $a=[IO.Compression.ZipFile]::Open($temp,'Create',$utf)
        try{
            foreach($key in $list.Keys){
                [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($a,$list[$key],"$name/$key")|Out-Null
            }
        }finally{$a.Dispose()}
        [IO.File]::Move($temp,$zip)
    }finally{if(Test-Path -LiteralPath $temp){Remove-Item -LiteralPath $temp}}
    Get-FileHash -LiteralPath $zip|Select-Object Hash,Path
}
