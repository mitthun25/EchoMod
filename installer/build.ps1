# Builds EchoMod executable distribution:
# Publishes EchoMod.App self-contained for Windows x64 (no .NET runtime installation required).
param()
$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent
$artifacts = Join-Path $root "artifacts"
$publish = Join-Path $artifacts "EchoMod-win-x64"

if (Test-Path $artifacts) { Remove-Item $artifacts -Recurse -Force }
New-Item -ItemType Directory -Force -Path $artifacts

Write-Host "Publishing EchoMod.App win-x64 self-contained..."
dotnet publish (Join-Path $root "EchoMod.App") -c Release -r win-x64 --self-contained -o $publish -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -nologo -v q
if ($LASTEXITCODE -ne 0) { throw "Build failed" }

Get-ChildItem $publish -Filter *.pdb | Remove-Item

$zipFile = Join-Path $artifacts "EchoMod-v1.0.0-win-x64.zip"
Write-Host "Creating release archive: $zipFile..."
Add-Type -AssemblyName System.IO.Compression.FileSystem
[IO.Compression.ZipFile]::CreateFromDirectory($publish, $zipFile, [IO.Compression.CompressionLevel]::Optimal, $false)

Write-Host "Build complete! Artifact generated at: $zipFile"
