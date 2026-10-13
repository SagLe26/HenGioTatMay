# Builds the app and the single-file installer.
# Usage (PowerShell, from this folder):  .\build-installer.ps1
# Output: dist\CaiDat-HenGioTatMay.exe
$ErrorActionPreference = "Stop"
$root = $PSScriptRoot

$appBin = Join-Path $root "src\ShutdownTimer\bin\Release"
if (Test-Path $appBin) { Remove-Item $appBin -Recurse -Force }

dotnet build (Join-Path $root "src\ShutdownTimer\ShutdownTimer.csproj") -c Release -nologo -v q
if ($LASTEXITCODE -ne 0) { throw "Building the app failed" }

dotnet build (Join-Path $root "src\Installer\Installer.csproj") -c Release -nologo -v q
if ($LASTEXITCODE -ne 0) { throw "Building the installer failed" }

$dist = Join-Path $root "dist"
New-Item -ItemType Directory -Force $dist | Out-Null
Copy-Item (Join-Path $root "src\Installer\bin\Release\net48\CaiDat-HenGioTatMay.exe") $dist -Force
Write-Host "Done: $dist\CaiDat-HenGioTatMay.exe"
