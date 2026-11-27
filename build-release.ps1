param(
    [string]$OutputDirectory = 'release'
)

$ErrorActionPreference = 'Stop'

$version = '0.3.0'
$root = $PSScriptRoot
$release = if ([IO.Path]::IsPathRooted($OutputDirectory)) {
    [IO.Path]::GetFullPath($OutputDirectory)
} else {
    [IO.Path]::GetFullPath((Join-Path $root $OutputDirectory))
}
$staging = Join-Path $root '.build\fiveDPI-release'
$publish = Join-Path $staging 'app'
$installerOut = Join-Path $staging 'installer'
$payload = Join-Path $staging 'fiveDPI-payload.zip'

if (Test-Path -LiteralPath $staging) { Remove-Item -LiteralPath $staging -Recurse -Force }
New-Item -ItemType Directory -Force -Path $publish,$installerOut | Out-Null

dotnet publish (Join-Path $root 'discord-only\FiveDpi.DiscordOnly.csproj') `
    -c Release -r win-x64 --self-contained true `
    -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:Version=$version -o $publish
if ($LASTEXITCODE -ne 0) { throw 'FiveDPI publish başarısız.' }

Copy-Item (Join-Path $root 'discord-only\README.md') $publish -Force
Copy-Item (Join-Path $root 'discord-only\UPSTREAM-NOTICES.md') $publish -Force
Get-ChildItem -LiteralPath $publish -Filter '*.pdb' -File | Remove-Item -Force
$publishedEngines = Join-Path $publish 'engines'
if (Test-Path -LiteralPath $publishedEngines) { Remove-Item -LiteralPath $publishedEngines -Recurse -Force }
New-Item -ItemType Directory -Force -Path $publishedEngines | Out-Null
Copy-Item (Join-Path $root 'discord-only\engines\*') $publishedEngines -Recurse -Force
$requiredEngines = @(
    (Join-Path $publishedEngines 'byedpi\ciadpi.exe'),
    (Join-Path $publishedEngines 'proxifyre\ProxiFyre.exe'),
    (Join-Path $publishedEngines 'proxifyre\socksify.dll')
)
if ($requiredEngines | Where-Object { -not (Test-Path -LiteralPath $_) }) {
    throw 'Release payload motor dosyalarını içermiyor.'
}
Compress-Archive -Path (Join-Path $publish '*') -DestinationPath $payload -Force

dotnet publish (Join-Path $root 'installer\FiveDpi.Setup.csproj') `
    -c Release -r win-x64 --self-contained true `
    -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:Version=$version -p:PayloadZip=$payload -o $installerOut
if ($LASTEXITCODE -ne 0) { throw 'FiveDPI Setup publish başarısız.' }

$setup = Join-Path $installerOut 'FiveDPI-Setup.exe'
$releaseExe = Join-Path $release "FiveDPI-Setup-$version-win-x64.exe"
New-Item -ItemType Directory -Force -Path $release | Out-Null
Get-ChildItem -LiteralPath $release -Force | Remove-Item -Recurse -Force
Copy-Item $setup $releaseExe -Force
$hash = (Get-FileHash -Algorithm SHA256 $releaseExe).Hash
Set-Content -LiteralPath "$releaseExe.sha256" -Value "$hash  $(Split-Path $releaseExe -Leaf)" -NoNewline
Remove-Item -LiteralPath $staging -Recurse -Force
Get-Item $releaseExe,"$releaseExe.sha256" | Select-Object FullName,Length
