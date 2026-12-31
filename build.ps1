$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$cs="$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$speech=(Get-ChildItem "$env:WINDIR\Microsoft.NET\assembly\GAC_MSIL\System.Speech\*\System.Speech.dll"|Select-Object -First 1).FullName
if(!$speech){throw 'Desktop .NET System.Speech is not installed'}
$dir="$PSScriptRoot\bin"
if(!(Test-Path -LiteralPath $dir)){New-Item $dir -ItemType Directory|Out-Null}
& $cs /nologo /codepage:65001 /target:winexe /platform:anycpu /optimize+ /reference:System.Drawing.dll /reference:System.Windows.Forms.dll "/reference:$speech" "/out:$dir\RDA Voice.exe" "$PSScriptRoot\RdaVoice.cs"
if($LASTEXITCODE){throw "Compiler error"}
$proc=Start-Process -FilePath "$dir\RDA Voice.exe" -ArgumentList ('--selftest "' + $dir + '\Recognition.txt"') -PassThru -WindowStyle Hidden
if(!$proc.WaitForExit(90000)){throw "Synthetic QA timeout"}
Get-Content -LiteralPath "$dir\Recognition.txt" -Encoding UTF8
if($proc.ExitCode -ne 0){throw "Synthetic recognition or Parker routing check failed."}
