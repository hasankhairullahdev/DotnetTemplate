# Custom Login Page Setup

This document explains how to use the custom login page with Keycloak authentication.

## 🎨 Features

The custom login page includes:
- ✅ Username and password input fields
- ✅ Show/hide password toggle
- ✅ Loading state with spinner
- ✅ Error handling and display
- ✅ Automatic session creation with NextAuth
- ✅ Elegant design matching the landing page (red maroon theme)
- ✅ Animated background elements
- ✅ Glass morphism effects
- ✅ Responsive design
- ✅ Dark mode support

## 🔧 Keycloak Configuration

To enable the custom login page, you need to configure Keycloak to allow Direct Access Grants (Resource Owner Password Credentials flow).

### Step 1: Enable Direct Access Grants

1. Open Keycloak Admin Console: http://localhost:8080
2. Login with admin credentials (default: admin/admin)
3. Select your realm (e.g., `dotnet-template`)
4. Go to **Clients** → Select your client (e.g., `dotnet-template-client`)
5. Go to **Settings** tab
6. Scroll down to **Capability config** section
7. Enable **Direct access grants**: `ON`
8. Click **Save**

### Step 2: Configure Client Settings

Make sure these settings are configured:

```
Client ID: dotnet-template-client
Client Protocol: openid-connect
Access Type: confidential
Standard Flow Enabled: ON
Direct Access Grants Enabled: ON  ← Important!
Valid Redirect URIs: http://localhost:3000/*
Web Origins: http://localhost:3000
```

### Step 3: Get Client Secret

1. Go to **Credentials** tab
2. Copy the **Client Secret**
3. Update your `.env.local` file:

```env
KEYCLOAK_ID=dotnet-template-client
KEYCLOAK_SECRET=your-client-secret-here
KEYCLOAK_ISSUER=http://localhost:8080/realms/dotnet-template
NEXTAUTH_SECRET=your-nextauth-secret-here
NEXTAUTH_URL=http://localhost:3000
```

## 🚀 How It Works

### Authentication Flow

1. User enters username and password in custom form
2. Frontend sends credentials to `/api/auth/keycloak-login`
3. API route calls Keycloak token endpoint with credentials (Resource Owner Password Credentials flow)
4. Keycloak validates credentials and returns access_token, refresh_token, and id_token
5. API route fetches user info from Keycloak using the access token
6. API route creates NextAuth JWT session token with user data and tokens
7. Session cookie is set (httpOnly, secure in production)
8. User is redirected to dashboard
9. Subsequent requests use the session cookie for authentication

### API Endpoint

**POST** `/api/auth/keycloak-login`

Request:
```json
{
  "username": "testuser",
  "password": "password123"
}
```

Response (Success):
```json
{
  "success": true,
  "user": {
    "name": "Test User",
    "email": "testuser@example.com"
  }
}
```

Response (Error):
```json
{
  "error": "Invalid username or password"
}
```

## 🔐 Security Considerations

### ⚠️ Important Notes

1. **HTTPS Required**: In production, always use HTTPS
2. **Rate Limiting**: Implement rate limiting to prevent brute force attacks
3. **Password Policy**: Enforce strong password policies in Keycloak
4. **MFA Support**: Consider enabling MFA in Keycloak for additional security
5. **Audit Logging**: Enable audit logs in Keycloak

### Production Recommendations

For production environments, consider:

1. **Use OAuth Flow Instead**: More secure, supports MFA
2. **Implement CAPTCHA**: Prevent automated attacks
3. **Add Rate Limiting**: Use middleware or API gateway
4. **Monitor Failed Attempts**: Track and alert on suspicious activity
5. **Use Secure Cookies**: Set `secure`, `httpOnly`, `sameSite` flags

## 🧪 Testing

### Test Users

Create test users in Keycloak:

1. Go to **Users** → **Add user**
2. Fill in username, email, first name, last name
3. Click **Save**
4. Go to **Credentials** tab
5. Set password and disable **Temporary**
6. Click **Set Password**

### Test Login

1. Navigate to http://localhost:3000/auth/signin
2. Enter username and password
3. Click "Sign In"
4. Should redirect to dashboard on success

## 🎨 Customization

### Styling

The login page uses Tailwind CSS with custom gradients. To customize:

1. Edit `frontend/app/auth/signin/page.tsx`
2. Modify colors in gradient classes:
   - `from-red-700 to-orange-600` → Change to your colors
   - `border-red-200` → Change border colors
   - `bg-red-50` → Change background colors

### Form Fields

To add more fields (e.g., email, remember me):

```tsx
// Add state
const [email, setEmail] = useState("")
const [rememberMe, setRememberMe] = useState(false)

// Add input field
<Input
  type="email"
  value={email}
  onChange={(e) => setEmail(e.target.value)}
/>

// Add checkbox
<Checkbox
  checked={rememberMe}
  onCheckedChange={setRememberMe}
/>
```

## 🐛 Troubleshooting

### Error: "Invalid username or password"

**Kemungkinan Penyebab:**
- Keycloak tidak berjalan
- User tidak ada di Keycloak
- Password salah
- Direct Access Grants tidak diaktifkan

**Solusi:**
1. Pastikan Keycloak berjalan: http://localhost:8080
2. Verifikasi user ada di Keycloak Admin Console
3. Cek password benar (case-sensitive)
4. Pastikan Direct Access Grants enabled di client settings

### Error: "An error occurred during login"

**Kemungkinan Penyebab:**
- Environment variables tidak lengkap
- Client secret salah
- Keycloak issuer URL salah
- Network error

**Solusi:**
1. Cek browser console untuk error detail
2. Verifikasi semua environment variables di `.env.local`:
   ```env
   KEYCLOAK_ID=dotnet-template-client
   KEYCLOAK_SECRET=your-actual-secret
   KEYCLOAK_ISSUER=http://localhost:8080/realms/dotnet-template
   NEXTAUTH_SECRET=your-nextauth-secret
   NEXTAUTH_URL=http://localhost:3000
   ```
3. Restart Next.js dev server setelah update env variables

### Session Not Persisting

**Kemungkinan Penyebab:**
- Cookie tidak di-set
- NEXTAUTH_SECRET tidak ada
- Cookie settings salah

**Solusi:**
1. Buka DevTools → Application → Cookies
2. Cari cookie `next-auth.session-token`
3. Pastikan NEXTAUTH_SECRET ada di `.env.local`
4. Generate secret baru jika perlu:
   ```bash
   openssl rand -base64 32
   ```

### Error: "unauthorized_client"

**Kemungkinan Penyebab:**
- Direct Access Grants tidak enabled
- Client authentication tidak ON

**Solusi:**
1. Buka Keycloak Admin Console
2. Clients → dotnet-template-client → Settings
3. Pastikan:
   - Client authentication: **ON**
   - Direct access grants: **ON**
4. Save dan coba lagi

### Login Berhasil Tapi Tidak Redirect

**Kemungkinan Penyebab:**
- JavaScript error
- Session tidak dibuat

**Solusi:**
1. Cek browser console untuk error
2. Cek Network tab untuk response dari `/api/auth/keycloak-login`
3. Pastikan response status 200 dan `success: true`
4. Clear browser cache dan cookies

## 📚 Additional Resources

- [Keycloak Documentation](https://www.keycloak.org/documentation)
- [NextAuth.js Documentation](https://next-auth.js.org/)
- [OAuth 2.0 Resource Owner Password Credentials](https://oauth.net/2/grant-types/password/)

## 🔄 Alternative: OAuth Flow

If you prefer the standard OAuth flow (more secure):

```tsx
// Use this instead
const handleSignIn = async () => {
  await signIn("keycloak", { callbackUrl: "/dashboard" })
}
```

This will redirect to Keycloak's login page instead of using the custom form.

---

Made with ❤️ by Bob