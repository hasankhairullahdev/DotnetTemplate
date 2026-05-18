Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  Reset Keycloak Realm" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

# Get admin token
Write-Host "Getting admin token..." -ForegroundColor Yellow
$tokenBody = @{
    username = "admin"
    password = "admin123"
    grant_type = "password"
    client_id = "admin-cli"
}

try {
    $tokenResponse = Invoke-RestMethod -Uri "http://localhost:8080/realms/master/protocol/openid-connect/token" `
        -Method Post `
        -Body $tokenBody `
        -ContentType "application/x-www-form-urlencoded" `
        -ErrorAction Stop
    
    $token = $tokenResponse.access_token
    Write-Host "Admin token obtained" -ForegroundColor Green
}
catch {
    Write-Host "Failed to get admin token" -ForegroundColor Red
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

Write-Host ""

# Delete existing realm
Write-Host "Deleting existing realm..." -ForegroundColor Yellow
$headers = @{
    Authorization = "Bearer $token"
}

try {
    Invoke-RestMethod -Uri "http://localhost:8080/admin/realms/dotnet-template" `
        -Method Delete `
        -Headers $headers `
        -ErrorAction Stop
    
    Write-Host "Realm deleted successfully" -ForegroundColor Green
}
catch {
    Write-Host "Failed to delete realm (might not exist)" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "Restarting Keycloak to import new realm..." -ForegroundColor Yellow
podman restart dotnettemplate-keycloak

Write-Host ""
Write-Host "Waiting for Keycloak to start..." -ForegroundColor Yellow
Start-Sleep -Seconds 15

Write-Host ""
Write-Host "================================================" -ForegroundColor Green
Write-Host "  Realm Reset Complete!" -ForegroundColor Green
Write-Host "================================================" -ForegroundColor Green
Write-Host ""
Write-Host "Next: Run regenerate-secret.ps1 to get new client secret" -ForegroundColor Yellow
Write-Host ""

# Made with Bob
