# Status Script - Check Status of All Services
# Usage: .\scripts\status.ps1
# Supports both Docker and Podman

Write-Host "📊 Checking DotNet Template Services Status..." -ForegroundColor Cyan
Write-Host ""

# Detect container runtime (Docker or Podman)
$containerCmd = "docker"
if (Get-Command podman -ErrorAction SilentlyContinue) {
    $containerCmd = "podman"
    Write-Host "✅ Using Podman" -ForegroundColor Green
} elseif (Get-Command docker -ErrorAction SilentlyContinue) {
    $containerCmd = "docker"
    Write-Host "✅ Using Docker" -ForegroundColor Green
} else {
    Write-Host "❌ Neither Docker nor Podman is installed" -ForegroundColor Red
    exit 1
}

Write-Host ""

# Use docker-compose or podman-compose
$composeCmd = if ($containerCmd -eq "podman") { "podman-compose" } else { "docker-compose" }

# Show container status
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Cyan
Write-Host "Container Services:" -ForegroundColor Green
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Cyan
& $composeCmd ps

Write-Host ""
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Cyan
Write-Host "Service Health Checks:" -ForegroundColor Green
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Cyan
Write-Host ""

# Check PostgreSQL
Write-Host "PostgreSQL:      " -NoNewline
try {
    $response = Invoke-WebRequest -Uri "http://localhost:5432" -TimeoutSec 2 -ErrorAction SilentlyContinue
    Write-Host "✅ Running" -ForegroundColor Green
} catch {
    if ($_.Exception.Message -like "*actively refused*") {
        Write-Host "❌ Not Running" -ForegroundColor Red
    } else {
        Write-Host "✅ Running (connection refused is normal)" -ForegroundColor Green
    }
}

# Check Redis
Write-Host "Redis:           " -NoNewline
try {
    $response = Invoke-WebRequest -Uri "http://localhost:6379" -TimeoutSec 2 -ErrorAction SilentlyContinue
    Write-Host "✅ Running" -ForegroundColor Green
} catch {
    if ($_.Exception.Message -like "*actively refused*") {
        Write-Host "❌ Not Running" -ForegroundColor Red
    } else {
        Write-Host "✅ Running (connection refused is normal)" -ForegroundColor Green
    }
}

# Check Keycloak
Write-Host "Keycloak:        " -NoNewline
try {
    $response = Invoke-WebRequest -Uri "http://localhost:8080" -TimeoutSec 2 -ErrorAction SilentlyContinue
    Write-Host "✅ Running" -ForegroundColor Green
} catch {
    Write-Host "❌ Not Running" -ForegroundColor Red
}

# Check pgAdmin
Write-Host "pgAdmin:         " -NoNewline
try {
    $response = Invoke-WebRequest -Uri "http://localhost:5050" -TimeoutSec 2 -ErrorAction SilentlyContinue
    Write-Host "✅ Running" -ForegroundColor Green
} catch {
    Write-Host "❌ Not Running" -ForegroundColor Red
}

# Check Redis Commander
Write-Host "Redis Commander: " -NoNewline
try {
    $response = Invoke-WebRequest -Uri "http://localhost:8081" -TimeoutSec 2 -ErrorAction SilentlyContinue
    Write-Host "✅ Running" -ForegroundColor Green
} catch {
    Write-Host "❌ Not Running" -ForegroundColor Red
}

# Check .NET API
Write-Host "API:             " -NoNewline
try {
    $response = Invoke-WebRequest -Uri "http://localhost:5000/health" -TimeoutSec 2 -ErrorAction SilentlyContinue
    Write-Host "✅ Running" -ForegroundColor Green
} catch {
    Write-Host "❌ Not Running" -ForegroundColor Red
}

# Check Frontend
Write-Host "Frontend:        " -NoNewline
try {
    $response = Invoke-WebRequest -Uri "http://localhost:3000" -TimeoutSec 2 -ErrorAction SilentlyContinue
    Write-Host "✅ Running" -ForegroundColor Green
} catch {
    Write-Host "❌ Not Running" -ForegroundColor Red
}

Write-Host ""
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Cyan
Write-Host ""

# Made with Bob