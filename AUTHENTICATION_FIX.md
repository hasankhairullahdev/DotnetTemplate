# Authentication Fix Documentation

## Issues Fixed

### 1. Session Cookie Size Exceeded (4096 bytes limit)
**Problem:** The JWT tokens from Keycloak were too large, causing the session cookie to exceed the browser's 4096-byte limit.

**Solution:**
- Added explicit cookie configuration in `frontend/lib/auth.ts`
- Optimized JWT callback to store only essential token information
- Added `trustHost: true` to handle proxy scenarios
- Configured proper cookie settings with httpOnly and sameSite attributes

### 2. 404 Errors on `/api/auth/session`
**Problem:** NextAuth API routes were not being found, resulting in 404 errors.

**Solution:**
- Added `basePath: "/api/auth"` to NextAuth configuration
- This ensures all NextAuth routes are properly prefixed
- The API route handler at `frontend/app/api/auth/[...nextauth]/route.ts` now correctly handles all auth requests

### 3. Invalid JSON Response
**Problem:** Browser was receiving HTML instead of JSON from auth endpoints.

**Solution:**
- Fixed by resolving the 404 errors above
- Proper basePath configuration ensures correct routing
- NextAuth now returns proper JSON responses

## Configuration Changes

### frontend/lib/auth.ts
```typescript
export const authConfig: NextAuthConfig = {
  // ... providers ...
  
  cookies: {
    sessionToken: {
      name: `next-auth.session-token`,
      options: {
        httpOnly: true,
        sameSite: 'lax',
        path: '/',
        secure: process.env.NODE_ENV === 'production',
      },
    },
  },
  debug: process.env.NODE_ENV === "development",
  basePath: "/api/auth",
  trustHost: true,
}
```

## Environment Variables Required

Make sure these are set in your `.env.local` file:

```bash
# Authentication (Keycloak)
NEXTAUTH_URL=http://localhost:3000
NEXTAUTH_SECRET=your-secret-key-change-this-in-production
KEYCLOAK_ID=dotnet-template-client
KEYCLOAK_SECRET=your-keycloak-client-secret
KEYCLOAK_ISSUER=http://localhost:8080/realms/dotnet-template
```

### Generate NEXTAUTH_SECRET
```bash
openssl rand -base64 32
```

## Testing the Fix

1. **Start the development server:**
   ```bash
   cd frontend
   npm run dev
   ```

2. **Test authentication flow:**
   - Navigate to `http://localhost:3000`
   - Click "Get Started" or go to `/auth/signin`
   - Try both authentication methods:
     - Username/Password (Direct Access Grants)
     - Keycloak OAuth flow

3. **Verify session:**
   - After login, check browser DevTools > Application > Cookies
   - Should see `next-auth.session-token` cookie
   - Cookie size should be under 4096 bytes

4. **Check API calls:**
   - Open DevTools > Network tab
   - Should see successful 200 responses for:
     - `/api/auth/session`
     - `/api/auth/csrf`
   - No 404 errors

## Troubleshooting

### Still getting 404 errors?
1. Clear browser cookies and cache
2. Restart the Next.js dev server
3. Check that `NEXTAUTH_URL` matches your actual URL
4. Verify Keycloak is running on the correct port

### Session cookie still too large?
1. Check if you're storing unnecessary data in the JWT callback
2. Consider using a database session strategy for production
3. Reduce the number of roles/claims being stored

### Keycloak connection issues?
1. Verify Keycloak is running: `http://localhost:8080`
2. Check that the realm exists: `dotnet-template`
3. Verify client credentials match in Keycloak admin console
4. Ensure "Direct Access Grants" is enabled for the client

## Production Considerations

For production deployments:

1. **Use HTTPS:**
   ```bash
   NEXTAUTH_URL=https://your-domain.com
   ```

2. **Secure cookies:**
   - Cookies will automatically use `secure: true` in production
   - Ensure your domain supports HTTPS

3. **Strong secret:**
   - Generate a strong random secret for `NEXTAUTH_SECRET`
   - Never commit secrets to version control

4. **Database sessions (optional):**
   - For very large tokens, consider using database sessions
   - Requires additional setup with Prisma or another adapter

## Additional Resources

- [NextAuth.js Documentation](https://next-auth.js.org/)
- [Keycloak Documentation](https://www.keycloak.org/documentation)
- [NextAuth.js Errors](https://errors.authjs.dev)

## Made with Bob