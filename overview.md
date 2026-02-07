# JWT Bearer Token Authentication - Complete Guide

## ?? Project Structure

```
JWTAuthenticationAPI/
??? Controllers/
?   ??? AuthController.cs           # Login, Register, Token management
?   ??? ProductsController.cs       # Sample protected endpoints
??? Services/
?   ??? PasswordHasher.cs           # Password hashing
?   ??? TokenService.cs             # JWT generation & validation
?   ??? UserService.cs              # User CRUD operations
??? Data/
?   ??? AppDbContext.cs             # Database context
??? Models/
?   ??? User.cs (+ DTOs)            # Data models
??? Program.cs                      # App configuration
??? appsettings.json                # JWT settings
```

## ?? Quick Start

### 1. Create and Run Project
```powershell
# Create project
dotnet new webapi -n JWTAuthenticationAPI
cd JWTAuthenticationAPI

# Install packages
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package System.IdentityModel.Tokens.Jwt
dotnet add package Microsoft.EntityFrameworkCore.InMemory

# Run
dotnet run
```

### 2. Test with PowerShell Script
```powershell
# Save the test script as test-jwt-api.ps1
.\test-jwt-api.ps1
```

### 3. Or Use Swagger UI
Navigate to: `https://localhost:5001/swagger`

## ?? How JWT Authentication Works

### Flow Diagram
```
1. User Login
   ?
2. Server validates credentials
   ?
3. Server generates JWT Access Token + Refresh Token
   ?
4. Client stores tokens
   ?
5. Client sends Access Token in Authorization header
   ?
6. Server validates token
   ?
7. Access granted to protected resources
   ?
8. When Access Token expires ? Use Refresh Token to get new one
```

### JWT Token Structure
```
Header.Payload.Signature

Example:
eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.
eyJzdWIiOiIxIiwibmFtZSI6ImpvaG4iLCJyb2xlIjoiVXNlciJ9.
SflKxwRJSMeKKF2QT4fwpMeJf36POk6yJV_adQssw5c
```

**Parts:**
- **Header**: Algorithm & token type
- **Payload**: Claims (user data)
- **Signature**: Verifies integrity

## ?? API Endpoints

### Authentication Endpoints

| Endpoint | Method | Auth Required | Description |
|----------|--------|---------------|-------------|
| `/api/auth/register` | POST | No | Register new user |
| `/api/auth/login` | POST | No | Login & get tokens |
| `/api/auth/refresh` | POST | No | Get new access token |
| `/api/auth/logout` | POST | Yes | Revoke refresh token |
| `/api/auth/me` | GET | Yes | Get current user info |

### Product Endpoints (Examples)

| Endpoint | Method | Auth Required | Role Required | Description |
|----------|--------|---------------|---------------|-------------|
| `/api/products/public` | GET | No | None | Public data |
| `/api/products/protected` | GET | Yes | Any | Protected data |
| `/api/products/admin` | GET | Yes | Admin | Admin-only data |
| `/api/products` | POST | Yes | Any | Create product |

## ?? Testing Guide

### Test 1: Register User
```powershell
$body = @{
    username = "john"
    password = "John@123"
    email = "john@example.com"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:5001/api/auth/register" `
    -Method Post `
    -ContentType "application/json" `
    -Body $body
```

### Test 2: Login & Get Token
```powershell
$body = @{
    username = "john"
    password = "John@123"
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri "https://localhost:5001/api/auth/login" `
    -Method Post `
    -ContentType "application/json" `
    -Body $body

$token = $response.accessToken
Write-Host "Token: $token"
```

### Test 3: Access Protected Endpoint
```powershell
$headers = @{
    Authorization = "Bearer $token"
}

Invoke-RestMethod -Uri "https://localhost:5001/api/products/protected" `
    -Method Get `
    -Headers $headers
```

### Test 4: Refresh Token
```powershell
$body = @{
    refreshToken = $response.refreshToken
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:5001/api/auth/refresh" `
    -Method Post `
    -ContentType "application/json" `
    -Body $body
```

## ?? Security Features

### ? What's Implemented

1. **PBKDF2 Password Hashing**
   - 100,000 iterations
   - SHA256 algorithm
   - Random salt per password

2. **JWT Token Security**
   - HMAC-SHA256 signature
   - Configurable expiration (60 min default)
   - Claims-based authorization

3. **Refresh Token Pattern**
   - Long-lived refresh tokens (7 days)
   - Stored in database
   - Can be revoked on logout

4. **Role-Based Authorization**
   - Admin and User roles
   - Policy-based access control

5. **Token Validation**
   - Issuer validation
   - Audience validation
   - Lifetime validation
   - Signature validation

## ?? JWT vs Basic Auth

| Feature | Basic Auth | JWT |
|---------|-----------|-----|
| **Credentials Sent** | Every request | Once (login) |
| **Server State** | Stateless | Stateless |
| **Token Expiration** | No | Yes |
| **Logout** | Not possible | Yes (revoke refresh token) |
| **Scalability** | Limited | High |
| **Mobile Apps** | Difficult | Easy |
| **Microservices** | Poor fit | Excellent fit |

## ?? Configuration (appsettings.json)

```json
{
  "JwtSettings": {
    "SecretKey": "Your-256-bit-secret-key-here",
    "Issuer": "YourAppName",
    "Audience": "YourAppUsers",
    "ExpirationMinutes": 60,
    "RefreshTokenExpirationDays": 7
  }
}
```

**?? PRODUCTION WARNING:**
- Never commit secret keys to source control
- Use environment variables or Azure Key Vault
- Use strong 256-bit keys (32+ characters)

## ?? Default Credentials

```
Username: admin
Password: Admin@123
Role: Admin
```

## ?? Token Lifecycle

### Access Token
- **Lifespan**: 60 minutes (configurable)
- **Purpose**: Authorize API requests
- **Storage**: Client-side (memory/sessionStorage)
- **Sent with**: Every protected API call

### Refresh Token
- **Lifespan**: 7 days (configurable)
- **Purpose**: Get new access tokens
- **Storage**: Database + Client-side (secure storage)
- **Sent with**: Token refresh endpoint only

## ??? Best Practices

### ? DO:
- Store tokens securely (httpOnly cookies or secure storage)
- Use HTTPS in production
- Implement token rotation
- Set appropriate expiration times
- Validate all claims
- Use strong secret keys (32+ characters)
- Implement refresh token rotation
- Log authentication events

### ? DON'T:
- Store tokens in localStorage (XSS vulnerable)
- Use short secret keys
- Skip token validation
- Commit secret keys to git
- Use same secret for dev/prod
- Allow tokens to never expire

## ?? Token Refresh Flow

```
1. Access Token Expires
   ?
2. Client detects 401 error
   ?
3. Client sends Refresh Token to /api/auth/refresh
   ?
4. Server validates Refresh Token
   ?
5. Server generates new Access Token + Refresh Token
   ?
6. Old Refresh Token is invalidated
   ?
7. Client retries original request with new token
```

## ?? Production Deployment

### Environment Variables
```bash
export JwtSettings__SecretKey="production-secret-key"
export JwtSettings__Issuer="ProductionAPI"
export ConnectionStrings__DefaultConnection="Server=..."
```

### Additional Security
- Enable HTTPS only
- Implement rate limiting
- Add CORS restrictions
- Use SQL Server instead of InMemory
- Enable Application Insights
- Implement IP whitelisting
- Add 2FA for sensitive operations

## ?? Next Steps

1. ? Basic Auth - **Completed**
2. ? JWT Bearer Token - **Current**
3. ?? API Key Authentication
4. ?? OAuth 2.0
5. ?? OpenID Connect

## ?? Learning Resources

- JWT.io - Decode and verify tokens
- RFC 7519 - JWT Standard
- OWASP JWT Cheat Sheet
- Microsoft JWT Documentation