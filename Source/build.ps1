param([string]$Game='C:\Program Files (x86)\Steam\steamapps\common\Kerbal Space Program')
$ErrorActionPreference='Stop'
$refs=@('Assembly-CSharp','UnityEngine','UnityEngine.CoreModule','UnityEngine.IMGUIModule','UnityEngine.InputLegacyModule','UnityEngine.TextRenderingModule','UnityEngine.UI','UnityEngine.PhysicsModule','UnityEngine.AnimationModule')|ForEach-Object {"/reference:$Game\KSP_x64_Data\Managed\$_.dll"}
Push-Location $PSScriptRoot
try {
 New-Item -ItemType Directory -Force ../GameData/AdaptiveGroundAnchor/Plugins | Out-Null
 $csc="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
 & $csc /nologo /optimize+ /codepage:65001 /target:library /out:../GameData/AdaptiveGroundAnchor/Plugins/AdaptiveGroundAnchor.dll $refs Anchor.cs Panel.cs Policy.cs
 if($LASTEXITCODE){throw 'Compile failed'}
 $test=Join-Path $env:TEMP ("AGA-"+[guid]::NewGuid()+".exe")
 & $csc /nologo /codepage:65001 /target:exe "/out:$test" Policy.cs Tests.cs
 if($LASTEXITCODE){throw 'Test compile failed'}
 & $test
 if($LASTEXITCODE){throw 'Tests failed'}
 Remove-Item -LiteralPath $test
} finally { Pop-Location }
