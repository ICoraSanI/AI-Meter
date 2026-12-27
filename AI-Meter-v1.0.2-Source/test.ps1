$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /define:TEST /out:Bridge-test.exe /r:System.Web.Extensions.dll Bridge.cs ClaudeInput.cs
if($LASTEXITCODE){throw 'Bridge test compilation failed'}
try {
 node test-claude.js
 if($LASTEXITCODE){throw 'Claude test failed'}
 node test-sync.js
 if($LASTEXITCODE){throw 'Gemini test failed'}
}finally{Remove-Item -LiteralPath .\Bridge-test.exe}
& .\build.ps1
Add-Type -AssemblyName System.Drawing
foreach($name in 'AI-Meter.exe','Bridge.exe'){
 $icon=[System.Drawing.Icon]::ExtractAssociatedIcon("$PSScriptRoot\$name")
 if(!$icon){throw 'Missing Windows icon'}
 $bmp=$icon.ToBitmap()
 if($bmp.GetPixel(16,9).G -lt 100){throw 'Unexpected Windows icon'}
 $bmp.Dispose()
 $icon.Dispose()
}
'Windows app and helper icons verified'
