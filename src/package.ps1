param([string]$Version="0.1.0-preview.10-rc.1")
$ErrorActionPreference="Stop"
Set-Location "$PSScriptRoot\.."
foreach($task in "Install","Verify","Restore"){
  [IO.File]::WriteAllLines("$PWD\build\$task.cmd",[string[]](Get-Content "src\$task.cmd"),[Text.Encoding]::ASCII)
}
Copy-Item docs\GUIDE.md build\README.md -Force
Copy-Item docs\Feedback.html build\Feedback.html -Force
$items=@("FTF-ZH.exe","ep1\Magius.FTF.dll","ep2\Magius.FTF.dll","MagiusSC.ttf","Mono.Cecil.dll","Mono.Cecil.LICENSE.txt","OFL.txt","README.md","Feedback.html","Install.cmd","Verify.cmd","Restore.cmd")
New-Item -ItemType Directory -Force dist|Out-Null
$out="$PWD\dist\Fears-to-Fathom-zh-CN-$Version.zip"
Add-Type -AssemblyName System.IO.Compression.FileSystem
if(Test-Path $out){throw 'ZIP already exists. Choose a new version.'}
$archive=[IO.Compression.ZipFile]::Open($out,'Create')
try{foreach($item in $items){
 [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive,"$PWD\build\$item",$item.Replace('\','/'))|Out-Null
}}finally{$archive.Dispose()}
Get-FileHash $out | Select-Object Hash,Path
