# Update Keycloak Client Secret in frontend/.env.local
# This script automatically fetches the client secret and updates .env.local

Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  Update Keycloak Client Secret" -ForegroundColor Cyan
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

# Get client secret
Write-Host "Getting client secret..." -ForegroundColor Yellow
$headers = @{
    Authorization = "Bearer $token"
}

try {
    $clients = Invoke-RestMethod -Uri "http://localhost:8080/admin/realms/dotnet-template/clients?clientId=dotnet-template-client" `
        -Method Get `
        -Headers $headers `
        -ErrorAction Stop
    
    $clientUuid = $clients[0].id
    
    $secret = Invoke-RestMethod -Uri "http://localhost:8080/admin/realms/dotnet-template/clients/$clientUuid/client-secret" `
        -Method Get `
        -Headers $headers `
        -ErrorAction Stop
    
    $clientSecret = $secret.value
    Write-Host "Client secret obtained" -ForegroundColor Green
}
catch {
    Write-Host "Failed to get client secret" -ForegroundColor Red
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

Write-Host ""

# Update .env.local
Write-Host "Updating frontend/.env.local..." -ForegroundColor Yellow

$envPath = "frontend/.env.local"

if (Test-Path $envPath) {
    $content = Get-Content $envPath -Raw
    $content = $content -replace 'KEYCLOAK_SECRET=.*', "KEYCLOAK_SECRET=$clientSecret"
    Set-Content -Path $envPath -Value $content -NoNewline
    
    Write-Host ".env.local updated successfully" -ForegroundColor Green
}
else {
    Write-Host ".env.local not found!" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "================================================" -ForegroundColor Green
Write-Host "  Client Secret Updated!" -ForegroundColor Green
Write-Host "================================================" -ForegroundColor Green
Write-Host ""
Write-Host "Client Secret: $clientSecret" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "  1. Restart Next.js dev server (Ctrl+C then npm run dev)" -ForegroundColor White
Write-Host "  2. Try login again at http://localhost:3000/auth/signin" -ForegroundColor White
Write-Host ""

# Made with Bob
