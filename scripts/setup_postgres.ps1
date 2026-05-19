# =============================================================================
# CQRS.MarketTelemetry — First-time Setup Script
#
# Run from the solution root:
#   .\scripts\setup_postgres.ps1
#
# What this script does:
#   1. Copies .env.template → .env (if .env does not exist yet)
#   2. Prompts you to configure .env before continuing
#   3. Creates the ./certs directory for optional HTTPS certificates
#   4. Starts the Postgres container
# =============================================================================

$ErrorActionPreference = "Stop"

$Root = Split-Path -Parent $PSScriptRoot
$EnvFile = Join-Path $Root ".env"
$TemplateFile = Join-Path $Root ".env.template"
$CertsDir = Join-Path $Root "certs"

Write-Host ""
Write-Host "=== Market Telemetry — Setup ===" -ForegroundColor Cyan

# Step 1: .env
if (-not (Test-Path $EnvFile)) {
    Write-Host ""
    Write-Host "[1/3] .env not found. Creating from template..." -ForegroundColor Yellow
    Copy-Item $TemplateFile $EnvFile
    Write-Host "      .env created successfully." -ForegroundColor Green
    Write-Host ""
    Write-Host "IMPORTANT: Open .env and fill in your values:" -ForegroundColor Magenta
    Write-Host "  - TELEGRAM_BOT_TOKEN and TELEGRAM_CHAT_ID (required)" -ForegroundColor Magenta
    Write-Host "  - POSTGRES_PASSWORD (recommended to change)" -ForegroundColor Magenta
    Write-Host "  - CERT_PATH / CERT_PASSWORD (only if using HTTPS)" -ForegroundColor Magenta
    Write-Host ""
    Write-Host "Once done, run this script again to start the database." -ForegroundColor Yellow
    exit 0
} else {
    Write-Host "[1/3] .env already exists." -ForegroundColor Green
}

# Step 2: certs directory
if (-not (Test-Path $CertsDir)) {
    Write-Host "[2/3] Creating ./certs directory for HTTPS certificates..." -ForegroundColor Yellow
    New-Item -ItemType Directory -Path $CertsDir | Out-Null
    Write-Host "      ./certs created. See certs/README.md for instructions." -ForegroundColor Green
} else {
    Write-Host "[2/3] ./certs directory already exists." -ForegroundColor Green
}

# Step 3: Start Postgres
Write-Host "[3/3] Starting Postgres container..." -ForegroundColor Yellow
Push-Location $Root
docker compose pull db
docker compose up -d db
Pop-Location

Write-Host ""
Write-Host "Setup complete. Postgres is running." -ForegroundColor Green
Write-Host "Run 'docker compose up -d' to start all services." -ForegroundColor Cyan
Write-Host ""
