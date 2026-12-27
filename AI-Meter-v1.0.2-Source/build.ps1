$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$libs="$env:ProgramFiles\Microsoft Office\root\Office16\ADDINS\Microsoft Power Query for Excel Integrated\bin"
if(Test-Path .\Microsoft.Web.WebView2.Core.dll){$libs=$PSScriptRoot}
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /win32icon:AI-Meter.ico /target:exe /platform:x64 /optimize /out:Bridge.exe /r:System.Web.Extensions.dll Bridge.cs ClaudeInput.cs
if($LASTEXITCODE){throw 'Bridge build failed'}
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /win32icon:AI-Meter.ico /target:winexe /platform:x64 /optimize /out:AI-Meter.exe /resource:index.html,index.html "/reference:$libs\Microsoft.Web.WebView2.Core.dll" "/reference:$libs\Microsoft.Web.WebView2.WinForms.dll" /r:System.Web.Extensions.dll Host.cs Sync.cs Gpt.cs Displays.cs Claude.cs
if($LASTEXITCODE){throw 'Build failed'}
$p=Start-Process .\AI-Meter.exe -ArgumentList --test -PassThru -WindowStyle Hidden
if(!$p.WaitForExit(12000)){$p.Kill();throw 'WebView test timeout'}
if($p.ExitCode){Get-Content error.log;throw 'UI test failed'}
'WebView2 tests passed'

