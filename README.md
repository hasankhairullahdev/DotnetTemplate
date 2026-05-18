# DotnetTemplate - Modern .NET 10 Clean Architecture Template

Template aplikasi full-stack modern dengan .NET 10 API (Clean Architecture) dan Next.js 14 frontend dengan shadcn/ui dan tema merah minimalis.

## 🏗️ Arsitektur

### Backend (.NET 10)
- **Clean Architecture** dengan 4 layer (Domain, Application, Infrastructure, API)
- **CQRS Pattern** menggunakan MediatR
- **Repository Pattern** dengan Unit of Work
- **Entity Framework Core** dengan PostgreSQL
- **FluentValidation** untuk request validation
- **AutoMapper** untuk DTO mapping
- **Serilog** untuk structured logging
- **Swagger/OpenAPI** documentation
- **Global Exception Handling** middleware

### Frontend (Next.js 14) - Coming Soon
- **Next.js 14** dengan App Router dan TypeScript
- **shadcn/ui** component library
- **Tailwind CSS** dengan custom red theme
- **TanStack Query** untuk API calls
- **Zustand** untuk state management
- **NextAuth.js** dengan Keycloak
- **React Hook Form + Zod** validation

## 🚀 Quick Start

### Prerequisites
- Docker & Docker Compose
- .NET 10 SDK (untuk development lokal)
- Node.js 20+ (untuk frontend development)

### 1. Clone Repository
```bash
git clone <repository-url>
cd DotnetTemplate
```

### 2. Start Infrastructure Services
```bash
# Start PostgreSQL, Redis, Keycloak, pgAdmin, Redis Commander
docker-compose up -d
```

**Services yang akan berjalan:**
- PostgreSQL: `localhost:5432`
- pgAdmin: `http://localhost:5050` (admin@dotnettemplate.com / admin123)
- Redis: `localhost:6379`
- Redis Commander: `http://localhost:8081`
- Keycloak: `http://localhost:8080` (admin / admin123)

### 3. Update Connection String (Opsional)
Edit `src/DotnetTemplate.API/appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=dotnettemplate;Username=postgres;Password=postgres123"
  }
}
```

### 4. Run Database Migrations
```bash
cd src/DotnetTemplate.API
dotnet ef database update
```

Atau migrations akan otomatis dijalankan saat aplikasi start.

### 5. Run API
```bash
cd src/DotnetTemplate.API
dotnet run
```

API akan berjalan di:
- HTTP: `http://localhost:5000`
- Swagger UI: `http://localhost:5000/swagger`

## 📁 Struktur Project

```
DotnetTemplate/
├── src/
│   ├── DotnetTemplate.Domain/          # Domain layer (Entities, Value Objects, Events)
│   │   ├── Common/                     # Base classes & interfaces
│   │   ├── Entities/                   # Domain entities
│   │   ├── Events/                     # Domain events
│   │   └── Interfaces/                 # Repository interfaces
│   │
│   ├── DotnetTemplate.Application/     # Application layer (Use Cases, DTOs)
│   │   ├── Commands/                   # CQRS Commands
│   │   ├── Queries/                    # CQRS Queries
│   │   ├── DTOs/                       # Data Transfer Objects
│   │   ├── Mappings/                   # AutoMapper profiles
│   │   ├── Validators/                 # FluentValidation validators
│   │   └── Common/                     # Shared application logic
│   │
│   ├── DotnetTemplate.Infrastructure/  # Infrastructure layer (Data Access, External Services)
│   │   ├── Data/                       # EF Core DbContext & Configurations
│   │   ├── Repositories/               # Repository implementations
│   │   └── Services/                   # External service implementations
│   │
│   └── DotnetTemplate.API/             # API layer (Controllers, Middleware)
│       ├── Controllers/                # API Controllers
│       ├── Middleware/                 # Custom middleware
│       └── Program.cs                  # Application entry point
│
├── docker-compose.yml                  # Docker Compose configuration
├── ARCHITECTURE.md                     # Detailed architecture documentation
└── README.md                           # This file
```

## 🔧 Development

### Build Solution
```bash
dotnet build
```

### Run Tests (Coming Soon)
```bash
dotnet test
```

### Create New Migration
```bash
cd src/DotnetTemplate.Infrastructure
dotnet ef migrations add MigrationName --startup-project ../DotnetTemplate.API
```

### Apply Migrations
```bash
cd src/DotnetTemplate.API
dotnet ef database update
```

### Remove Last Migration
```bash
cd src/DotnetTemplate.Infrastructure
dotnet ef migrations remove --startup-project ../DotnetTemplate.API
```

## 📚 API Endpoints

### Products
- `GET /api/products` - List products dengan pagination, search, filtering
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create new product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Soft delete product

**Example Request (Create Product):**
```bash
curl -X POST http://localhost:5000/api/products \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Product Name",
    "sku": "PROD-001",
    "description": "Product description",
    "price": 99.99,
    "stock": 100,
    "categoryId": 1
  }'
```

**Example Request (List Products):**
```bash
curl "http://localhost:5000/api/products?pageNumber=1&pageSize=10&searchTerm=product&minPrice=0&maxPrice=1000"
```

## 🐳 Docker

### Build API Image
```bash
docker build -f src/DotnetTemplate.API/Dockerfile -t dotnettemplate-api .
```

### Run with Docker Compose
```bash
# Start all services including API
docker-compose up -d

# View logs
docker-compose logs -f api

# Stop all services
docker-compose down

# Stop and remove volumes
docker-compose down -v
```

## 🔐 Authentication (Coming Soon)

Keycloak akan digunakan untuk authentication & authorization:
1. Access Keycloak Admin: `http://localhost:8080`
2. Login dengan: `admin / admin123`
3. Create realm: `dotnettemplate`
4. Create client untuk API dan Frontend
5. Configure roles dan permissions

## 📊 Database Management

### pgAdmin
1. Access: `http://localhost:5050`
2. Login: `admin@dotnettemplate.com / admin123`
3. Add Server:
   - Name: DotnetTemplate
   - Host: postgres
   - Port: 5432
   - Database: dotnettemplate
   - Username: postgres
   - Password: postgres123

### Redis Commander
1. Access: `http://localhost:8081`
2. Redis akan otomatis terdeteksi

## 🎨 Design System (Frontend - Coming Soon)

### Color Palette (Red Theme)
- Primary: Red shades (#DC2626, #EF4444, #F87171)
- Secondary: Gray shades
- Accent: Complementary colors

### Typography
- Font Family: Inter
- Headings: Bold weights
- Body: Regular weights

### Components
- Modern minimalist design
- Elevated cards dengan shadows
- Smooth animations
- Responsive design

## 📝 TODO List

### Backend ✅
- [x] Clean Architecture setup
- [x] Domain layer
- [x] Application layer (CQRS)
- [x] Infrastructure layer (EF Core, Repositories)
- [x] API layer (Controllers)
- [x] FluentValidation
- [x] AutoMapper
- [x] Serilog logging
- [x] Swagger documentation
- [x] CRUD API examples
- [x] Global error handling
- [x] Docker Compose setup
- [x] Dockerfile untuk API
- [ ] Keycloak integration
- [ ] Redis caching
- [ ] Rate limiting
- [ ] Health checks
- [ ] API versioning
- [ ] Unit tests
- [ ] Integration tests

### Frontend 🚧
- [ ] Next.js 14 setup
- [ ] shadcn/ui integration
- [ ] Tailwind CSS red theme
- [ ] NextAuth.js dengan Keycloak
- [ ] TanStack Query
- [ ] Zustand state management
- [ ] React Hook Form + Zod
- [ ] Dashboard layout
- [ ] CRUD pages
- [ ] Dark/Light mode
- [ ] i18n (ID/EN)
- [ ] Responsive design

## 🤝 Contributing

Contributions are welcome! Please read the contributing guidelines first.

## 📄 License

This project is licensed under the MIT License.

## 👨‍💻 Author

Made with ❤️ by Bob

---

**Note:** Project ini masih dalam tahap development aktif. Beberapa fitur mungkin belum lengkap atau masih dalam proses implementasi.