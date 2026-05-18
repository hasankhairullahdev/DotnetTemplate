# Setup Keycloak Realm and Client
# This script automatically configures Keycloak for the DotNet Template application

Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  Keycloak Setup for DotNet Template" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

# Configuration
$KEYCLOAK_URL = "http://localhost:8080"
$ADMIN_USER = "admin"
$ADMIN_PASSWORD = "admin123"
$REALM_NAME = "dotnet-template"
$CLIENT_ID = "dotnet-template-client"
$FRONTEND_URL = "http://localhost:3000"

# Check if Keycloak is running
Write-Host "🔍 Checking if Keycloak is running..." -ForegroundColor Yellow
try {
    $null = Invoke-RestMethod -Uri "$KEYCLOAK_URL" -Method Get -TimeoutSec 5 -ErrorAction Stop
    Write-Host "   ✅ Keycloak is running" -ForegroundColor Green
}
catch {
    Write-Host "   ❌ Keycloak is not running!" -ForegroundColor Red
    Write-Host "   Please start Keycloak first: .\scripts\dev.ps1" -ForegroundColor Yellow
    exit 1
}

Write-Host ""

# Get admin token
Write-Host "📝 Getting admin token..." -ForegroundColor Yellow

$tokenBody = @{
    username = $ADMIN_USER
    password = $ADMIN_PASSWORD
    grant_type = "password"
    client_id = "admin-cli"
}

try {
    $tokenResponse = Invoke-RestMethod -Uri "$KEYCLOAK_URL/realms/master/protocol/openid-connect/token" `
        -Method Post `
        -Body $tokenBody `
        -ContentType "application/x-www-form-urlencoded" `
        -ErrorAction Stop
    
    $token = $tokenResponse.access_token
    Write-Host "   ✅ Admin token obtained" -ForegroundColor Green
}
catch {
    Write-Host "   ❌ Failed to get admin token" -ForegroundColor Red
    Write-Host "   Error: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

Write-Host ""

# Check if realm exists
Write-Host "🔍 Checking if realm exists..." -ForegroundColor Yellow

$headers = @{
    Authorization = "Bearer $token"
    "Content-Type" = "application/json"
}

try {
    $null = Invoke-RestMethod -Uri "$KEYCLOAK_URL/admin/realms/$REALM_NAME" `
        -Method Get `
        -Headers $headers `
        -ErrorAction Stop
    
    Write-Host "   ⚠️  Realm '$REALM_NAME' already exists!" -ForegroundColor Yellow
    $response = Read-Host "Do you want to recreate it? This will delete all data! (y/N)"
    
    if ($response -eq "y" -or $response -eq "Y") {
        Write-Host "🗑️  Deleting existing realm..." -ForegroundColor Yellow
        
        Invoke-RestMethod -Uri "$KEYCLOAK_URL/admin/realms/$REALM_NAME" `
            -Method Delete `
            -Headers $headers `
            -ErrorAction Stop | Out-Null
        
        Write-Host "   ✅ Realm deleted" -ForegroundColor Green
        Write-Host ""
    }
    else {
        Write-Host "   ℹ️  Keeping existing realm. Exiting..." -ForegroundColor Cyan
        exit 0
    }
}
catch {
    Write-Host "   ℹ️  Realm does not exist, will create new one" -ForegroundColor Cyan
}

# Create realm
Write-Host "🏗️  Creating realm '$REALM_NAME'..." -ForegroundColor Yellow

$realmConfig = @{
    realm = $REALM_NAME
    enabled = $true
    displayName = "DotNet Template"
    registrationAllowed = $true
    loginWithEmailAllowed = $true
    duplicateEmailsAllowed = $false
    resetPasswordAllowed = $true
    editUsernameAllowed = $false
    bruteForceProtected = $true
} | ConvertTo-Json

try {
    Invoke-RestMethod -Uri "$KEYCLOAK_URL/admin/realms" `
        -Method Post `
        -Headers $headers `
        -Body $realmConfig `
        -ErrorAction Stop | Out-Null
    
    Write-Host "   ✅ Realm created successfully" -ForegroundColor Green
}
catch {
    Write-Host "   ❌ Failed to create realm" -ForegroundColor Red
    Write-Host "   Error: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

Write-Host ""

# Create client
Write-Host "🔧 Creating client '$CLIENT_ID'..." -ForegroundColor Yellow

$clientConfig = @{
    clientId = $CLIENT_ID
    name = "DotNet Template Client"
    description = "Client for DotNet Template application"
    enabled = $true
    publicClient = $false
    protocol = "openid-connect"
    standardFlowEnabled = $true
    directAccessGrantsEnabled = $true
    serviceAccountsEnabled = $false
    authorizationServicesEnabled = $false
    redirectUris = @("$FRONTEND_URL/*")
    webOrigins = @("$FRONTEND_URL")
    attributes = @{
        "post.logout.redirect.uris" = "$FRONTEND_URL/*"
    }
} | ConvertTo-Json -Depth 10

try {
    Invoke-RestMethod -Uri "$KEYCLOAK_URL/admin/realms/$REALM_NAME/clients" `
        -Method Post `
        -Headers $headers `
        -Body $clientConfig `
        -ErrorAction Stop | Out-Null
    
    Write-Host "   ✅ Client created successfully" -ForegroundColor Green
}
catch {
    Write-Host "   ❌ Failed to create client" -ForegroundColor Red
    Write-Host "   Error: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Get client secret
Write-Host "🔑 Getting client secret..." -ForegroundColor Yellow
Start-Sleep -Seconds 2

try {
    $clients = Invoke-RestMethod -Uri "$KEYCLOAK_URL/admin/realms/$REALM_NAME/clients?clientId=$CLIENT_ID" `
        -Method Get `
        -Headers $headers `
        -ErrorAction Stop
    
    $clientUuid = $clients[0].id
    
    $secret = Invoke-RestMethod -Uri "$KEYCLOAK_URL/admin/realms/$REALM_NAME/clients/$clientUuid/client-secret" `
        -Method Get `
        -Headers $headers `
        -ErrorAction Stop
    
    $clientSecret = $secret.value
    Write-Host "   ✅ Client secret obtained" -ForegroundColor Green
}
catch {
    Write-Host "   ❌ Failed to get client secret" -ForegroundColor Red
    Write-Host "   Error: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

Write-Host ""

# Create roles
Write-Host "👥 Creating roles..." -ForegroundColor Yellow

$roles = @("admin", "user", "manager")

foreach ($role in $roles) {
    $roleConfig = @{
        name = $role
        description = "Role for $role users"
    } | ConvertTo-Json
    
    try {
        Invoke-RestMethod -Uri "$KEYCLOAK_URL/admin/realms/$REALM_NAME/roles" `
            -Method Post `
            -Headers $headers `
            -Body $roleConfig `
            -ErrorAction Stop | Out-Null
        
        Write-Host "   ✅ Role '$role' created" -ForegroundColor Green
    }
    catch {
        Write-Host "   ⚠️  Role '$role' might already exist" -ForegroundColor Yellow
    }
}

Write-Host ""

# Create test user
Write-Host "👤 Creating test user..." -ForegroundColor Yellow

$userConfig = @{
    username = "testuser"
    email = "testuser@example.com"
    firstName = "Test"
    lastName = "User"
    enabled = $true
    emailVerified = $true
    credentials = @(
        @{
            type = "password"
            value = "password123"
            temporary = $false
        }
    )
} | ConvertTo-Json -Depth 10

try {
    Invoke-RestMethod -Uri "$KEYCLOAK_URL/admin/realms/$REALM_NAME/users" `
        -Method Post `
        -Headers $headers `
        -Body $userConfig `
        -ErrorAction Stop | Out-Null
    
    Write-Host "   ✅ Test user created" -ForegroundColor Green
}
catch {
    Write-Host "   ⚠️  Test user might already exist" -ForegroundColor Yellow
}

# Assign roles to user
Write-Host "🔐 Assigning roles to test user..." -ForegroundColor Yellow
Start-Sleep -Seconds 2

try {
    $users = Invoke-RestMethod -Uri "$KEYCLOAK_URL/admin/realms/$REALM_NAME/users?username=testuser" `
        -Method Get `
        -Headers $headers `
        -ErrorAction Stop
    
    $userId = $users[0].id
    
    $allRoles = Invoke-RestMethod -Uri "$KEYCLOAK_URL/admin/realms/$REALM_NAME/roles" `
        -Method Get `
        -Headers $headers `
        -ErrorAction Stop
    
    $adminRole = $allRoles | Where-Object { $_.name -eq "admin" }
    $userRole = $allRoles | Where-Object { $_.name -eq "user" }
    
    $rolesToAssign = @($adminRole, $userRole) | ConvertTo-Json -Depth 10
    
    Invoke-RestMethod -Uri "$KEYCLOAK_URL/admin/realms/$REALM_NAME/users/$userId/role-mappings/realm" `
        -Method Post `
        -Headers $headers `
        -Body $rolesToAssign `
        -ErrorAction Stop | Out-Null
    
    Write-Host "   ✅ Roles assigned: admin, user" -ForegroundColor Green
}
catch {
    Write-Host "   ⚠️  Failed to assign roles" -ForegroundColor Yellow
}

Write-Host ""

# Summary
Write-Host "================================================" -ForegroundColor Green
Write-Host "  ✅ Keycloak Setup Complete!" -ForegroundColor Green
Write-Host "================================================" -ForegroundColor Green
Write-Host ""
Write-Host "📋 Configuration Summary:" -ForegroundColor Cyan
Write-Host "   Keycloak URL: $KEYCLOAK_URL" -ForegroundColor White
Write-Host "   Realm: $REALM_NAME" -ForegroundColor White
Write-Host "   Client ID: $CLIENT_ID" -ForegroundColor White
Write-Host "   Client Secret: $clientSecret" -ForegroundColor White
Write-Host ""
Write-Host "Test User Credentials:" -ForegroundColor Cyan
Write-Host "   Username: testuser" -ForegroundColor White
Write-Host "   Password: password123" -ForegroundColor White
Write-Host "   Roles: admin, user" -ForegroundColor White
Write-Host ""
Write-Host "URLs:" -ForegroundColor Cyan
Write-Host "   Keycloak Admin: $KEYCLOAK_URL" -ForegroundColor White
Write-Host "   Frontend: $FRONTEND_URL" -ForegroundColor White
Write-Host ""
Write-Host "📝 Next Steps:" -ForegroundColor Yellow
Write-Host "   1. Update frontend/.env.local:" -ForegroundColor White
Write-Host "      KEYCLOAK_SECRET=$clientSecret" -ForegroundColor Cyan
Write-Host ""
Write-Host "   2. Restart Next.js dev server:" -ForegroundColor White
Write-Host "      cd frontend" -ForegroundColor Cyan
Write-Host "      npm run dev" -ForegroundColor Cyan
Write-Host ""
Write-Host "   3. Open $FRONTEND_URL and try to sign in" -ForegroundColor White
Write-Host ""
Write-Host "✨ Happy coding!" -ForegroundColor Green
Write-Host ""

# Made with Bob
