param([string]$Library="C:\Program Files (x86)\Steam\steamapps\common",[string]$Cecil,[string]$License)
$ErrorActionPreference='Stop'
Set-Location "$PSScriptRoot\.."
$compiler="$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
New-Item -ItemType Directory -Force build|Out-Null
foreach($n in 1,2){
 $data=(Get-ChildItem -LiteralPath "$Library\Fears to Fathom - Episode $n" -Directory -Filter '*_Data').FullName
 if (!$data){throw "Missing Episode $n"}
 $refs=@('mscorlib','System','System.Core','netstandard','UnityEngine','UnityEngine.CoreModule','UnityEngine.PhysicsModule','UnityEngine.IMGUIModule','UnityEngine.UI','UnityEngine.UIModule','UnityEngine.TextRenderingModule','UnityEngine.TextCoreModule','Unity.TextMeshPro')|ForEach-Object{"/r:$data\Managed\$_.dll"}
 if($n -eq 2){$refs+="/r:$data\Managed\UnityEngine.VideoModule.dll";$refs+="/r:$data\Managed\UnityEngine.AudioModule.dll";$refs+="/resource:locale\ep2-local.tsv,local.tsv";$refs+="src\LocalChinese.cs"}
 New-Item -ItemType Directory -Force "build\ep$n" |Out-Null
 & $compiler /nologo /target:library /optimize+ /noconfig /nostdlib+ /codepage:65001 "/define:EP$n" "/out:build\ep$n\Magius.FTF.dll" "/resource:locale\ep$n.tsv,zh.tsv" @refs src\Chinese.cs src\Clues.cs src\Broadcast.cs src\Menu.cs src\Hall.cs
 if($LASTEXITCODE){throw "Episode $n runtime"}
}
if($Cecil){
 Copy-Item -LiteralPath $Cecil build\Mono.Cecil.dll -Force
 Copy-Item -LiteralPath $License build\Mono.Cecil.LICENSE.txt -Force
}
Copy-Item docs\OFL.txt build\OFL.txt -Force
if(Test-Path src\Patch.cs){
 & $compiler /nologo /optimize+ /codepage:65001 /out:build\FTF-ZH.exe /reference:build\Mono.Cecil.dll /r:System.Windows.Forms.dll src\Patch.cs
 if($LASTEXITCODE){throw 'Installer'}
}
