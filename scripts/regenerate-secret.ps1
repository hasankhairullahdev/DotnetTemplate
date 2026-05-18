$tokenBody = @{
    username = "admin"
    password = "admin123"
    grant_type = "password"
    client_id = "admin-cli"
}

Write-Host "Getting admin token..." -ForegroundColor Yellow
$tokenResponse = Invoke-RestMethod -Uri "http://localhost:8080/realms/master/protocol/openid-connect/token" -Method Post -Body $tokenBody -ContentType "application/x-www-form-urlencoded"
$token = $tokenResponse.access_token

$headers = @{
    Authorization = "Bearer $token"
}

Write-Host "Getting client UUID..." -ForegroundColor Yellow
$clients = Invoke-RestMethod -Uri "http://localhost:8080/admin/realms/dotnet-template/clients?clientId=dotnet-template-client" -Method Get -Headers $headers
$clientUuid = $clients[0].id

Write-Host "Regenerating client secret..." -ForegroundColor Yellow
$newSecret = Invoke-RestMethod -Uri "http://localhost:8080/admin/realms/dotnet-template/clients/$clientUuid/client-secret" -Method Post -Headers $headers

Write-Host ""
Write-Host "New Client Secret: $($newSecret.value)" -ForegroundColor Green
Write-Host ""

# Update .env.local
$envPath = "frontend/.env.local"
if (Test-Path $envPath) {
    $content = Get-Content $envPath -Raw
    $content = $content -replace 'KEYCLOAK_SECRET=.*', "KEYCLOAK_SECRET=$($newSecret.value)"
    Set-Content -Path $envPath -Value $content -NoNewline
    Write-Host ".env.local updated!" -ForegroundColor Green
}

# Made with Bob
