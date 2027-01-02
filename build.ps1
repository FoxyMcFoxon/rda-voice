$ErrorActionPreference='Stop'
$cs="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$speech=(Get-ChildItem "$env:WINDIR\Microsoft.NET\assembly\GAC_MSIL\System.Speech\*\System.Speech.dll"|Select-Object -First 1).FullName
if(!$speech){throw 'Desktop .NET System.Speech is not installed'}
$dir="$PSScriptRoot\bin"
if(!(Test-Path -LiteralPath $dir)){New-Item $dir -ItemType Directory|Out-Null}
function Invoke-RdaVoiceBuildTool([string]$file,[string]$mode,[string]$outpath){
    $proc=Start-Process -FilePath $file -ArgumentList ('--'+$mode+' "' +$outpath+'"') -PassThru -WindowStyle Hidden
    if(!$proc.WaitForExit(90000)){throw "Timeout in $mode"}
    if($mode -eq 'selftest'){Get-Content -LiteralPath $outpath -Encoding UTF8}
    if($proc.ExitCode -ne 0){throw "Error in $mode"}
}
$compilerArgs=@('/nologo','/codepage:65001','/target:winexe','/platform:anycpu','/optimize+','/reference:System.Drawing.dll','/reference:System.Windows.Forms.dll',"/reference:$speech","/resource:$PSScriptRoot\Commands.tsv,RdaVoice.Commands.tsv")
$src=@("$PSScriptRoot\RdaVoice.cs","$PSScriptRoot\Display.cs","$PSScriptRoot\MicChoice.cs","$PSScriptRoot\MicInput.cs")
& $cs @compilerArgs "/out:$dir\RdaIconBuild.exe" @src
if($LASTEXITCODE){throw "Compiler error"}
Invoke-RdaVoiceBuildTool "$dir\RdaIconBuild.exe" 'icon' "$dir\RdaVoice.ico"
& $cs @compilerArgs "/out:$dir\RDA Voice.exe" "/win32icon:$dir\RdaVoice.ico" @src
if($LASTEXITCODE){throw "Compiler error"}
Invoke-RdaVoiceBuildTool "$dir\RDA Voice.exe" 'preview' "$dir\previews"
Invoke-RdaVoiceBuildTool "$dir\RDA Voice.exe" 'selftest' "$dir\Recognition.txt"
