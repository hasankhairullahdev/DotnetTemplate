# Logs Script - View Container Logs
# Usage: .\scripts\logs.ps1 [service-name]
# Example: .\scripts\logs.ps1 postgres
# Supports both Docker and Podman

param(
    [string]$Service = ""
)

Write-Host "📋 Viewing Container Logs..." -ForegroundColor Cyan
Write-Host ""

# Detect container runtime (Docker or Podman)
$containerCmd = "docker"
if (Get-Command podman -ErrorAction SilentlyContinue) {
    $containerCmd = "podman"
} elseif (Get-Command docker -ErrorAction SilentlyContinue) {
    $containerCmd = "docker"
} else {
    Write-Host "❌ Neither Docker nor Podman is installed" -ForegroundColor Red
    exit 1
}

# Use docker-compose or podman-compose
$composeCmd = if ($containerCmd -eq "podman") { "podman-compose" } else { "docker-compose" }

if ($Service -eq "") {
    Write-Host "Available services:" -ForegroundColor Yellow
    Write-Host "  - postgres" -ForegroundColor White
    Write-Host "  - redis" -ForegroundColor White
    Write-Host "  - keycloak" -ForegroundColor White
    Write-Host "  - pgadmin" -ForegroundColor White
    Write-Host "  - redis-commander" -ForegroundColor White
    Write-Host ""
    Write-Host "Usage: .\scripts\logs.ps1 [service-name]" -ForegroundColor Gray
    Write-Host "Example: .\scripts\logs.ps1 postgres" -ForegroundColor Gray
    Write-Host ""
    Write-Host "Showing all logs (press Ctrl+C to exit):" -ForegroundColor Cyan
    & $composeCmd logs -f
} else {
    Write-Host "Showing logs for: $Service (press Ctrl+C to exit)" -ForegroundColor Cyan
    Write-Host ""
    & $composeCmd logs -f $Service
}

# Made with Bob