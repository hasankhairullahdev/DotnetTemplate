$tokenBody = @{
    username = "admin"
    password = "admin123"
    grant_type = "password"
    client_id = "admin-cli"
}

$tokenResponse = Invoke-RestMethod -Uri "http://localhost:8080/realms/master/protocol/openid-connect/token" -Method Post -Body $tokenBody -ContentType "application/x-www-form-urlencoded"
$token = $tokenResponse.access_token

$headers = @{
    Authorization = "Bearer $token"
}

$clients = Invoke-RestMethod -Uri "http://localhost:8080/admin/realms/dotnet-template/clients?clientId=dotnet-template-client" -Method Get -Headers $headers
$clientUuid = $clients[0].id

$secret = Invoke-RestMethod -Uri "http://localhost:8080/admin/realms/dotnet-template/clients/$clientUuid/client-secret" -Method Get -Headers $headers

Write-Output $secret.value

# Made with Bob
