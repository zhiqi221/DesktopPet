# Run from PowerShell after closing the resident.
[CmdletBinding()]
param([string]$OutputName = '栗子.exe')
$ErrorActionPreference = 'Stop'
$framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$compiler = Join-Path $framework 'csc.exe'
$references = @(
    "/r:$framework\WPF\PresentationCore.dll"
    "/r:$framework\WPF\PresentationFramework.dll"
    "/r:$framework\WPF\WindowsBase.dll"
    "/r:$framework\System.Xaml.dll"
    "/r:$framework\System.Drawing.dll"
    "/r:$framework\System.Windows.Forms.dll"
)
if ($OutputName -notmatch '^[^\\/:*?"<>|]+\.exe$') { throw 'Use an executable file name.' }
Push-Location -LiteralPath (Split-Path -Path $PSScriptRoot -Parent)
try {
    & $compiler /nologo /codepage:65001 /optimize+ @references /target:winexe /win32manifest:src\Chestnut.manifest /win32icon:src\Chestnut.ico /resource:src\Snow\Snow.layers,Snow.layers "/out:$OutputName" src\*.cs
    if ($LASTEXITCODE -ne 0) { throw "Build failed with exit code $LASTEXITCODE" }
    Get-Item -LiteralPath $OutputName | Select-Object FullName,Length
}
finally { Pop-Location }
