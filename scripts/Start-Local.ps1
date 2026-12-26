[CmdletBinding()]
param([switch]$StartDatabase)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$composeFile = Join-Path $repoRoot 'deploy/docker/compose.dev.yml'
$apiProject = Join-Path $repoRoot 'backend/src/UniSatCom.Retailer.Api/UniSatCom.Retailer.Api.csproj'
$dbContainer = 'unisatcom-retailer-network-postgres-dev-1'
$dbPort = 55433

if (-not $StartDatabase) {
    throw 'Database startup is opt-in. Review existing containers and port 55433, then pass -StartDatabase and set UNISATCOM_DEV_DB_PASSWORD in this shell.'
}
$devPassword = [Environment]::GetEnvironmentVariable('UNISATCOM_DEV_DB_PASSWORD')
if ([string]::IsNullOrWhiteSpace($devPassword)) { throw 'UNISATCOM_DEV_DB_PASSWORD is required in the current shell and must not be committed.' }

$existing = docker ps -a --filter "name=^/$dbContainer$" --format '{{.Names}}'
$portOwner = Get-NetTCPConnection -State Listen -LocalPort $dbPort -ErrorAction SilentlyContinue
if ($portOwner -and @($portOwner | Where-Object LocalAddress -NotIn @('127.0.0.1','::1')).Count -gt 0) {
    throw "Port $dbPort is not bound only to loopback. Inspect existing services; no container was started."
}

$env:UNISATCOM_DEV_DB_PASSWORD = $devPassword
try {
    if (-not $existing) {
        docker compose -p unisatcom-retailer-network -f $composeFile --profile database up -d postgres-dev
        if ($LASTEXITCODE -ne 0) { throw 'Could not start the named UNISATCOM development database.' }
    } else {
        $running = docker inspect --format '{{.State.Running}}' $dbContainer 2>$null
        if ($running -ne 'true') {
            docker start $dbContainer | Out-Null
            if ($LASTEXITCODE -ne 0) { throw 'Could not start the existing UNISATCOM development database container.' }
        }
    }
} finally {
    Remove-Item Env:UNISATCOM_DEV_DB_PASSWORD -ErrorAction SilentlyContinue
}

$ready = $false
for ($attempt = 0; $attempt -lt 30; $attempt++) {
    docker exec $dbContainer pg_isready -U unisatcom_dev -d unisatcom_dev *> $null
    if ($LASTEXITCODE -eq 0) { $ready = $true; break }
    Start-Sleep -Seconds 2
}
if (-not $ready) { throw 'Development PostgreSQL is not ready. Inspect this named development container only.' }

$connection = [Environment]::GetEnvironmentVariable('ConnectionStrings__Development')
if ([string]::IsNullOrWhiteSpace($connection)) {
    $connection = "Host=127.0.0.1;Port=$dbPort;Database=unisatcom_dev;Username=unisatcom_dev;Password=$devPassword;Include Error Detail=false"
}
$env:ConnectionStrings__Development = $connection
$env:ASPNETCORE_ENVIRONMENT = 'Development'
Push-Location $repoRoot
try {
    dotnet run --project $apiProject --no-launch-profile
} finally {
    Pop-Location
    Remove-Item Env:ConnectionStrings__Development -ErrorAction SilentlyContinue
}
