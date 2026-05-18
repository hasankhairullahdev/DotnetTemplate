# Clean Script - Clean All Data and Containers
# Usage: .\scripts\clean.ps1
# WARNING: This will delete all data including database!
# Supports both Docker and Podman

Write-Host "🧹 Cleaning DotNet Template Environment..." -ForegroundColor Yellow
Write-Host ""
Write-Host "⚠️  WARNING: This will delete:" -ForegroundColor Red
Write-Host "   - All containers" -ForegroundColor Red
Write-Host "   - All volumes (including database data)" -ForegroundColor Red
Write-Host "   - All networks" -ForegroundColor Red
Write-Host ""

$confirmation = Read-Host "Are you sure you want to continue? (yes/no)"
if ($confirmation -ne "yes") {
    Write-Host "❌ Cancelled" -ForegroundColor Yellow
    exit 0
}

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

# Stop and remove containers, networks, volumes
Write-Host "🗑️  Removing containers, networks, and volumes..." -ForegroundColor Cyan
& $composeCmd down -v

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Cleanup completed" -ForegroundColor Green
} else {
    Write-Host "⚠️  Cleanup completed with warnings" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "💡 Additional cleanup options:" -ForegroundColor Cyan
Write-Host "   - Frontend node_modules: Remove frontend/node_modules folder" -ForegroundColor Gray
Write-Host "   - .NET build artifacts: Run 'dotnet clean' in src/DotnetTemplate.API" -ForegroundColor Gray
Write-Host ""

# Made with Bob