# Authentication & Authorization

Dokumentasi lengkap untuk setup dan penggunaan authentication dengan NextAuth.js dan Keycloak.

## 📋 Table of Contents

- [Overview](#overview)
- [Architecture](#architecture)
- [Setup Keycloak](#setup-keycloak)
- [Frontend Configuration](#frontend-configuration)
- [Backend Configuration](#backend-configuration)
- [Usage Examples](#usage-examples)
- [Security Best Practices](#security-best-practices)

## 🎯 Overview

Aplikasi ini menggunakan:
- **NextAuth.js v5** (beta) untuk authentication di frontend
- **Keycloak** sebagai Identity Provider (IdP)
- **JWT tokens** untuk authorization
- **Role-based access control (RBAC)**

## 🏗️ Architecture

```
┌─────────────┐      ┌──────────────┐      ┌─────────────┐
│   Browser   │─────▶│  Next.js App │─────▶│  Keycloak   │
│  (Client)   │◀─────│  (Frontend)  │◀─────│    (IdP)    │
└─────────────┘      └──────────────┘      └─────────────┘
                            │
                            │ JWT Token
                            ▼
                     ┌──────────────┐
                     │  .NET API    │
                     │  (Backend)   │
                     └──────────────┘
```

### Flow:
1. User clicks "Sign in with Keycloak"
2. Redirected to Keycloak login page
3. After successful login, Keycloak returns tokens
4. NextAuth.js stores tokens in session
5. Frontend sends JWT token to backend API
6. Backend validates token and authorizes request

## 🔧 Setup Keycloak

### 1. Start Keycloak (via Docker Compose)

```bash
# Start all services including Keycloak
.\scripts\dev.ps1

# Keycloak will be available at:
# http://localhost:8080
```

### 2. Access Keycloak Admin Console

- URL: `http://localhost:8080`
- Username: `admin`
- Password: `admin`

### 3. Create Realm

1. Click "Create Realm"
2. Name: `dotnet-template`
3. Click "Create"

### 4. Create Client

1. Go to "Clients" → "Create client"
2. **General Settings:**
   - Client ID: `dotnet-template-client`
   - Client Protocol: `openid-connect`
   - Click "Next"

3. **Capability config:**
   - Client authentication: `ON`
   - Authorization: `OFF`
   - Authentication flow:
     - ✅ Standard flow
     - ✅ Direct access grants
   - Click "Next"

4. **Login settings:**
   - Root URL: `http://localhost:3000`
   - Home URL: `http://localhost:3000`
   - Valid redirect URIs: `http://localhost:3000/*`
   - Valid post logout redirect URIs: `http://localhost:3000/*`
   - Web origins: `http://localhost:3000`
   - Click "Save"

5. **Get Client Secret:**
   - Go to "Credentials" tab
   - Copy the "Client secret"
   - Update `frontend/.env.local`:
     ```env
     KEYCLOAK_SECRET=your-copied-client-secret
     ```

### 5. Create Roles

1. Go to "Realm roles" → "Create role"
2. Create these roles:
   - `admin` - Full access
   - `user` - Basic access
   - `manager` - Management access

### 6. Create Users

1. Go to "Users" → "Create new user"
2. **User details:**
   - Username: `testuser`
   - Email: `testuser@example.com`
   - Email verified: `ON`
   - Click "Create"

3. **Set Password:**
   - Go to "Credentials" tab
   - Click "Set password"
   - Password: `password123`
   - Temporary: `OFF`
   - Click "Save"

4. **Assign Roles:**
   - Go to "Role mapping" tab
   - Click "Assign role"
   - Select roles (e.g., `user`, `admin`)
   - Click "Assign"

## 🎨 Frontend Configuration

### Environment Variables

File: `frontend/.env.local`

```env
# NextAuth Configuration
NEXTAUTH_URL=http://localhost:3000
NEXTAUTH_SECRET=your-secret-key-change-this-in-production

# Keycloak Configuration
KEYCLOAK_ID=dotnet-template-client
KEYCLOAK_SECRET=your-keycloak-client-secret
KEYCLOAK_ISSUER=http://localhost:8080/realms/dotnet-template
```

### Generate NEXTAUTH_SECRET

```bash
# Using OpenSSL
openssl rand -base64 32

# Using Node.js
node -e "console.log(require('crypto').randomBytes(32).toString('base64'))"
```

### Files Structure

```
frontend/
├── lib/
│   ├── auth.ts                    # NextAuth configuration
│   └── api/
│       └── auth-client.ts         # Axios client with auth
├── hooks/
│   └── use-session.ts             # Custom session hooks
├── components/
│   └── providers/
│       └── session-provider.tsx   # Session provider wrapper
├── app/
│   ├── api/
│   │   └── auth/
│   │       └── [...nextauth]/
│   │           └── route.ts       # NextAuth API routes
│   └── auth/
│       ├── signin/
│       │   └── page.tsx           # Sign in page
│       └── error/
│           └── page.tsx           # Auth error page
├── middleware.ts                  # Route protection
└── types/
    └── next-auth.d.ts            # TypeScript definitions
```

## 🔐 Backend Configuration

### Install NuGet Packages

```bash
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
```

### Configure JWT Authentication

File: `src/DotnetTemplate.API/Program.cs`

```csharp
// Add JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["Keycloak:Authority"];
        options.Audience = builder.Configuration["Keycloak:Audience"];
        options.RequireHttpsMetadata = false; // Only for development
        
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => 
        policy.RequireRole("admin"));
    options.AddPolicy("UserOrAdmin", policy => 
        policy.RequireRole("user", "admin"));
});

// Add middleware
app.UseAuthentication();
app.UseAuthorization();
```

### appsettings.json

```json
{
  "Keycloak": {
    "Authority": "http://localhost:8080/realms/dotnet-template",
    "Audience": "dotnet-template-client"
  }
}
```

### Protect Controllers

```csharp
[Authorize] // Require authentication
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
public class ProductsController : BaseApiController
{
    [HttpGet]
    [Authorize(Roles = "user,admin")] // Require specific roles
    public async Task<IActionResult> GetAll()
    {
        // ...
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")] // Require policy
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command)
    {
        // ...
    }
}
```

## 💻 Usage Examples

### 1. Sign In

```typescript
import { signIn } from "next-auth/react"

// Redirect to Keycloak login
await signIn("keycloak", { callbackUrl: "/dashboard" })
```

### 2. Sign Out

```typescript
import { signOut } from "next-auth/react"

// Sign out and redirect
await signOut({ callbackUrl: "/" })
```

### 3. Get Session (Client Component)

```typescript
"use client"

import { useSession } from "@/hooks/use-session"

export function ProfileButton() {
  const { session, isAuthenticated, isLoading } = useSession()

  if (isLoading) return <div>Loading...</div>
  if (!isAuthenticated) return <div>Not signed in</div>

  return (
    <div>
      <p>Welcome, {session?.user?.name}</p>
      <p>Email: {session?.user?.email}</p>
    </div>
  )
}
```

### 4. Get Session (Server Component)

```typescript
import { auth } from "@/lib/auth"

export default async function ProfilePage() {
  const session = await auth()

  if (!session) {
    return <div>Not authenticated</div>
  }

  return (
    <div>
      <h1>Profile</h1>
      <p>Name: {session.user?.name}</p>
      <p>Email: {session.user?.email}</p>
      <p>Roles: {session.roles?.join(", ")}</p>
    </div>
  )
}
```

### 5. Check Roles

```typescript
"use client"

import { useAuth } from "@/hooks/use-session"

export function AdminPanel() {
  const { hasRole, hasAnyRole, hasAllRoles } = useAuth()

  if (!hasRole("admin")) {
    return <div>Access denied</div>
  }

  return <div>Admin Panel</div>
}
```

### 6. Protected API Calls

```typescript
import authApiClient from "@/lib/api/auth-client"

// Automatically includes JWT token from session
const response = await authApiClient.get("/products")
```

### 7. Middleware Protection

File: `middleware.ts`

```typescript
import { auth } from "@/lib/auth"

export default auth((req) => {
  const isLoggedIn = !!req.auth
  const isOnDashboard = req.nextUrl.pathname.startsWith("/dashboard")

  if (isOnDashboard && !isLoggedIn) {
    return NextResponse.redirect(new URL("/auth/signin", req.url))
  }
})
```

## 🔒 Security Best Practices

### 1. Environment Variables

- ✅ Never commit `.env.local` to git
- ✅ Use strong, random `NEXTAUTH_SECRET`
- ✅ Rotate secrets regularly
- ✅ Use different secrets for dev/staging/prod

### 2. Token Management

- ✅ Tokens stored in HTTP-only cookies (NextAuth default)
- ✅ Short token expiration (30 minutes recommended)
- ✅ Implement token refresh
- ✅ Clear tokens on logout

### 3. HTTPS in Production

```typescript
// auth.ts
export const authConfig: NextAuthConfig = {
  // ...
  cookies: {
    sessionToken: {
      name: `__Secure-next-auth.session-token`,
      options: {
        httpOnly: true,
        sameSite: 'lax',
        path: '/',
        secure: true // HTTPS only in production
      }
    }
  }
}
```

### 4. CORS Configuration

```csharp
// Program.cs
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000") // Frontend URL
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

app.UseCors("AllowFrontend");
```

### 5. Rate Limiting

Already configured in the application:
- 60 requests per minute per IP
- 1000 requests per hour per IP

### 6. Input Validation

- ✅ Validate all user inputs
- ✅ Use FluentValidation on backend
- ✅ Use Zod validation on frontend
- ✅ Sanitize data before storage

## 🧪 Testing Authentication

### Test User Credentials

```
Username: testuser
Password: password123
Roles: user, admin
```

### Test Flow

1. Start services: `.\scripts\dev.ps1`
2. Open browser: `http://localhost:3000`
3. Click "Sign In"
4. Enter test credentials
5. Verify redirect to dashboard
6. Check user profile in header
7. Test protected routes
8. Sign out

## 🐛 Troubleshooting

### Issue: "Invalid redirect URI"

**Solution:** Check Keycloak client configuration:
- Valid redirect URIs must include `http://localhost:3000/*`
- Web origins must include `http://localhost:3000`

### Issue: "Invalid client secret"

**Solution:** 
1. Go to Keycloak → Clients → dotnet-template-client → Credentials
2. Copy the client secret
3. Update `KEYCLOAK_SECRET` in `.env.local`
4. Restart Next.js dev server

### Issue: "Token validation failed"

**Solution:**
- Check `KEYCLOAK_ISSUER` matches realm URL exactly
- Verify backend `Keycloak:Authority` configuration
- Ensure Keycloak is running and accessible

### Issue: "CORS error"

**Solution:**
- Add frontend URL to Keycloak client's "Web origins"
- Configure CORS in backend API
- Check browser console for specific CORS error

## 📚 Additional Resources

- [NextAuth.js Documentation](https://next-auth.js.org/)
- [Keycloak Documentation](https://www.keycloak.org/documentation)
- [JWT.io](https://jwt.io/) - Decode and verify JWT tokens
- [OAuth 2.0 Simplified](https://www.oauth.com/)

---

**Made with ❤️ by Bob**