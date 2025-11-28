# TonySuccar Backend Assessment - Authentication & OTP System

A secure .NET 8 backend API for user authentication, OTP verification, PIN management, and user profile settings.

## Table of Contents

- [Overview](#overview)
- [Technology Stack](#technology-stack)
- [API Endpoints](#api-endpoints)
- [Complete Flow Diagrams](#complete-flow-diagrams)
- [Authentication Flow](#authentication-flow)
- [OTP Verification Flow](#otp-verification-flow)
- [PIN Management Flow](#pin-management-flow)
- [Getting Started](#getting-started)
- [API Usage Examples](#api-usage-examples)
- [Database Models](#database-models)
- [Security Features](#security-features)
- [Logging](#logging)

## Overview

This API provides a complete authentication system with the following features:

- **User Registration**: Create users with email, IC number, and mobile number validation
- **Email & Mobile Verification**: Send and verify OTPs via email and SMS (simulated)
- **PIN Management**: Create and verify secure PINs with PBKDF2-SHA256 hashing
- **User Settings**: Manage privacy policy acceptance and biometrics preferences
- **Data Normalization**: Automatic normalization of user inputs (email lowercase, IC uppercase)
- **Duplicate Prevention**: Checks for existing users by email, IC number, and mobile number

## Technology Stack

- **.NET 8**: Latest .NET framework
- **C# 12**: Modern language features
- **Entity Framework Core**: ORM for database operations
- **SQL Server**: Database backend
- **PBKDF2-SHA256**: Secure PIN hashing with 10,000 iterations
- **RESTful API**: HTTP-based endpoints

## API Endpoints

### Users Management

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/users/create` | Create a new user |
| GET | `/api/users` | Retrieve all users |
| GET | `/api/users/by-ic/{icNumber}` | Get user by IC number |
| PUT | `/api/users/update-privacy-policy` | Accept/reject privacy policy |
| PUT | `/api/users/update-biometrics` | Enable/disable biometrics |
| POST | `/api/users/create-pin` | Create/set user PIN |
| POST | `/api/users/confirm-pin` | Verify user PIN |

### OTP Management

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/otps/send` | Send OTP (Email or Mobile) |
| POST | `/api/otps/verify` | Verify OTP code |

## Complete Flow Diagrams

### User Registration & Verification Flow

```
???????????????????????????????????????????????????????????????????????
?                    REGISTRATION & VERIFICATION FLOW                 ?
???????????????????????????????????????????????????????????????????????

1. CREATE USER
   POST /api/users/create
   ?? Input: Full Name, Email, IC Number, Mobile Number
   ?? Validations:
   ?  ?? Email format validation
   ?  ?? IC number format validation (A-Z0-9-)
   ?  ?? Mobile number E.164 format (+1234567890)
   ?  ?? Duplicate email check
   ?  ?? Duplicate IC number check
   ?  ?? Duplicate mobile number check
   ?? Data Normalization:
   ?  ?? Email ? lowercase
   ?  ?? IC Number ? uppercase
   ?  ?? Mobile ? trim whitespace
   ?? Returns: UserResponseDto (201 Created)
      ?? User ID needed for next steps

2. SEND EMAIL OTP
   POST /api/otps/send
   ?? Input: UserId, OtpType = Email
   ?? Process:
   ?  ?? Verify user exists
   ?  ?? Invalidate previous Email OTPs
   ?  ?? Generate 6-digit OTP code
   ?  ?? Set 10-minute expiration
   ?  ?? Simulate email send (console log)
   ?? Returns: OtpResponseDto
      ?? OTP code logged to console for testing

3. VERIFY EMAIL OTP
   POST /api/otps/verify
   ?? Input: UserId, OtpCode, OtpType = Email
   ?? Validations:
   ?  ?? User exists
   ?  ?? Active Email OTP exists
   ?  ?? OTP not expired
   ?  ?? OTP code matches
   ?  ?? Attempt tracking (max 5)
   ?? On Success:
   ?  ?? Mark OTP as used
   ?  ?? Set IsEmailVerified = true
   ?  ?? Update user UpdatedAt timestamp
   ?? Returns: VerifyOtpResponseDto
      ?? Indicates Email verified successfully

4. SEND MOBILE OTP
   POST /api/otps/send
   ?? Input: UserId, OtpType = Mobile
   ?? Process:
   ?  ?? Verify user exists
   ?  ?? Invalidate previous Mobile OTPs
   ?  ?? Generate 6-digit OTP code
   ?  ?? Set 10-minute expiration
   ?  ?? Simulate SMS send (console log)
   ?? Returns: OtpResponseDto
      ?? OTP code logged to console for testing

5. VERIFY MOBILE OTP
   POST /api/otps/verify
   ?? Input: UserId, OtpCode, OtpType = Mobile
   ?? Validations:
   ?  ?? User exists
   ?  ?? Active Mobile OTP exists
   ?  ?? OTP not expired
   ?  ?? OTP code matches
   ?  ?? Attempt tracking (max 5)
   ?? On Success:
   ?  ?? Mark OTP as used
   ?  ?? Set IsMobileVerified = true
   ?  ?? Update user UpdatedAt timestamp
   ?? Returns: VerifyOtpResponseDto
      ?? Indicates Mobile verified successfully
```

### PIN Management Flow

```
???????????????????????????????????????????????????????????????????????
?                       PIN MANAGEMENT FLOW                           ?
???????????????????????????????????????????????????????????????????????

1. CREATE PIN
   POST /api/users/create-pin
   ?? Input: UserId, Pin (4-6 digits)
   ?? Validations:
   ?  ?? User exists
   ?  ?? PIN format (digits only)
   ?  ?? PIN length (4-6 characters)
   ?? Security:
   ?  ?? Hash PIN using PBKDF2-SHA256
   ?  ?? Generate random salt (16 bytes)
   ?  ?? 10,000 iterations
   ?  ?? Combine salt + hash
   ?  ?? Store Base64-encoded result
   ?? Process:
   ?  ?? Hash the PIN
   ?  ?? Set IsPinVerified = false
   ?  ?? Store in PinHash field
   ?? Returns: PinResponseDto
      ?? "PIN created successfully. Please verify your PIN using the confirm endpoint."

2. CONFIRM PIN (Verification)
   POST /api/users/confirm-pin
   ?? Input: UserId, Pin (4-6 digits)
   ?? Validations:
   ?  ?? User exists
   ?  ?? User has set a PIN
   ?  ?? PIN format (digits only)
   ?  ?? PIN length (4-6 characters)
   ?? Security:
   ?  ?? Extract salt from stored PinHash
   ?  ?? Hash provided PIN with same salt
   ?  ?? Constant-time comparison
   ?  ?? Prevent timing attacks
   ?? On Success:
   ?  ?? Set IsPinVerified = true
   ?  ?? Update UpdatedAt timestamp
   ?? Returns: PinResponseDto
      ?? "PIN verified successfully."
```

### Settings Management Flow

```
???????????????????????????????????????????????????????????????????????
?                   SETTINGS MANAGEMENT FLOW                          ?
???????????????????????????????????????????????????????????????????????

1. UPDATE PRIVACY POLICY
   PUT /api/users/update-privacy-policy
   ?? Input: UserId, PrivacyPolicyAccepted (true/false)
   ?? Validation:
   ?  ?? User exists
   ?? Process:
   ?  ?? Update PrivacyPolicyAccepted flag
   ?  ?? Update UpdatedAt timestamp
   ?? Returns: UpdateSettingsResponseDto
      ?? Confirmation with current settings

2. UPDATE BIOMETRICS
   PUT /api/users/update-biometrics
   ?? Input: UserId, BiometricsEnabled (true/false)
   ?? Validation:
   ?  ?? User exists
   ?? Process:
   ?  ?? Update BiometricsEnabled flag
   ?  ?? Update UpdatedAt timestamp
   ?? Returns: UpdateSettingsResponseDto
      ?? Confirmation with current settings
```

### Data Retrieval Flow

```
???????????????????????????????????????????????????????????????????????
?                    DATA RETRIEVAL FLOW                              ?
???????????????????????????????????????????????????????????????????????

1. GET ALL USERS
   GET /api/users
   ?? Query: None (retrieves all users)
   ?? Optimization:
   ?  ?? AsNoTracking for read-only access
   ?? Returns: IEnumerable<UserResponseDto>
   ?? Note: PinHash never exposed in responses

2. GET USER BY IC NUMBER
   GET /api/users/by-ic/{icNumber}
   ?? Path Parameter: icNumber (e.g., "ABC-1234")
   ?? Process:
   ?  ?? Normalize IC number (uppercase)
   ?  ?? Case-insensitive search
   ?  ?? AsNoTracking for performance
   ?? Returns: UserResponseDto or 404
   ?? Note: PinHash never exposed in responses
```

## Authentication Flow

### Step-by-Step: Complete User Onboarding

```
USER REGISTRATION SEQUENCE:

1??  Client creates user account
    POST /api/users/create
    {
      "fullName": "John Doe",
      "email": "john@example.com",
      "icNumber": "abc-1234",
      "mobileNumber": "+11234567890"
    }
    
    ? Server Response (201 Created):
    {
      "id": "550e8400-e29b-41d4-a716-446655440000",
      "fullName": "John Doe",
      "email": "john@example.com",  // normalized to lowercase
      "icNumber": "ABC-1234",        // normalized to uppercase
      "mobileNumber": "+11234567890",
      "isMobileVerified": false,
      "isEmailVerified": false,
      "privacyPolicyAccepted": false,
      "biometricsEnabled": false,
      "createdAt": "2025-11-28T10:00:00Z",
      "updatedAt": "2025-11-28T10:00:00Z"
    }

2??  User accepts privacy policy
    PUT /api/users/update-privacy-policy
    {
      "userId": "550e8400-e29b-41d4-a716-446655440000",
      "privacyPolicyAccepted": true
    }

3??  Send email OTP
    POST /api/otps/send
    {
      "userId": "550e8400-e29b-41d4-a716-446655440000",
      "otpType": 0  // Email
    }
    
    [CONSOLE OUTPUT]
    [SIMULATED EMAIL] Sending OTP to john@example.com
    [SIMULATED EMAIL] OTP Code: 123456

4??  Verify email OTP
    POST /api/otps/verify
    {
      "userId": "550e8400-e29b-41d4-a716-446655440000",
      "code": "123456",
      "otpType": 0  // Email
    }

5??  Send mobile OTP
    POST /api/otps/send
    {
      "userId": "550e8400-e29b-41d4-a716-446655440000",
      "otpType": 1  // Mobile
    }

6??  Verify mobile OTP
    POST /api/otps/verify
    {
      "userId": "550e8400-e29b-41d4-a716-446655440000",
      "code": "654321",
      "otpType": 1  // Mobile
    }

7??  Create PIN
    POST /api/users/create-pin
    {
      "userId": "550e8400-e29b-41d4-a716-446655440000",
      "pin": "1234"
    }

8??  Confirm PIN
    POST /api/users/confirm-pin
    {
      "userId": "550e8400-e29b-41d4-a716-446655440000",
      "pin": "1234"
    }

9??  Enable biometrics
    PUT /api/users/update-biometrics
    {
      "userId": "550e8400-e29b-41d4-a716-446655440000",
      "biometricsEnabled": true
    }

? USER IS NOW FULLY SET UP!
   - Email verified: true
   - Mobile verified: true
   - PIN verified: true
   - Privacy policy: accepted
   - Biometrics: enabled
```

## OTP Verification Flow

### OTP Type-Specific Handling

```
KEY FEATURE: SEPARATE OTP MANAGEMENT PER TYPE

When user requests a new OTP of a specific type:
?? ALL previous OTPs of that type are marked as USED (IsUsed = true)
?? Different types can coexist:
?  ?? Email OTP #1 (active)
?  ?? Mobile OTP #1 (active)
?  ?? User can verify either one independently
?? Once new OTP is sent, old one of same type becomes invalid

Example Timeline:
?????????????????
T1: Send Email OTP ? Email OTP #1 (active)
T2: Verify Email OTP ? Email OTP #1 (used) ? IsEmailVerified = true
T3: Send Mobile OTP ? Mobile OTP #1 (active)
T4: Verify Mobile OTP ? Mobile OTP #1 (used) ? IsMobileVerified = true
T5: Send Email OTP ? Email OTP #2 (active), Email OTP #1 marked used
T6: Verify with Email OTP #1 ? FAILS! (already used)
T7: Verify with Email OTP #2 ? SUCCESS! ? IsEmailVerified = true
```

## PIN Management Flow

### Separate Create & Confirm

```
TWO-STEP PIN PROCESS:

Step 1: CREATE PIN
?? User provides PIN (4-6 digits)
?? PIN is hashed with:
?  ?? Random salt (16 bytes)
?  ?? PBKDF2-SHA256 algorithm
?  ?? 10,000 iterations
?  ?? Base64 encoding for storage
?? IsPinVerified is set to FALSE
?? User receives confirmation message

Step 2: CONFIRM PIN (separate request)
?? User provides PIN to verify
?? System extracts salt from stored hash
?? Hashes provided PIN with same salt
?? Performs constant-time comparison
?? On match:
?  ?? IsPinVerified = TRUE
?  ?? PIN is verified
?? Max 5 failed attempts locks OTP

SECURITY BENEFITS:
? PIN never sent with confirmation flag
? Constant-time comparison prevents timing attacks
? PBKDF2 with 10,000 iterations resists brute force
? Random salt per PIN prevents rainbow tables
```

## Getting Started

### Prerequisites

- .NET 8 SDK
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository**
```bash
git clone <repository-url>
cd TonySuccarBackendAssessment
```

2. **Configure database connection**
```json
// appsettings.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TonySuccarDb;Trusted_Connection=true;"
  }
}
```

3. **Apply database migrations**
```bash
dotnet ef database update
```

4. **Run the application**
```bash
dotnet run
```

5. **Access Swagger documentation**
```
https://localhost:5001/swagger/ui
```

## API Usage Examples

### Complete Registration Example

```bash
# 1. Create User
curl -X POST https://localhost:5001/api/users/create \
  -H "Content-Type: application/json" \
  -d '{
    "fullName": "John Doe",
    "email": "john@example.com",
    "icNumber": "abc-1234",
    "mobileNumber": "+11234567890"
  }'

# Save the returned userId

# 2. Send Email OTP
curl -X POST https://localhost:5001/api/otps/send \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "550e8400-e29b-41d4-a716-446655440000",
    "otpType": 0
  }'

# Check console for OTP code (e.g., 123456)

# 3. Verify Email OTP
curl -X POST https://localhost:5001/api/otps/verify \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "550e8400-e29b-41d4-a716-446655440000",
    "code": "123456",
    "otpType": 0
  }'

# 4. Create PIN
curl -X POST https://localhost:5001/api/users/create-pin \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "550e8400-e29b-41d4-a716-446655440000",
    "pin": "1234"
  }'

# 5. Confirm PIN
curl -X POST https://localhost:5001/api/users/confirm-pin \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "550e8400-e29b-41d4-a716-446655440000",
    "pin": "1234"
  }'

# 6. Get User by IC Number
curl -X GET https://localhost:5001/api/users/by-ic/ABC-1234 \
  -H "Content-Type: application/json"
```

## Database Models

### User Model

```csharp
public class User
{
    public Guid Id { get; set; }
    public string ICNumber { get; set; }              // Unique, uppercase
    public string FullName { get; set; }
    public string Email { get; set; }                 // Unique, lowercase
    public string MobileNumber { get; set; }          // Unique, E.164 format
    public bool IsMobileVerified { get; set; }
    public bool IsEmailVerified { get; set; }
    public bool PrivacyPolicyAccepted { get; set; }
    public string? PinHash { get; set; }              // PBKDF2-SHA256
    public bool IsPinVerified { get; set; }
    public bool BiometricsEnabled { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public byte[]? RowVersion { get; set; }           // Concurrency token
    public ICollection<Otp> Otps { get; set; }
}
```

### OTP Model

```csharp
public class Otp
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Code { get; set; }                  // 6-digit OTP
    public OtpType Type { get; set; }                 // Email or Mobile
    public DateTime ExpiresAt { get; set; }           // 10 minutes from creation
    public bool IsUsed { get; set; }
    public int Attempts { get; set; }                 // Max 5 failed attempts
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public byte[]? RowVersion { get; set; }           // Concurrency token
    public User? User { get; set; }
}
```

## Security Features

### Data Validation

? **Email Validation**
- Format validation (RFC 5322 compliant)
- Normalized to lowercase
- Unique constraint in database

? **IC Number Validation**
- Regex pattern: `^[A-Z0-9\-]{4,30}$`
- Normalized to uppercase
- Unique constraint in database

? **Mobile Number Validation**
- E.164 format: `^\+\d{7,15}$` (e.g., +1234567890)
- International format required
- Unique constraint in database

? **PIN Validation**
- 4-6 digits only
- Numeric format validated
- No special characters allowed

### Password & PIN Security

? **PBKDF2-SHA256 Hashing**
- Algorithm: RFC 2898 PBKDF2
- Hash Function: SHA256
- Iterations: 10,000
- Salt: 16 bytes (random per PIN)
- Hash Output: 32 bytes
- Encoding: Base64 (stored in database)

? **Constant-Time Comparison**
- Prevents timing attacks
- Equal length check before comparison
- XOR-based byte-by-byte comparison

### OTP Security

? **OTP Generation**
- 6-digit random code (100,000 - 999,999)
- Cryptographically secure random number generator
- Unique per request

? **OTP Expiration**
- 10-minute validity window
- Automatic expiration check on verification
- Expired OTPs marked as used

? **OTP Attempt Limitation**
- Maximum 5 failed attempts
- OTP locked after 5 failures
- Attempt counter incremented per failure

? **OTP Type Management**
- Separate OTP tracking per type (Email/Mobile)
- New OTP of same type invalidates previous ones
- Independent verification for each type

### Data Protection

? **Duplicate Prevention**
- Email uniqueness enforced
- IC number uniqueness enforced
- Mobile number uniqueness enforced
- Normalized before checking

? **Data Normalization**
- Email: Lowercase for consistent lookups
- IC Number: Uppercase per standard format
- Mobile: Trimmed of whitespace

? **Concurrency Control**
- Timestamp columns (RowVersion)
- Optimistic concurrency control
- Prevents lost updates

? **Response Security**
- PinHash never exposed in API responses
- Only verified status (IsPinVerified) is returned
- DTOs map sensitive data appropriately

## HTTP Status Codes

| Code | Meaning | Example |
|------|---------|---------|
| 200 | OK | Successful GET, PUT, POST responses |
| 201 | Created | User successfully created |
| 400 | Bad Request | Invalid input validation failed |
| 401 | Unauthorized | Invalid PIN verification |
| 404 | Not Found | User/OTP not found |
| 409 | Conflict | Duplicate email/IC/mobile |
| 500 | Server Error | Internal server error |

## Error Handling

### Example Error Responses

```json
// Duplicate User
{
  "message": "Account already exists",
  "detail": "A user with this email already exists.",
  "field": "email"
}

// Invalid OTP
{
  "isValid": false,
  "message": "Invalid OTP code. Attempts: 1/5",
  "verificationType": null
}

// Expired OTP
{
  "isValid": false,
  "message": "OTP has expired.",
  "verificationType": null
}

// User Not Found
{
  "message": "User with ID abc-123 not found."
}
```

## Performance Considerations

- **Read-only queries** use `AsNoTracking()` for optimal performance
- **Duplicate checks** use indexed columns (Email, ICNumber)
- **OTP queries** efficiently filter by UserId and Type
- **No N+1 problems**: Explicit query design
- **Concurrency tokens**: Prevent race conditions

## Future Enhancements

- [ ] Real email sending integration (SendGrid, AWS SES)
- [ ] Real SMS sending integration (Twilio, AWS SNS)
- [ ] JWT token generation upon verification
- [ ] Refresh token mechanism
- [ ] Rate limiting per user/IP
- [ ] Audit logging for all operations
- [ ] Two-factor authentication (2FA)
- [ ] Password reset flow
- [ ] Social login integration

## Logging

### Overview

The API includes comprehensive request/response logging to track all incoming requests, responses, and timing information. Logs are written to the console and debug output.

### What Gets Logged

#### Request Logging
- **HTTP Method**: GET, POST, PUT, DELETE, etc.
- **URL Path & Query String**: Full request path and parameters
- **Host**: Server host information
- **Content-Type**: Request content type
- **User-Agent**: Client information
- **Headers**: All non-sensitive request headers
- **Body**: Request body (for JSON, form data, and text content types)
- **Request ID**: Unique identifier for tracing

#### Response Logging
- **Status Code**: HTTP response code (200, 201, 400, 404, 500, etc.)
- **Status Description**: Human-readable status
- **Content-Type**: Response content type
- **Content-Length**: Size of response body
- **Headers**: All non-sensitive response headers
- **Body**: Response body content
- **Duration**: Total request processing time in milliseconds
- **Response ID**: Matches request ID for correlation

### Log Output Example

```
??????????????????????????????????????????????????????????????????????????????????
? [REQUEST ID: 0HN1KLM3P4Q5R6S7T8U9V0W1X2Y3Z4A5B6]
? POST /api/users/create
? Host: localhost:5001
? Content-Type: application/json
? User-Agent: PostmanRuntime/7.32.3
? Headers:
?   Accept: */*
?   Content-Length: 128
?   Accept-Encoding: gzip, deflate
? Body: {"fullName":"John Doe","email":"john@example.com","icNumber":"ABC-1234","mobileNumber":"+11234567890"}
??????????????????????????????????????????????????????????????????????????????????

??????????????????????????????????????????????????????????????????????????????????
? [RESPONSE ID: 0HN1KLM3P4Q5R6S7T8U9V0W1X2Y3Z4A5B6] [245ms]
? Status: 201 Created
? Content-Type: application/json; charset=utf-8
? Content-Length: 456
? Headers:
?   Date: Wed, 28 Nov 2025 10:30:45 GMT
?   Server: Kestrel
?   Cache-Control: no-cache, no-store, must-revalidate
? Body: {"id":"550e8400-e29b-41d4-a716-446655440000","fullName":"John Doe","email":"john@example.com",...}
??????????????????????????????????????????????????????????????????????????????????
```

### Security Considerations

The logging system automatically excludes sensitive information:

#### Excluded Headers
- `Authorization`
- `Authentication`
- `Cookie`
- `X-API-Key`
- `X-Auth-Token`
- `Password`
- `Secret`

#### Logged Request Bodies
- `application/json`
- `application/x-www-form-urlencoded`
- `text/plain`
- `text/html`

#### Skipped Endpoints
- `/health` - Health check endpoints are not logged

### Log Levels

| Level | When Used | Example |
|-------|-----------|---------|
| Information | Normal requests with 2xx/3xx status | GET /api/users ? 200 OK |
| Warning | Client errors with 4xx status | POST /api/users ? 409 Conflict |
| Error | Server errors with 5xx status | GET /api/users/bad ? 500 Error |

### Configuring Logging

#### In appsettings.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore.Database.Command": "Warning",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  }
}
```

#### Log Level Options

- **Debug**: Most detailed, includes all diagnostic information
- **Information**: General informational messages, including HTTP requests
- **Warning**: Warning messages, including 4xx responses
- **Error**: Error messages, including 5xx responses
- **Critical**: Critical errors only
- **None**: No logging

### Performance Impact

- **Minimal overhead**: Logging is performed asynchronously
- **Body logging**: Only enabled for loggable content types
- **Large response handling**: Bodies over 2000 characters are truncated in logs
- **Stream buffering**: Response body is captured without affecting client delivery

### Middleware Implementation

The logging middleware is implemented in `Middleware/RequestLoggingMiddleware.cs` and provides:

- **Request capturing**: Buffers request body for logging while allowing it to be read by downstream handlers
- **Response capturing**: Captures response body using a memory stream wrapper
- **Timing measurement**: Uses Stopwatch to measure request duration
- **Error handling**: Catches and logs exceptions with full context
- **Exception propagation**: Re-throws exceptions after logging

### Accessing Logs

#### Console Output
Logs are written to console in development environment:
```bash
dotnet run
# Logs appear in console output
```

#### Debug Output
In Visual Studio, logs appear in the Debug Output window (Ctrl+Alt+O)

#### Custom Log Sinks (Future Enhancement)
You can extend logging to write to files, databases, or logging services like:
- Serilog (structured logging)
- Application Insights
- ELK Stack (Elasticsearch, Logstash, Kibana)
- Splunk
- Datadog

### Example: Adding File Logging

To add file logging, you can extend the `LoggingExtensions` class:

```csharp
services.AddLogging(configure =>
{
    configure.AddConsole();
    configure.AddDebug();
    configure.AddFile("logs/api-{Date}.log");
});
```

### Troubleshooting Logs

#### No logs appearing?
1. Check log level in appsettings.json is set to Information or lower
2. Ensure logging provider is registered in Program.cs
3. Check console or debug window for output

#### Too many logs?
1. Increase log level to Warning or Error
2. Suppress noisy namespaces in logging configuration
3. Disable logging for specific content types

#### Sensitive data in logs?
1. Check IsSensitiveHeader() method to add more headers
2. Review IsLoggableContentType() to exclude content types
3. Consider implementing log filtering middleware
