$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot 'FiveDpi.DiscordOnly.csproj'
$exe = Join-Path $PSScriptRoot 'bin\Release\net10.0-windows\FiveDpi.DiscordOnly.exe'

if (-not (Test-Path -LiteralPath $exe)) {
    dotnet build $project -c Release
    if ($LASTEXITCODE -ne 0) { throw 'FiveDPI derlenemedi.' }
}

Start-Process -FilePath $exe -Verb RunAs
