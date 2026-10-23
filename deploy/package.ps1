<#
.SYNOPSIS
Publishes a Release build for Linux x64 and packages it as rikku.tgz in the repo root.

.DESCRIPTION
The package is framework-dependent: the server needs the ASP.NET Core 10 runtime installed.

UtilFiles/alias.txt and UtilFiles/settings.txt are left out by default, because the bot edits
them on the server and shipping them would overwrite those changes.

.PARAMETER IncludeUtilFiles
Ship the repo's alias.txt and settings.txt, replacing the server's copies when extracted.
#>
param([switch]$IncludeUtilFiles)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot

Push-Location $root
try {
    if (Test-Path publish) { Remove-Item -Recurse -Force publish }

    dotnet publish ProjectNoctis/ProjectNoctis.csproj -c Release -r linux-x64 --self-contained false -o publish
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed" }

    Copy-Item deploy/start.sh publish/

    if (-not $IncludeUtilFiles) {
        Remove-Item publish/UtilFiles/alias.txt, publish/UtilFiles/settings.txt
    }

    # Relative paths only: GNU tar (e.g. from Git Bash) reads "C:\..." as a remote host.
    tar -czf rikku.tgz -C publish .
    if ($LASTEXITCODE -ne 0) { throw "tar failed" }

    Write-Host "Created $(Join-Path $root 'rikku.tgz')"
}
finally {
    Pop-Location
}
