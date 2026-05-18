# Architecture Overview - .NET 10 + Next.js Template

## 🏗️ Arsitektur Sistem

### Backend Architecture (.NET 10)

```
┌─────────────────────────────────────────────────────────────┐
│                        API Layer                             │
│  - Controllers (CRUD endpoints)                              │
│  - Middleware (Auth, Error Handling, Rate Limiting)          │
│  - Filters & Attributes                                      │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│                    Application Layer                         │
│  - CQRS (Commands & Queries via MediatR)                    │
│  - DTOs & Mapping (AutoMapper)                              │
│  - Validation (FluentValidation)                            │
│  - Interfaces & Contracts                                    │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│                   Infrastructure Layer                       │
│  - EF Core (PostgreSQL)                                     │
│  - Repositories & Unit of Work                              │
│  - Redis Caching                                            │
│  - External Services (Keycloak)                             │
│  - Audit Trail Implementation                               │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│                      Domain Layer                            │
│  - Entities & Value Objects                                 │
│  - Domain Events                                            │
│  - Business Rules                                           │
│  - Domain Interfaces                                        │
└─────────────────────────────────────────────────────────────┘
```

### Frontend Architecture (Next.js 14)

```
┌─────────────────────────────────────────────────────────────┐
│                      Presentation Layer                      │
│  - Pages (App Router)                                       │
│  - Layouts (Dashboard, Auth)                                │
│  - Components (shadcn/ui)                                   │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│                    State Management                          │
│  - Zustand (Global State)                                   │
│  - TanStack Query (Server State)                            │
│  - React Hook Form (Form State)                             │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│                      Services Layer                          │
│  - API Client (Axios with Interceptors)                     │
│  - Auth Service (NextAuth.js)                               │
│  - i18n Service (next-intl)                                 │
└─────────────────────────────────────────────────────────────┘
```

## 🔧 Tech Stack

### Backend (.NET 10)
- **Framework**: ASP.NET Core 10 Web API
- **Architecture**: Clean Architecture
- **Pattern**: CQRS with MediatR
- **ORM**: Entity Framework Core 10
- **Database**: PostgreSQL 16
- **Cache**: Redis 7
- **Auth**: Keycloak Integration
- **Validation**: FluentValidation
- **Logging**: Serilog (Structured Logging)
- **Mapping**: AutoMapper
- **API Docs**: Swagger/OpenAPI
- **Testing**: xUnit + FluentAssertions

### Frontend (Next.js 14)
- **Framework**: Next.js 14 (App Router)
- **Language**: TypeScript
- **UI Library**: shadcn/ui
- **Styling**: Tailwind CSS (Custom Red Theme)
- **Auth**: NextAuth.js + Keycloak
- **State Management**: Zustand
- **Data Fetching**: TanStack Query (React Query)
- **Forms**: React Hook Form + Zod
- **i18n**: next-intl (ID & EN)
- **Notifications**: Sonner (Toast)
- **Theme**: next-themes (Dark/Light Mode)

### Infrastructure
- **Containerization**: Docker + Docker Compose
- **Reverse Proxy**: Nginx
- **Database UI**: pgAdmin
- **Cache UI**: Redis Commander
- **Development**: Hot Reload untuk API & FE

## 🎨 Design System

### Color Palette (Red Theme - Modern Minimalist)
```
Primary (Red):
- red-50:  #fef2f2
- red-100: #fee2e2
- red-200: #fecaca
- red-300: #fca5a5
- red-400: #f87171
- red-500: #ef4444 (Primary)
- red-600: #dc2626
- red-700: #b91c1c
- red-800: #991b1b
- red-900: #7f1d1d
- red-950: #450a0a

Neutral (Gray):
- Untuk text, backgrounds, borders

Accent:
- Complementary colors untuk success, warning, error
```

### Design Principles
- **Style**: Modern Minimalist
- **Spacing**: Generous whitespace
- **Corners**: Medium rounded (rounded-md, rounded-lg)
- **Shadows**: Subtle elevation (shadow-sm, shadow-md)
- **Animations**: Smooth transitions (duration-200, ease-in-out)
- **Cards**: Elevated style dengan subtle shadows
- **Typography**: Clean, readable fonts

## 🔐 Security Features

### Backend
- ✅ Keycloak Authentication & Authorization
- ✅ JWT Token Validation
- ✅ Role-based Access Control (RBAC)
- ✅ Rate Limiting
- ✅ CORS Configuration
- ✅ Input Validation (FluentValidation)
- ✅ SQL Injection Protection (EF Core)
- ✅ XSS Protection

### Frontend
- ✅ NextAuth.js Session Management
- ✅ Secure HTTP-only Cookies
- ✅ CSRF Protection
- ✅ XSS Prevention
- ✅ Permission-based UI Rendering

## 📊 Features

### Backend Features
- ✅ CRUD Operations dengan best practices
- ✅ CQRS Pattern (Command/Query Separation)
- ✅ Repository Pattern + Unit of Work
- ✅ Response Wrapper (Standardized API Response)
- ✅ Global Error Handling
- ✅ Audit Trail (CreatedBy, ModifiedBy, Timestamps)
- ✅ Health Checks (DB, Redis, Keycloak)
- ✅ API Versioning
- ✅ Swagger Documentation dengan Auth
- ✅ Structured Logging (Serilog)
- ✅ Redis Caching dengan Decorator Pattern
- ✅ Sample Data Seeding

### Frontend Features
- ✅ Dashboard Layout dengan Collapsible Sidebar
- ✅ User Profile Dropdown
- ✅ Breadcrumb Navigation
- ✅ Notification Bell (Real-time)
- ✅ Dark/Light Mode Toggle
- ✅ Global Search Bar
- ✅ Mobile Responsive (Sidebar → Drawer)
- ✅ Loading States & Skeletons
- ✅ Toast Notifications
- ✅ Permission-based Menu
- ✅ Multi-language (ID & EN)
- ✅ Data Tables dengan Sorting, Filtering, Pagination
- ✅ Form Validation dengan Error Messages
- ✅ Reusable Component Library

## 🐳 Docker Services

### Development Environment
```yaml
services:
  - postgres:16        # Database
  - redis:7           # Cache
  - keycloak:latest   # Auth Server
  - pgadmin:latest    # DB Management UI
  - redis-commander   # Redis Management UI
  - api               # .NET 10 API
  - frontend          # Next.js 14
  - nginx             # Reverse Proxy
```

### Production Environment
- Optimized builds
- Multi-stage Dockerfiles
- Health checks
- Resource limits
- Restart policies

## 📁 Project Structure

### Backend Structure
```
src/
├── Domain/
│   ├── Entities/
│   ├── ValueObjects/
│   ├── Events/
│   └── Interfaces/
├── Application/
│   ├── Commands/
│   ├── Queries/
│   ├── DTOs/
│   ├── Mappings/
│   ├── Validators/
│   └── Interfaces/
├── Infrastructure/
│   ├── Data/
│   │   ├── Contexts/
│   │   ├── Configurations/
│   │   ├── Repositories/
│   │   └── Migrations/
│   ├── Services/
│   ├── Caching/
│   └── External/
└── API/
    ├── Controllers/
    ├── Middleware/
    ├── Filters/
    └── Extensions/
```

### Frontend Structure
```
src/
├── app/
│   ├── (auth)/
│   ├── (dashboard)/
│   └── api/
├── components/
│   ├── ui/           # shadcn/ui components
│   ├── layout/       # Layout components
│   ├── forms/        # Form components
│   └── shared/       # Shared components
├── lib/
│   ├── api/          # API client
│   ├── auth/         # Auth utilities
│   ├── hooks/        # Custom hooks
│   └── utils/        # Utilities
├── store/            # Zustand stores
├── types/            # TypeScript types
└── i18n/             # Translations
```

## 🚀 Getting Started

### Prerequisites
- Docker & Docker Compose
- .NET 10 SDK (untuk development tanpa Docker)
- Node.js 20+ (untuk development tanpa Docker)

### Quick Start
```bash
# Clone repository
git clone <repository-url>

# Start all services
docker-compose up -d

# Access applications
- Frontend: http://localhost:3000
- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger
- Keycloak: http://localhost:8080
- pgAdmin: http://localhost:5050
- Redis Commander: http://localhost:8081
```

## 📝 Development Workflow

1. **Backend Development**
   - Buat Entity di Domain layer
   - Buat Command/Query di Application layer
   - Implementasi Handler dengan MediatR
   - Tambahkan Validation dengan FluentValidation
   - Buat Controller endpoint
   - Tulis Unit & Integration Tests

2. **Frontend Development**
   - Buat API client function
   - Setup TanStack Query hooks
   - Buat UI components dengan shadcn/ui
   - Implementasi form dengan React Hook Form
   - Tambahkan i18n translations
   - Test responsive design

## 🧪 Testing Strategy

### Backend Tests
- **Unit Tests**: Domain logic, Application handlers
- **Integration Tests**: API endpoints, Database operations
- **Test Coverage**: Minimum 80%

### Frontend Tests
- Component tests (akan ditambahkan jika diperlukan)
- E2E tests (akan ditambahkan jika diperlukan)

## 📚 Documentation

Dokumentasi lengkap akan tersedia di:
- `README.md` - Setup & getting started
- `API_DOCS.md` - API documentation & examples
- `DESIGN_SYSTEM.md` - UI components & design tokens
- `DEPLOYMENT.md` - Deployment guide (akan ditambahkan)

## 🎯 Next Steps

Setelah rencana ini disetujui, kita akan:
1. Switch ke Code mode untuk implementasi
2. Mulai dengan setup backend structure
3. Implementasi fitur satu per satu sesuai todo list
4. Testing di setiap tahap
5. Dokumentasi lengkap

---

**Template ini dirancang untuk production-ready dengan best practices dan modern architecture.**