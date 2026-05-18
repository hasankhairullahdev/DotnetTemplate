# Deployment Guide

Panduan lengkap untuk deploy DotNet Template ke production.

## 📋 Table of Contents

- [Prerequisites](#prerequisites)
- [Development Deployment](#development-deployment)
- [Production Deployment](#production-deployment)
- [SSL Configuration](#ssl-configuration)
- [Environment Variables](#environment-variables)
- [Monitoring](#monitoring)
- [Troubleshooting](#troubleshooting)

---

## Prerequisites

### Required Software
- Docker 20.10+ atau Podman 4.0+
- Docker Compose 2.0+ atau Podman Compose
- Git
- Domain name (untuk production)
- SSL Certificate (untuk HTTPS)

### Server Requirements
**Minimum:**
- CPU: 2 cores
- RAM: 4GB
- Storage: 20GB
- OS: Linux (Ubuntu 22.04 LTS recommended)

**Recommended:**
- CPU: 4 cores
- RAM: 8GB
- Storage: 50GB
- OS: Linux (Ubuntu 22.04 LTS)

---

## Development Deployment

### Quick Start

```powershell
# Windows (PowerShell)
.\scripts\dev.ps1
```

```bash
# Linux/Mac
docker-compose up -d
```

### Manual Start

```bash
# 1. Start infrastructure services
docker-compose up -d postgres redis keycloak

# 2. Wait for services to be ready
docker-compose ps

# 3. Start API
cd src/DotnetTemplate.API
dotnet watch run

# 4. Start Frontend (new terminal)
cd frontend
npm run dev
```

### Access URLs

| Service | URL | Credentials |
|---------|-----|-------------|
| Frontend | http://localhost:3000 | - |
| API | http://localhost:5000 | - |
| Swagger | http://localhost:5000/swagger | - |
| pgAdmin | http://localhost:5050 | admin@admin.com / admin |
| Redis Commander | http://localhost:8081 | - |
| Keycloak | http://localhost:8080 | admin / admin |

---

## Production Deployment

### Step 1: Prepare Server

```bash
# Update system
sudo apt update && sudo apt upgrade -y

# Install Docker
curl -fsSL https://get.docker.com -o get-docker.sh
sudo sh get-docker.sh

# Install Docker Compose
sudo apt install docker-compose-plugin -y

# Add user to docker group
sudo usermod -aG docker $USER
newgrp docker

# Verify installation
docker --version
docker compose version
```

### Step 2: Clone Repository

```bash
# Clone project
git clone https://github.com/your-username/DotnetTemplate.git
cd DotnetTemplate

# Create production environment file
cp .env.production.example .env.production
```

### Step 3: Configure Environment

Edit `.env.production`:

```bash
# Database
POSTGRES_DB=dotnettemplate_prod
POSTGRES_USER=postgres
POSTGRES_PASSWORD=your-secure-password-here

# Keycloak
KEYCLOAK_ADMIN=admin
KEYCLOAK_ADMIN_PASSWORD=your-secure-password-here
KEYCLOAK_HOSTNAME=your-domain.com

# Frontend
NEXT_PUBLIC_API_URL=https://your-domain.com/api
NEXTAUTH_URL=https://your-domain.com
NEXTAUTH_SECRET=generate-random-string-here

# API
ASPNETCORE_ENVIRONMENT=Production
```

**Generate secure secrets:**
```bash
# Generate NEXTAUTH_SECRET
openssl rand -base64 32

# Generate passwords
openssl rand -base64 24
```

### Step 4: SSL Certificates

#### Option A: Let's Encrypt (Recommended)

```bash
# Install Certbot
sudo apt install certbot -y

# Generate certificate
sudo certbot certonly --standalone -d your-domain.com

# Copy certificates
sudo mkdir -p nginx/ssl
sudo cp /etc/letsencrypt/live/your-domain.com/fullchain.pem nginx/ssl/cert.pem
sudo cp /etc/letsencrypt/live/your-domain.com/privkey.pem nginx/ssl/key.pem
sudo chmod 644 nginx/ssl/*.pem
```

#### Option B: Self-Signed (Development/Testing)

```bash
# Generate self-signed certificate
mkdir -p nginx/ssl
openssl req -x509 -nodes -days 365 -newkey rsa:2048 \
  -keyout nginx/ssl/key.pem \
  -out nginx/ssl/cert.pem \
  -subj "/CN=your-domain.com"
```

### Step 5: Configure Nginx for HTTPS

Edit `nginx/nginx.conf` and uncomment HTTPS server block:

```nginx
server {
    listen 443 ssl http2;
    server_name your-domain.com;

    ssl_certificate /etc/nginx/ssl/cert.pem;
    ssl_certificate_key /etc/nginx/ssl/key.pem;
    ssl_protocols TLSv1.2 TLSv1.3;
    ssl_ciphers HIGH:!aNULL:!MD5;
    
    # ... rest of configuration
}
```

### Step 6: Build and Deploy

```bash
# Build and start all services
docker compose -f docker-compose.prod.yml up -d --build

# Check status
docker compose -f docker-compose.prod.yml ps

# View logs
docker compose -f docker-compose.prod.yml logs -f
```

### Step 7: Database Migration

```bash
# Run migrations
docker compose -f docker-compose.prod.yml exec api \
  dotnet ef database update

# Or manually
docker compose -f docker-compose.prod.yml exec api bash
dotnet ef database update
exit
```

### Step 8: Verify Deployment

```bash
# Check health endpoints
curl http://your-domain.com/health
curl http://your-domain.com/api/health

# Check services
docker compose -f docker-compose.prod.yml ps

# Check logs
docker compose -f docker-compose.prod.yml logs --tail=50
```

---

## Environment Variables

### Required Variables

| Variable | Description | Example |
|----------|-------------|---------|
| `POSTGRES_DB` | Database name | `dotnettemplate` |
| `POSTGRES_USER` | Database user | `postgres` |
| `POSTGRES_PASSWORD` | Database password | `secure-password` |
| `KEYCLOAK_ADMIN` | Keycloak admin user | `admin` |
| `KEYCLOAK_ADMIN_PASSWORD` | Keycloak admin password | `secure-password` |
| `KEYCLOAK_HOSTNAME` | Keycloak hostname | `your-domain.com` |
| `NEXT_PUBLIC_API_URL` | API URL for frontend | `https://your-domain.com/api` |
| `NEXTAUTH_URL` | NextAuth base URL | `https://your-domain.com` |
| `NEXTAUTH_SECRET` | NextAuth secret key | `random-string` |

### Optional Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `ASPNETCORE_ENVIRONMENT` | ASP.NET environment | `Production` |
| `ASPNETCORE_URLS` | API listen URLs | `http://+:5000` |

---

## Monitoring

### Health Checks

```bash
# Check all services
curl http://your-domain.com/health

# Check API health
curl http://your-domain.com/api/health

# Check database
docker compose -f docker-compose.prod.yml exec postgres \
  pg_isready -U postgres

# Check Redis
docker compose -f docker-compose.prod.yml exec redis \
  redis-cli ping
```

### Logs

```bash
# View all logs
docker compose -f docker-compose.prod.yml logs -f

# View specific service
docker compose -f docker-compose.prod.yml logs -f api
docker compose -f docker-compose.prod.yml logs -f frontend
docker compose -f docker-compose.prod.yml logs -f nginx

# View last 100 lines
docker compose -f docker-compose.prod.yml logs --tail=100
```

### Resource Usage

```bash
# Check container stats
docker stats

# Check disk usage
docker system df

# Check specific container
docker stats dotnettemplate-api-prod
```

---

## Maintenance

### Backup Database

```bash
# Backup
docker compose -f docker-compose.prod.yml exec postgres \
  pg_dump -U postgres dotnettemplate > backup_$(date +%Y%m%d).sql

# Restore
docker compose -f docker-compose.prod.yml exec -T postgres \
  psql -U postgres dotnettemplate < backup_20240101.sql
```

### Update Application

```bash
# Pull latest changes
git pull origin main

# Rebuild and restart
docker compose -f docker-compose.prod.yml up -d --build

# Run migrations if needed
docker compose -f docker-compose.prod.yml exec api \
  dotnet ef database update
```

### SSL Certificate Renewal

```bash
# Renew Let's Encrypt certificate
sudo certbot renew

# Copy new certificates
sudo cp /etc/letsencrypt/live/your-domain.com/fullchain.pem nginx/ssl/cert.pem
sudo cp /etc/letsencrypt/live/your-domain.com/privkey.pem nginx/ssl/key.pem

# Reload Nginx
docker compose -f docker-compose.prod.yml restart nginx
```

---

## Troubleshooting

### Services Not Starting

```bash
# Check logs
docker compose -f docker-compose.prod.yml logs

# Check specific service
docker compose -f docker-compose.prod.yml logs api

# Restart service
docker compose -f docker-compose.prod.yml restart api
```

### Database Connection Issues

```bash
# Check PostgreSQL is running
docker compose -f docker-compose.prod.yml ps postgres

# Check connection
docker compose -f docker-compose.prod.yml exec postgres \
  psql -U postgres -c "SELECT 1"

# Check connection string in API
docker compose -f docker-compose.prod.yml exec api \
  printenv | grep ConnectionStrings
```

### Frontend Not Loading

```bash
# Check frontend logs
docker compose -f docker-compose.prod.yml logs frontend

# Check Nginx logs
docker compose -f docker-compose.prod.yml logs nginx

# Test frontend directly
curl http://localhost:3000
```

### SSL Issues

```bash
# Check certificate
openssl x509 -in nginx/ssl/cert.pem -text -noout

# Check Nginx configuration
docker compose -f docker-compose.prod.yml exec nginx \
  nginx -t

# Reload Nginx
docker compose -f docker-compose.prod.yml restart nginx
```

### Performance Issues

```bash
# Check resource usage
docker stats

# Check database connections
docker compose -f docker-compose.prod.yml exec postgres \
  psql -U postgres -c "SELECT count(*) FROM pg_stat_activity"

# Check Redis memory
docker compose -f docker-compose.prod.yml exec redis \
  redis-cli INFO memory
```

---

## Security Checklist

- [ ] Change all default passwords
- [ ] Use strong passwords (min 16 characters)
- [ ] Enable HTTPS with valid SSL certificate
- [ ] Configure firewall (allow only 80, 443)
- [ ] Enable rate limiting
- [ ] Regular security updates
- [ ] Regular backups
- [ ] Monitor logs for suspicious activity
- [ ] Use environment variables for secrets
- [ ] Restrict database access
- [ ] Enable HSTS header
- [ ] Configure CSP headers

---

## Performance Optimization

### Database

```sql
-- Create indexes
CREATE INDEX idx_products_name ON products(name);
CREATE INDEX idx_products_category ON products(category_id);

-- Analyze tables
ANALYZE products;
ANALYZE categories;
```

### Redis

```bash
# Check memory usage
docker compose -f docker-compose.prod.yml exec redis \
  redis-cli INFO memory

# Set max memory
docker compose -f docker-compose.prod.yml exec redis \
  redis-cli CONFIG SET maxmemory 256mb
```

### Nginx

- Enable gzip compression ✅
- Enable HTTP/2 ✅
- Configure caching headers
- Use CDN for static assets

---

Made with ❤️ by Bob