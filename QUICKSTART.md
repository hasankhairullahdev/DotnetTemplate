# Quick Start Guide - DotNet Template

Panduan cepat untuk menjalankan project pertama kali.

## 🚨 Troubleshooting: Script Tidak Bisa Dijalankan

### Problem 1: PowerShell Execution Policy

**Error:**
```
.\scripts\dev.ps1 : File cannot be loaded because running scripts is disabled on this system.
```

**Solution:**

**Option A: Bypass untuk satu kali (Recommended)**
```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\dev.ps1
```

**Option B: Set Execution Policy (Permanent)**
```powershell
# Run PowerShell as Administrator
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser

# Then run script normally
.\scripts\dev.ps1
```

**Option C: Unblock Script File**
```powershell
Unblock-File -Path .\scripts\dev.ps1
.\scripts\dev.ps1
```

---

### Problem 2: Docker/Podman Not Running

**Error:**
```
❌ docker is not running. Please start it first.
```

**Solution:**
1. Start Docker Desktop
2. Wait until Docker icon shows "Running"
3. Run script again

---

## 🚀 Quick Start (Manual Method)

Jika script masih bermasalah, ikuti langkah manual ini:

### Step 1: Start Infrastructure Services

```powershell
# Start PostgreSQL, Redis, Keycloak
docker-compose up -d postgres redis keycloak pgadmin redis-commander

# Wait 30 seconds for services to start
Start-Sleep -Seconds 30
```

### Step 2: Start Backend API

```powershell
# Open new PowerShell terminal
cd src\DotnetTemplate.API
dotnet watch run
```

**Expected Output:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

### Step 3: Start Frontend

```powershell
# Open another new PowerShell terminal
cd frontend
npm run dev
```

**Expected Output:**
```
  ▲ Next.js 14.x
  - Local:        http://localhost:3000
  - Network:      http://192.168.x.x:3000

 ✓ Ready in 2.5s
```

---

## 🎯 Verify Everything is Running

### Check Services Status

```powershell
# Check Docker containers
docker ps

# Should show 5 containers running:
# - dotnettemplate-postgres
# - dotnettemplate-redis
# - dotnettemplate-keycloak
# - dotnettemplate-pgadmin
# - dotnettemplate-redis-commander
```

### Test URLs

Open browser and test these URLs:

1. **Frontend:** http://localhost:3000
   - Should show landing page

2. **API Health:** http://localhost:5000/health
   - Should show JSON with "Healthy" status

3. **Swagger:** http://localhost:5000/swagger
   - Should show API documentation

4. **Keycloak:** http://localhost:8080
   - Should show Keycloak login
   - Login: admin / admin

---

## 📝 Alternative: One-Command Start

### Using Docker Compose Only

```powershell
# Start ALL services including API and Frontend
docker-compose up -d

# View logs
docker-compose logs -f
```

**Note:** This requires Dockerfile for API to be built first.

---

## 🛑 Stop Services

### Stop All Docker Services

```powershell
docker-compose down
```

### Stop API & Frontend

Just press `Ctrl+C` in their terminal windows.

---

## 🔧 Common Issues & Solutions

### Issue 1: Port Already in Use

**Error:**
```
Error: listen EADDRINUSE: address already in use :::3000
```

**Solution:**
```powershell
# Find process using port 3000
netstat -ano | findstr :3000

# Kill the process (replace PID with actual number)
taskkill /PID <PID> /F

# Or use different port
$env:PORT=3001
npm run dev
```

---

### Issue 2: Database Connection Failed

**Error:**
```
Npgsql.NpgsqlException: Connection refused
```

**Solution:**
```powershell
# Check if PostgreSQL is running
docker ps | findstr postgres

# If not running, start it
docker-compose up -d postgres

# Wait 10 seconds
Start-Sleep -Seconds 10

# Restart API
```

---

### Issue 3: Keycloak Not Ready

**Error:**
```
Health check failed: Keycloak
```

**Solution:**
```powershell
# Keycloak takes 2-3 minutes to start
# Check logs
docker logs dotnettemplate-keycloak

# Wait for this message:
# "Keycloak 23.0.0 started"

# Then restart API
```

---

### Issue 4: Frontend Build Error

**Error:**
```
Module not found: Can't resolve '@/components/...'
```

**Solution:**
```powershell
cd frontend

# Clean install
Remove-Item -Recurse -Force node_modules
Remove-Item -Force package-lock.json
npm install

# Restart
npm run dev
```

---

## 🎨 First Time Setup Checklist

### Before Running:

- [ ] Docker Desktop installed and running
- [ ] .NET 10 SDK installed
- [ ] Node.js 18+ installed
- [ ] Git repository cloned
- [ ] In project root directory

### Verify Installation:

```powershell
# Check Docker
docker --version
# Expected: Docker version 24.x or higher

# Check .NET
dotnet --version
# Expected: 10.0.x

# Check Node
node --version
# Expected: v18.x or higher

# Check npm
npm --version
# Expected: 9.x or higher
```

---

## 🚀 Recommended Startup Sequence

### For First Time:

```powershell
# 1. Start infrastructure (wait 30 seconds)
docker-compose up -d postgres redis keycloak

# 2. Check if services are healthy
docker ps

# 3. Start API (in new terminal)
cd src\DotnetTemplate.API
dotnet watch run

# 4. Wait for API to start (look for "Now listening on")

# 5. Start Frontend (in new terminal)
cd frontend
npm run dev

# 6. Open browser
start http://localhost:3000
```

### For Subsequent Runs:

```powershell
# If containers are still running, just start API & Frontend
cd src\DotnetTemplate.API
dotnet watch run

# In another terminal
cd frontend
npm run dev
```

---

## 📊 Expected Startup Times

| Service | Startup Time |
|---------|--------------|
| PostgreSQL | 5-10 seconds |
| Redis | 2-5 seconds |
| Keycloak | 2-3 minutes |
| pgAdmin | 10-15 seconds |
| Redis Commander | 5 seconds |
| .NET API | 10-15 seconds |
| Next.js Frontend | 5-10 seconds |

**Total First Start:** ~3-4 minutes
**Subsequent Starts:** ~30 seconds (if containers running)

---

## 🎯 Success Indicators

### You know it's working when:

✅ **Docker:**
```powershell
docker ps
# Shows 5 containers with status "Up"
```

✅ **API:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

✅ **Frontend:**
```
 ✓ Ready in 2.5s
 ○ Compiling / ...
```

✅ **Browser:**
- http://localhost:3000 shows landing page
- http://localhost:5000/health shows "Healthy"
- http://localhost:5000/swagger shows API docs

---

## 🆘 Still Having Issues?

### Get Detailed Logs:

```powershell
# Docker services logs
docker-compose logs postgres
docker-compose logs redis
docker-compose logs keycloak

# API logs
# Check terminal where API is running
# Or check: src\DotnetTemplate.API\logs\

# Frontend logs
# Check terminal where frontend is running
```

### Check System Resources:

```powershell
# Docker resource usage
docker stats

# Make sure you have:
# - At least 4GB RAM available
# - At least 10GB disk space
# - CPU not at 100%
```

### Reset Everything:

```powershell
# Stop all services
docker-compose down

# Remove all data (WARNING: deletes database!)
docker-compose down -v

# Clean Docker
docker system prune -a

# Start fresh
docker-compose up -d
```

---

## 📚 Next Steps

After successful startup:

1. **Read TESTING.md** - Comprehensive testing guide
2. **Read AUTHENTICATION.md** - Setup Keycloak
3. **Read DEPLOYMENT.md** - Production deployment
4. **Read ARCHITECTURE.md** - Technical details

---

## 💡 Pro Tips

### Tip 1: Use Windows Terminal
```powershell
# Install Windows Terminal from Microsoft Store
# Then you can have multiple tabs for API, Frontend, etc.
```

### Tip 2: Create Aliases
```powershell
# Add to PowerShell profile
function Start-Dev { powershell -ExecutionPolicy Bypass -File .\scripts\dev.ps1 }
function Stop-Dev { powershell -ExecutionPolicy Bypass -File .\scripts\stop.ps1 }

# Then just run:
Start-Dev
Stop-Dev
```

### Tip 3: Auto-start Docker
```
Docker Desktop Settings → General → Start Docker Desktop when you log in
```

### Tip 4: Use VS Code Tasks
```json
// .vscode/tasks.json
{
  "version": "2.0.0",
  "tasks": [
    {
      "label": "Start Dev",
      "type": "shell",
      "command": "powershell -ExecutionPolicy Bypass -File .\\scripts\\dev.ps1"
    }
  ]
}
```

---

## ✅ Quick Reference

### Start Everything:
```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\dev.ps1
```

### Stop Everything:
```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\stop.ps1
```

### View Logs:
```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\logs.ps1
```

### Check Status:
```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\status.ps1
```

### Clean All Data:
```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\clean.ps1
```

---

**Made with ❤️ by Bob**

Need help? Check TESTING.md for detailed testing guide!