# Development Scripts

PowerShell scripts untuk memudahkan development workflow. Mendukung Docker dan Podman.

## 📋 Available Scripts

### 🚀 dev.ps1 - Start Development Environment
Memulai semua services yang dibutuhkan untuk development.

**Usage:**
```powershell
.\scripts\dev.ps1
```

**What it does:**
- Deteksi Docker atau Podman
- Start container services (PostgreSQL, Redis, Keycloak, pgAdmin, Redis Commander)
- Start .NET API (dotnet watch run)
- Start Next.js Frontend (npm run dev)
- Display access URLs

**Services Started:**
- PostgreSQL (Port 5432)
- Redis (Port 6379)
- Keycloak (Port 8080)
- pgAdmin (Port 5050)
- Redis Commander (Port 8081)
- .NET API (Port 5000)
- Next.js Frontend (Port 3000)

---

### 🛑 stop.ps1 - Stop All Services
Menghentikan semua container services.

**Usage:**
```powershell
.\scripts\stop.ps1
```

**What it does:**
- Stop dan remove semua containers
- Remove networks
- Preserve volumes (data tidak hilang)

**Note:** .NET API dan Frontend perlu di-stop manual dengan Ctrl+C di terminal mereka.

---

### 📋 logs.ps1 - View Container Logs
Melihat logs dari container services.

**Usage:**
```powershell
# View all logs
.\scripts\logs.ps1

# View specific service logs
.\scripts\logs.ps1 postgres
.\scripts\logs.ps1 redis
.\scripts\logs.ps1 keycloak
```

**Available Services:**
- postgres
- redis
- keycloak
- pgadmin
- redis-commander

**Tip:** Press Ctrl+C to exit log view.

---

### 📊 status.ps1 - Check Services Status
Mengecek status semua services.

**Usage:**
```powershell
.\scripts\status.ps1
```

**What it shows:**
- Container status (running/stopped)
- Health check untuk setiap service
- Port availability

**Services Checked:**
- PostgreSQL
- Redis
- Keycloak
- pgAdmin
- Redis Commander
- .NET API
- Next.js Frontend

---

### 🧹 clean.ps1 - Clean All Data
Membersihkan semua containers, volumes, dan networks.

**Usage:**
```powershell
.\scripts\clean.ps1
```

**⚠️ WARNING:** Script ini akan menghapus:
- Semua containers
- Semua volumes (termasuk database data)
- Semua networks

**Confirmation Required:** Script akan meminta konfirmasi sebelum menghapus.

**Additional Cleanup:**
- Frontend node_modules: Hapus manual folder `frontend/node_modules`
- .NET build artifacts: Run `dotnet clean` di `src/DotnetTemplate.API`

---

## 🔧 Requirements

### Windows
- PowerShell 5.1 atau lebih baru
- Docker Desktop ATAU Podman Desktop
- .NET 10 SDK
- Node.js 18+ dan npm

### Container Runtime
Scripts mendukung:
- **Docker** - Otomatis terdeteksi jika tersedia
- **Podman** - Otomatis terdeteksi jika tersedia

**Note:** Jika menggunakan Podman, pastikan `podman-compose` sudah terinstall:
```bash
pip install podman-compose
```

---

## 📖 Typical Workflow

### 1. First Time Setup
```powershell
# Start development environment
.\scripts\dev.ps1

# Wait for all services to start (check status)
.\scripts\status.ps1
```

### 2. Daily Development
```powershell
# Start services
.\scripts\dev.ps1

# Check if everything is running
.\scripts\status.ps1

# View logs if needed
.\scripts\logs.ps1 postgres

# Stop when done
.\scripts\stop.ps1
```

### 3. Troubleshooting
```powershell
# Check service status
.\scripts\status.ps1

# View logs for specific service
.\scripts\logs.ps1 keycloak

# Clean and restart if issues persist
.\scripts\clean.ps1
.\scripts\dev.ps1
```

### 4. Clean Slate
```powershell
# Stop everything
.\scripts\stop.ps1

# Clean all data
.\scripts\clean.ps1

# Start fresh
.\scripts\dev.ps1
```

---

## 🌐 Access URLs

After running `dev.ps1`, access services at:

| Service | URL | Credentials |
|---------|-----|-------------|
| Frontend | http://localhost:3000 | - |
| Dashboard | http://localhost:3000/dashboard | - |
| API | http://localhost:5000 | - |
| Swagger | http://localhost:5000/swagger | - |
| Health Check | http://localhost:5000/health | - |
| pgAdmin | http://localhost:5050 | admin@admin.com / admin |
| Redis Commander | http://localhost:8081 | - |
| Keycloak | http://localhost:8080 | admin / admin |

---

## 🐛 Troubleshooting

### Script Execution Policy Error
```powershell
# Run this in PowerShell as Administrator
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
```

### Port Already in Use
```powershell
# Check what's using the port (example: port 5000)
netstat -ano | findstr :5000

# Kill the process (replace PID with actual process ID)
taskkill /PID <PID> /F
```

### Container Runtime Not Found
- Pastikan Docker Desktop atau Podman Desktop sudah terinstall
- Pastikan service sudah running
- Restart Docker/Podman Desktop jika perlu

### Services Not Starting
```powershell
# Check logs
.\scripts\logs.ps1

# Clean and restart
.\scripts\clean.ps1
.\scripts\dev.ps1
```

---

## 💡 Tips

1. **Use status.ps1 frequently** - Cek status services sebelum mulai development
2. **Check logs when errors occur** - Logs sangat membantu untuk debugging
3. **Clean periodically** - Jalankan clean.ps1 sesekali untuk menghapus data lama
4. **Keep terminals open** - Jangan close terminal .NET API dan Frontend agar bisa lihat logs real-time

---

## 📝 Notes

- Scripts otomatis detect Docker atau Podman
- Semua scripts support colored output untuk readability
- Container data disimpan di volumes, tidak hilang saat stop
- .NET API menggunakan `dotnet watch` untuk hot reload
- Frontend menggunakan `npm run dev` untuk hot reload

---

Made with ❤️ by Bob