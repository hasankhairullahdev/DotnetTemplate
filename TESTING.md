# Testing Guide - DotNet Template

Panduan lengkap untuk testing semua features yang sudah diimplementasikan.

## 📋 Table of Contents

- [Prerequisites](#prerequisites)
- [Quick Start](#quick-start)
- [Backend Testing](#backend-testing)
- [Frontend Testing](#frontend-testing)
- [Integration Testing](#integration-testing)
- [Troubleshooting](#troubleshooting)

## 🎯 Prerequisites

### Required Software:
- ✅ Docker Desktop atau Podman
- ✅ .NET 10 SDK
- ✅ Node.js 18+ dan npm
- ✅ PowerShell (untuk Windows)

### Check Installation:
```powershell
# Check Docker
docker --version

# Check .NET
dotnet --version

# Check Node.js
node --version
npm --version
```

## 🚀 Quick Start

### 1. Start All Services

```powershell
# Navigate to project directory
cd d:\PROJECT\DotnetTemplate

# Start all services (PostgreSQL, Redis, Keycloak, API, Frontend)
.\scripts\dev.ps1

# Wait for all services to be healthy (2-3 minutes)
```

### 2. Verify Services

```powershell
# Check service status
.\scripts\status.ps1
```

**Expected Output:**
```
✅ PostgreSQL: Running (Healthy)
✅ Redis: Running (Healthy)
✅ Keycloak: Running (Healthy)
✅ pgAdmin: Running
✅ Redis Commander: Running
```

### 3. Access Applications

| Service | URL | Credentials |
|---------|-----|-------------|
| **Frontend** | http://localhost:3000 | - |
| **Backend API** | http://localhost:5000 | - |
| **Swagger UI** | http://localhost:5000/swagger | - |
| **Keycloak** | http://localhost:8080 | admin / admin |
| **pgAdmin** | http://localhost:5050 | admin@admin.com / admin |
| **Redis Commander** | http://localhost:8081 | - |

---

## 🔧 Backend Testing

### Test 1: Health Checks ✅

**Endpoint:** `GET http://localhost:5000/health`

**Expected Response:**
```json
{
  "status": "Healthy",
  "totalDuration": "00:00:00.123",
  "entries": {
    "PostgreSQL": {
      "status": "Healthy"
    },
    "Redis": {
      "status": "Healthy"
    },
    "Keycloak": {
      "status": "Healthy"
    }
  }
}
```

**Test Steps:**
1. Open browser: http://localhost:5000/health
2. Verify all services show "Healthy"
3. Check response time < 1 second

---

### Test 2: API Versioning ✅

**Test URL Versioning:**
```bash
# Version 1
curl http://localhost:5000/api/v1/products

# Version 2 (if implemented)
curl http://localhost:5000/api/v2/products
```

**Test Header Versioning:**
```bash
curl -H "X-Api-Version: 1.0" http://localhost:5000/api/products
```

**Expected:** Both methods should work

---

### Test 3: Products CRUD ✅

#### 3.1 Get All Products
```bash
GET http://localhost:5000/api/v1/products
```

**Expected Response:**
```json
{
  "data": {
    "items": [],
    "pageNumber": 1,
    "pageSize": 10,
    "totalPages": 0,
    "totalCount": 0
  },
  "succeeded": true,
  "message": null
}
```

#### 3.2 Create Product
```bash
POST http://localhost:5000/api/v1/products
Content-Type: application/json

{
  "name": "Test Product",
  "description": "Test Description",
  "sku": "TEST-001",
  "price": 99.99,
  "stock": 100,
  "categoryId": "00000000-0000-0000-0000-000000000000",
  "isActive": true
}
```

**Expected Response:**
```json
{
  "data": {
    "id": "guid-here",
    "name": "Test Product",
    "createdAt": "2026-05-07T...",
    "createdBy": "system"
  },
  "succeeded": true,
  "message": "Product created successfully"
}
```

#### 3.3 Get Product by ID
```bash
GET http://localhost:5000/api/v1/products/{id}
```

#### 3.4 Update Product
```bash
PUT http://localhost:5000/api/v1/products/{id}
Content-Type: application/json

{
  "name": "Updated Product",
  "price": 149.99
}
```

**Check Audit Trail:**
- `modifiedAt` should be updated
- `modifiedBy` should be "system" (or user if authenticated)

#### 3.5 Delete Product (Soft Delete)
```bash
DELETE http://localhost:5000/api/v1/products/{id}
```

**Verify:**
- Product should not appear in GET all
- Check database: `isDeleted` = true
- `deletedAt` and `deletedBy` should be set

---

### Test 4: Caching ✅

**Test Redis Caching:**

1. **First Request (Cache Miss):**
```bash
GET http://localhost:5000/api/v1/products
# Check response time: ~100-200ms
```

2. **Second Request (Cache Hit):**
```bash
GET http://localhost:5000/api/v1/products
# Check response time: ~10-20ms (much faster!)
```

3. **Verify in Redis Commander:**
   - Open: http://localhost:8081
   - Look for keys like: `GetProductsQuery:*`

4. **Test Cache Invalidation:**
```bash
# Create new product
POST http://localhost:5000/api/v1/products
# Cache should be cleared

# Get products again
GET http://localhost:5000/api/v1/products
# Should be cache miss (slower)
```

---

### Test 5: Rate Limiting ✅

**Test Rate Limits:**

```bash
# Send 70 requests quickly (limit is 60/min)
for i in {1..70}; do
  curl http://localhost:5000/api/v1/products
done
```

**Expected:**
- First 60 requests: Success (200 OK)
- Requests 61-70: Rate limited (429 Too Many Requests)

**Response when rate limited:**
```json
{
  "message": "API calls quota exceeded! maximum admitted 60 per 1m."
}
```

---

### Test 6: Validation ✅

**Test FluentValidation:**

```bash
POST http://localhost:5000/api/v1/products
Content-Type: application/json

{
  "name": "",
  "price": -10
}
```

**Expected Response (400 Bad Request):**
```json
{
  "succeeded": false,
  "message": "Validation failed",
  "errors": {
    "Name": ["Name is required"],
    "Price": ["Price must be greater than 0"]
  }
}
```

---

### Test 7: Logging ✅

**Check Logs:**

```powershell
# View API logs
.\scripts\logs.ps1 api

# Or check log files
Get-Content src\DotnetTemplate.API\logs\log-*.txt -Tail 50
```

**Expected Log Entries:**
```
[INF] HTTP GET /api/v1/products responded 200 in 123ms
[INF] Cache hit for key: GetProductsQuery:...
[WRN] Rate limit exceeded for IP: 127.0.0.1
[ERR] Validation failed: Name is required
```

---

### Test 8: Swagger Documentation ✅

**Test Swagger UI:**

1. Open: http://localhost:5000/swagger
2. Verify all endpoints are listed
3. Test "Try it out" functionality
4. Check request/response schemas

**Expected:**
- ✅ All CRUD endpoints visible
- ✅ Request/response examples shown
- ✅ Validation rules documented
- ✅ Can execute requests directly

---

## 🎨 Frontend Testing

### Test 1: Landing Page ✅

**URL:** http://localhost:3000

**Test Checklist:**
- [ ] Page loads without errors
- [ ] Feature cards displayed
- [ ] "Get Started" button works
- [ ] Dark/Light mode toggle works
- [ ] Responsive on mobile (resize browser)

---

### Test 2: Authentication ✅

#### 2.1 Sign In Flow

**Steps:**
1. Go to: http://localhost:3000/auth/signin
2. Click "Sign in with Keycloak"
3. Should redirect to Keycloak login
4. Enter credentials: `testuser` / `password123`
5. Should redirect back to dashboard

**Expected:**
- ✅ Smooth redirect to Keycloak
- ✅ Login form appears
- ✅ After login, redirects to /dashboard
- ✅ User info shown in header

#### 2.2 Protected Routes

**Test:**
1. Sign out (if signed in)
2. Try to access: http://localhost:3000/dashboard
3. Should redirect to /auth/signin

**Expected:**
- ✅ Cannot access dashboard without login
- ✅ Redirects to sign in page
- ✅ After sign in, redirects back to dashboard

#### 2.3 Session Management

**Test:**
1. Sign in
2. Refresh page
3. Session should persist

**Expected:**
- ✅ User stays logged in after refresh
- ✅ User info still shown in header
- ✅ Can access protected routes

---

### Test 3: Dashboard Layout ✅

**URL:** http://localhost:3000/dashboard

**Test Checklist:**

**Sidebar:**
- [ ] Sidebar visible on left
- [ ] Click collapse button → sidebar collapses
- [ ] Smooth 300ms animation
- [ ] Menu items clickable
- [ ] Active menu item highlighted

**Header:**
- [ ] User profile shown (name, email)
- [ ] Dark mode toggle works
- [ ] Notification bell present
- [ ] User dropdown menu works
- [ ] Sign out button works

**Breadcrumb:**
- [ ] Shows current page path
- [ ] Updates when navigating
- [ ] Clickable breadcrumb items

**Mobile Responsive:**
- [ ] Resize to mobile width
- [ ] Sidebar becomes drawer
- [ ] Hamburger menu appears
- [ ] All features still accessible

---

### Test 4: Products Management ✅

**URL:** http://localhost:3000/dashboard/products

#### 4.1 View Products

**Test Checklist:**
- [ ] Products table displayed
- [ ] Columns: Name, SKU, Price, Stock, Category, Status, Actions
- [ ] Pagination works (if > 10 items)
- [ ] Sorting works (click column headers)
- [ ] Loading skeleton shown initially

#### 4.2 Create Product

**Steps:**
1. Click "Add Product" button
2. Dialog opens
3. Fill form:
   - Name: "Test Product"
   - Description: "Test Description"
   - SKU: "TEST-001"
   - Price: 99.99
   - Stock: 100
   - Select Category
   - Active: Yes
4. Click "Create"

**Expected:**
- ✅ Dialog opens smoothly
- ✅ Form validation works (try empty fields)
- ✅ Success toast appears
- ✅ Table updates automatically
- ✅ New product appears in list

#### 4.3 Edit Product

**Steps:**
1. Click "Edit" button on a product
2. Dialog opens with pre-filled data
3. Change name to "Updated Product"
4. Click "Update"

**Expected:**
- ✅ Dialog shows current values
- ✅ Can modify fields
- ✅ Success toast appears
- ✅ Table updates with new data

#### 4.4 Delete Product

**Steps:**
1. Click "Delete" button
2. Confirmation dialog appears
3. Click "Delete"

**Expected:**
- ✅ Confirmation dialog shown
- ✅ Success toast appears
- ✅ Product removed from table
- ✅ Soft delete (check database)

#### 4.5 Search & Filter

**Test:**
1. Type in search box
2. Table filters in real-time
3. Clear search → shows all

**Expected:**
- ✅ Instant search results
- ✅ No page reload
- ✅ Shows "No results" if empty

---

### Test 5: Categories Management ✅

**URL:** http://localhost:3000/dashboard/categories

**Test Same as Products:**
- [ ] View categories
- [ ] Create category
- [ ] Edit category
- [ ] Delete category
- [ ] Search & filter

---

### Test 6: Dark Mode ✅

**Test:**
1. Click sun/moon icon in header
2. Theme should toggle
3. Refresh page
4. Theme should persist

**Expected:**
- ✅ Smooth transition
- ✅ All colors change
- ✅ Preference saved
- ✅ Works across all pages

---

### Test 7: Form Validation ✅

**Test Product Form:**

1. Click "Add Product"
2. Try to submit empty form
3. Should show validation errors

**Expected Errors:**
- "Name is required"
- "SKU is required"
- "Price must be greater than 0"
- "Stock must be greater than or equal to 0"
- "Category is required"

**Test:**
- [ ] All required fields validated
- [ ] Number fields validated (min/max)
- [ ] Error messages shown
- [ ] Cannot submit invalid form

---

### Test 8: Loading States ✅

**Test:**
1. Open Products page
2. Should see skeleton loaders
3. After data loads, skeletons disappear

**Expected:**
- ✅ Skeleton shown while loading
- ✅ Smooth transition to data
- ✅ No layout shift
- ✅ Loading indicators on buttons

---

### Test 9: Error Handling ✅

**Test API Error:**

1. Stop backend API:
```powershell
docker stop dotnettemplate-api
```

2. Try to load Products page
3. Should show error message

**Expected:**
- ✅ Error toast appears
- ✅ User-friendly error message
- ✅ Retry button available
- ✅ No app crash

4. Restart API:
```powershell
docker start dotnettemplate-api
```

---

### Test 10: Toast Notifications ✅

**Test:**
1. Create product → Success toast (green)
2. Update product → Success toast (green)
3. Delete product → Success toast (green)
4. Validation error → Error toast (red)
5. API error → Error toast (red)

**Expected:**
- ✅ Toasts appear bottom-right
- ✅ Auto-dismiss after 3 seconds
- ✅ Can manually dismiss
- ✅ Multiple toasts stack nicely

---

## 🔗 Integration Testing

### Test 1: End-to-End Flow ✅

**Complete User Journey:**

1. **Start:** Open http://localhost:3000
2. **Sign In:** Click "Get Started" → Sign in with Keycloak
3. **Dashboard:** View dashboard stats
4. **Create Category:**
   - Go to Categories
   - Create "Electronics"
5. **Create Product:**
   - Go to Products
   - Create "Laptop" in Electronics category
6. **Edit Product:**
   - Update price to 1499.99
7. **View Changes:**
   - Verify updated in table
8. **Delete Product:**
   - Delete the product
9. **Sign Out:**
   - Click user menu → Sign out

**Expected:**
- ✅ All steps work smoothly
- ✅ No errors in console
- ✅ Data persists correctly
- ✅ Audit trail recorded

---

### Test 2: Cache Behavior ✅

**Test:**

1. **Load Products Page:**
   - First load: ~200ms (cache miss)
   - Refresh: ~20ms (cache hit)

2. **Create New Product:**
   - Cache should invalidate

3. **Load Products Again:**
   - Should be cache miss (slower)
   - Then cache hit on refresh

**Verify in Redis Commander:**
- Check cache keys
- See TTL (time to live)
- Verify invalidation

---

### Test 3: Concurrent Users ✅

**Test:**

1. Open 2 browser windows (or use incognito)
2. Sign in as different users (if available)
3. Both create products simultaneously
4. Verify both see updates

**Expected:**
- ✅ No conflicts
- ✅ Both users see all products
- ✅ Audit trail shows correct users

---

## 🐛 Troubleshooting

### Issue: Services Won't Start

**Solution:**
```powershell
# Clean everything
.\scripts\clean.ps1

# Restart
.\scripts\dev.ps1
```

---

### Issue: Port Already in Use

**Solution:**
```powershell
# Check what's using the port
netstat -ano | findstr :5000

# Kill the process
taskkill /PID <process-id> /F
```

---

### Issue: Database Connection Failed

**Solution:**
```powershell
# Check PostgreSQL logs
docker logs dotnettemplate-postgres

# Restart PostgreSQL
docker restart dotnettemplate-postgres
```

---

### Issue: Frontend Build Errors

**Solution:**
```powershell
cd frontend

# Clean install
Remove-Item -Recurse -Force node_modules
Remove-Item -Force package-lock.json
npm install

# Restart dev server
npm run dev
```

---

### Issue: Keycloak Not Accessible

**Solution:**
```powershell
# Wait for Keycloak to fully start (takes 2-3 minutes)
docker logs dotnettemplate-keycloak

# Look for: "Keycloak 23.0.0 started"
```

---

## ✅ Testing Checklist

### Backend (12 Tests)
- [ ] Health checks working
- [ ] API versioning working
- [ ] Products CRUD working
- [ ] Categories CRUD working
- [ ] Caching working
- [ ] Cache invalidation working
- [ ] Rate limiting working
- [ ] Validation working
- [ ] Logging working
- [ ] Swagger documentation working
- [ ] Audit trail working
- [ ] Soft delete working

### Frontend (15 Tests)
- [ ] Landing page working
- [ ] Sign in flow working
- [ ] Protected routes working
- [ ] Session management working
- [ ] Dashboard layout working
- [ ] Sidebar working
- [ ] Dark mode working
- [ ] Products CRUD working
- [ ] Categories CRUD working
- [ ] Form validation working
- [ ] Loading states working
- [ ] Error handling working
- [ ] Toast notifications working
- [ ] Search & filter working
- [ ] Mobile responsive working

### Integration (3 Tests)
- [ ] End-to-end flow working
- [ ] Cache behavior working
- [ ] Concurrent users working

---

## 📊 Performance Benchmarks

### Expected Response Times:

| Operation | Expected Time |
|-----------|---------------|
| Health Check | < 100ms |
| Get Products (cached) | < 50ms |
| Get Products (uncached) | < 200ms |
| Create Product | < 300ms |
| Update Product | < 300ms |
| Delete Product | < 200ms |
| Page Load (Frontend) | < 2s |
| Sign In Flow | < 3s |

---

## 🎯 Success Criteria

**Project is ready for production if:**

✅ All backend tests pass
✅ All frontend tests pass
✅ All integration tests pass
✅ No console errors
✅ Performance within benchmarks
✅ Mobile responsive works
✅ Dark mode works
✅ Authentication works
✅ Audit trail records correctly
✅ Caching improves performance

---

## 📝 Test Report Template

```markdown
# Test Report - [Date]

## Environment
- OS: Windows 11
- Docker: 24.x
- .NET: 10.0
- Node: 18.x

## Test Results

### Backend: ✅ PASS / ❌ FAIL
- Health Checks: ✅
- CRUD Operations: ✅
- Caching: ✅
- Rate Limiting: ✅
- Validation: ✅

### Frontend: ✅ PASS / ❌ FAIL
- Authentication: ✅
- Dashboard: ✅
- Products: ✅
- Categories: ✅
- Dark Mode: ✅

### Integration: ✅ PASS / ❌ FAIL
- End-to-End: ✅
- Cache Behavior: ✅
- Concurrent Users: ✅

## Issues Found
1. [Issue description]
2. [Issue description]

## Recommendations
1. [Recommendation]
2. [Recommendation]
```

---

**Happy Testing! 🚀**

Jika menemukan bug atau issue, silakan dokumentasikan dan laporkan.