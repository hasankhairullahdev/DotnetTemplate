# Stop Script - Stop All Services
# Usage: .\scripts\stop.ps1
# Supports both Docker and Podman

Write-Host "🛑 Stopping DotNet Template Development Environment..." -ForegroundColor Yellow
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

# Stop services using docker-compose or podman-compose
$composeCmd = if ($containerCmd -eq "podman") { "podman-compose" } else { "docker-compose" }

Write-Host "📦 Stopping all services..." -ForegroundColor Cyan
& $composeCmd down

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ All services stopped" -ForegroundColor Green
} else {
    Write-Host "⚠️  Some services may still be running" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "💡 Note: .NET API and Frontend processes need to be stopped manually" -ForegroundColor Yellow
Write-Host "   Press Ctrl+C in their terminal windows" -ForegroundColor Gray
Write-Host ""

# Made with Bob