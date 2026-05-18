# Development Script - Start All Services
# Usage: .\scripts\dev.ps1
# Supports both Docker and Podman

Write-Host "🚀 Starting DotNet Template Development Environment..." -ForegroundColor Green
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

# Check if container runtime is running
$runtimeRunning = & $containerCmd info 2>&1 | Out-Null
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ $containerCmd is not running. Please start it first." -ForegroundColor Red
    exit 1
}

Write-Host ""

# Start services using docker-compose or podman-compose
$composeCmd = if ($containerCmd -eq "podman") { "podman-compose" } else { "docker-compose" }

Write-Host "📦 Starting services (PostgreSQL, Redis, Keycloak)..." -ForegroundColor Cyan
& $composeCmd up -d postgres redis keycloak pgadmin redis-commander

if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Failed to start services" -ForegroundColor Red
    exit 1
}

Write-Host "✅ Services started" -ForegroundColor Green
Write-Host ""

# Wait for services to be ready
Write-Host "⏳ Waiting for services to be ready (10 seconds)..." -ForegroundColor Yellow
Start-Sleep -Seconds 10

# Start Backend API
Write-Host "🔧 Starting .NET API..." -ForegroundColor Cyan
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd src/DotnetTemplate.API; dotnet watch run" -WindowStyle Normal

Write-Host "✅ .NET API starting..." -ForegroundColor Green
Write-Host ""

# Wait a bit before starting frontend
Start-Sleep -Seconds 3

# Start Frontend
Write-Host "⚛️  Starting Next.js Frontend..." -ForegroundColor Cyan
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd frontend; npm run dev" -WindowStyle Normal

Write-Host "✅ Next.js Frontend starting..." -ForegroundColor Green
Write-Host ""

# Display access URLs
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Cyan
Write-Host "🌐 Access URLs:" -ForegroundColor Green
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Cyan
Write-Host ""
Write-Host "Frontend:        http://localhost:3000" -ForegroundColor White
Write-Host "Dashboard:       http://localhost:3000/dashboard" -ForegroundColor White
Write-Host "API:             http://localhost:5000" -ForegroundColor White
Write-Host "Swagger:         http://localhost:5000/swagger" -ForegroundColor White
Write-Host "Health Check:    http://localhost:5000/health" -ForegroundColor White
Write-Host ""
Write-Host "pgAdmin:         http://localhost:5050" -ForegroundColor Yellow
Write-Host "  Email:         admin@admin.com" -ForegroundColor Gray
Write-Host "  Password:      admin" -ForegroundColor Gray
Write-Host ""
Write-Host "Redis Commander: http://localhost:8081" -ForegroundColor Yellow
Write-Host ""
Write-Host "Keycloak:        http://localhost:8080" -ForegroundColor Yellow
Write-Host "  Username:      admin" -ForegroundColor Gray
Write-Host "  Password:      admin" -ForegroundColor Gray
Write-Host ""
Write-Host "━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━" -ForegroundColor Cyan
Write-Host ""
Write-Host "✨ Development environment is ready!" -ForegroundColor Green
Write-Host "📝 Press Ctrl+C in the terminal windows to stop services" -ForegroundColor Yellow
Write-Host "🛑 Run .\scripts\stop.ps1 to stop all services" -ForegroundColor Yellow
Write-Host ""

# Made with Bob