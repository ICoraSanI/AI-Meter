# Build the Windows x64 portable package and setup from the source repository.
# Run from a PowerShell shell with Python, Node.js, .NET Framework compiler and WebView2 available.
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$dist=Join-Path $PSScriptRoot 'dist'
$stage=Join-Path $dist 'portable'
if(Test-Path -LiteralPath $dist){throw 'dist already exists. Move it aside before creating another release.'}
python compose.py
if($LASTEXITCODE){throw 'UI generation failed'}
& .\test.ps1
New-Item -ItemType Directory -Path $stage -Force | Out-Null
foreach($name in 'AI-Meter.exe','Bridge.exe','AI-Meter.ico','index.html','README.md','extension','Microsoft.Web.WebView2.Core.dll','Microsoft.Web.WebView2.WinForms.dll','WebView2Loader.dll','THIRD-PARTY-NOTICES.txt'){
 Copy-Item -LiteralPath (Join-Path $PSScriptRoot $name) -Destination $stage -Recurse
}
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'installer\START HERE.txt') -Destination $stage
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip=Join-Path $dist 'AI-Meter-v1.0.2-Windows-x64.zip'
[IO.Compression.ZipFile]::CreateFromDirectory($stage,$zip,[IO.Compression.CompressionLevel]::Optimal,$false)
$setup=Join-Path $dist 'AI-Meter-Setup-v1.0.2-x64.exe'
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /optimize "/out:$setup" "/win32icon:$PSScriptRoot\AI-Meter.ico" "/resource:$zip,payload.zip" /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /r:System.Windows.Forms.dll installer\Setup.cs
if($LASTEXITCODE){throw 'Setup build failed'}
$p=Start-Process $setup -ArgumentList --verify -PassThru -WindowStyle Hidden
if(!$p.WaitForExit(15000)){$p.Kill();throw 'Setup verification timed out'}
if($p.ExitCode){throw 'Setup verification failed'}
'Created portable ZIP and setup EXE in dist.'
