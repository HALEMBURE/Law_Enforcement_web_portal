# Architecture Overview

## System Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                     Client Layer (Browser)                   │
│                    HTML/CSS/JavaScript                        │
└──────────────────────┬──────────────────────────────────────┘
                       │
┌──────────────────────┴──────────────────────────────────────┐
│                  Presentation Layer (ASP.NET Core)           │
│  ┌───────────────────────────────────────────────────────┐  │
│  │              Middleware Pipeline                       │  │
│  │  - ExceptionHandlingMiddleware                         │  │
│  │  - SecurityHeadersMiddleware                           │  │
│  │  - Authentication/Authorization                        │  │
│  └───────────────────────────────────────────────────────┘  │
│  ┌───────────────────────────────────────────────────────┐  │
│  │              Controllers                               │  │
│  │  - HomeController (MVC)                                │  │
│  │  - AccountController (Authentication)                  │  │
│  │  - ComplaintController (MVC)                           │  │
│  │  - AdminController (MVC)                               │  │
│  │  - ComplaintsApiController (REST API)                  │  │
│  │  - CitizensApiController (REST API)                    │  │
│  └───────────────────────────────────────────────────────┘  │
│  ┌───────────────────────────────────────────────────────┐  │
│  │              Views (Razor Templates)                   │  │
│  │  - Layout, Login, Register, Complaint Forms, etc.      │  │
│  └───────────────────────────────────────────────────────┘  │
└──────────────────────┬──────────────────────────────────────┘
                       │
┌──────────────────────┴──────────────────────────────────────┐
│                  Business Logic Layer                        │
│  ┌───────────────────────────────────────────────────────┐  │
│  │              Services                                  │  │
│  │  - ILoggingService                                     │  │
│  │  - IPasswordValidator                                  │  │
│  │  - Custom Business Services                            │  │
│  └───────────────────────────────────────────────────────┘  │
└──────────────────────┬──────────────────────────────────────┘
                       │
┌──────────────────────┴──────────────────────────────────────┐
│                   Data Access Layer                          │
│  ┌───────────────────────────────────────────────────────┐  │
│  │         Entity Framework Core (EF Core)                │  │
│  │  - DbContext: ApplicationDbContext                      │  │
│  │  - DbSets: Citizens, Admins, Complaints                │  │
│  └───────────────────────────────────────────────────────┘  │
│  ┌───────────────────────────────────────────────────────┐  │
│  │              Migrations                                │  │
│  │  - Database schema versioning                          │  │
│  │  - Automated schema updates                            │  │
│  └───────────────────────────────────────────────────────┘  │
└──────────────────────┬──────────────────────────────────────┘
                       │
┌──────────────────────┴──────────────────────────────────────┐
│                   Database Layer                            │
│           SQL Server 2022 / LocalDB                         │
│  ┌───────────────────────────────────────────────────────┐  │
│  │  Tables: Citizens, Admins, Complaints                 │  │
│  │  Indexes, Constraints, Foreign Keys                    │  │
│  └───────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────┘
```

## Request Flow

### Authentication Flow
```
User Login Request
        ↓
AccountController.Login()
        ↓
Validate Credentials
        ↓
Generate Authentication Cookie
        ↓
Create Claims (User ID, Email, Role)
        ↓
Set Cookie in Response
        ↓
Redirect to Dashboard
```

### Complaint Submission Flow
```
Citizen Creates Complaint
        ↓
ComplaintController.Create()
        ↓
Validate Model Data
        ↓
Generate Complaint Number
        ↓
Save to Database via EF Core
        ↓
Create Migration if Schema Changed
        ↓
Return Confirmation
        ↓
Citizen receives Complaint Number
```

### Admin Update Flow
```
Admin Updates Complaint
        ↓
AdminController.Edit()
        ↓
Verify Admin Authorization
        ↓
Update Status & Remarks
        ↓
Save to Database
        ↓
Log Activity
        ↓
Return Success/Error
```

## Middleware Pipeline

```
Request
  ↓
ExceptionHandlingMiddleware (try-catch wrapper)
  ↓
SecurityHeadersMiddleware (add security headers)
  ↓
HTTPS Redirection
  ↓
Static Files Middleware
  ↓
CORS Middleware
  ↓
Routing
  ↓
Authentication Middleware
  ↓
Authorization Middleware
  ↓
Endpoint (Controller Action)
  ↓
View Engine / JSON Response
  ↓
Response through Middleware (reverse order)
```

## Authentication & Authorization

### Authentication Types
1. **Cookie-Based Authentication**
   - Stateless but session-like behavior
   - Claims-based identity
   - 2-hour timeout

### Authorization Policies
```
CitizenOnly
├── Requires: ClaimTypes.Role == "Citizen"
└── Used for: Complaint submission, tracking

AdminOnly
├── Requires: ClaimTypes.Role == "Admin"
└── Used for: Admin dashboard, status updates
```

### Claims Structure
```json
{
  "NameIdentifier": "user_id",
  "Name": "user_email",
  "Role": "Citizen/Admin",
  "Email": "user@example.com"
}
```

## Data Models & Relationships

```
Citizen (1) ──── (Many) Complaint
  │                        │
  ├─ Id                    ├─ Id
  ├─ FullName              ├─ ComplaintNumber
  ├─ Email                 ├─ Subject
  ├─ PhoneNumber           ├─ Description
  ├─ PasswordHash          ├─ IncidentLocation
  └─ Complaints[]          ├─ IncidentDate
                           ├─ SubmittedAt
                           ├─ Status (Enum)
                           ├─ AdminRemarks
                           └─ CitizenId (FK)

Admin
  ├─ Id
  ├─ Name
  ├─ Email
  └─ PasswordHash

ComplaintStatus (Enum)
  ├─ Submitted (1)
  ├─ UnderReview (2)
  ├─ InProgress (3)
  ├─ Resolved (4)
  └─ Rejected (5)
```

## Error Handling Strategy

```
HTTP Request
    ↓
Try-Catch Block (ExceptionHandlingMiddleware)
    ↓
Exception Occurs
    ├─ ArgumentException → 400 Bad Request
    ├─ KeyNotFoundException → 404 Not Found
    ├─ UnauthorizedAccessException → 401 Unauthorized
    └─ General Exception → 500 Internal Server Error
    ↓
Log Error Details
    ↓
Return JSON Error Response
    ↓
Client receives standardized error
```

## Validation Flow

```
User Input
    ↓
Model Binding (ASP.NET Core)
    ↓
Data Annotations Validation
    ├─ Required
    ├─ StringLength
    ├─ EmailAddress
    ├─ RegularExpression
    ├─ Range
    └─ Custom Validators
    ↓
ModelState.IsValid?
    ├─ Yes → Process Request
    └─ No → Return Validation Errors
    ↓
Business Logic Validation
    ├─ Duplicate Check
    ├─ Business Rules
    └─ State Validation
    ↓
Database Constraints
    ├─ Unique Indexes
    ├─ Foreign Keys
    └─ Not Null Constraints
```

## Deployment Architecture

### Local Development
```
Visual Studio / VS Code
        ↓
dotnet run
        ↓
Kestrel Server (localhost:7001)
        ↓
LocalDB Instance
```

### Docker Deployment
```
docker-compose up
    ↓
    ├─ SQL Server Container
    │   └─ Port 1433
    │
    └─ Web App Container
        ├─ Port 80 (HTTP)
        ├─ Port 443 (HTTPS)
        └─ Connected via Bridge Network
```

### Cloud Deployment (Example: Azure)
```
Azure App Service
    ├─ Multiple Instances
    ├─ Auto Scaling
    └─ Load Balancer
        ↓
    Azure SQL Database
        ├─ Automated Backups
        ├─ High Availability
        └─ Geo-Redundant Storage
```

## Security Layers

```
Input Security
├─ Model Validation
├─ Data Annotations
└─ Regex Patterns

Transport Security
├─ HTTPS/TLS
└─ Security Headers

Authentication Security
├─ Password Hashing (SHA-256)
├─ Cookie Secure Flag
└─ HttpOnly Flag

Authorization Security
├─ Role-Based Access Control
├─ Policy-Based Authorization
└─ Claim Validation

Database Security
├─ Parameterized Queries (EF Core)
├─ Connection String Encryption
└─ Least Privilege Access

Application Security
├─ Exception Handling
├─ Error Logging
└─ Audit Trails
```

## Performance Considerations

### Database Optimization
- Indexed columns: Email, ComplaintNumber
- Foreign key relationships
- Query optimization with Include()
- Connection pooling

### Caching Strategy
- Session caching for user claims
- Could implement distributed cache
- Static file caching headers

### Scalability
- Stateless design (easy horizontal scaling)
- Connection pool management
- Async/await throughout
- Pagination for large datasets

## Testing Architecture

```
Unit Tests
├─ PasswordHelperTests
├─ PasswordValidatorTests
└─ Service Tests

Integration Tests
├─ API Endpoint Tests
├─ Database Tests
└─ Authentication Tests

Test Runners
└─ xUnit
```

## Monitoring & Logging

```
Application Events
    ↓
ILogger Interface
    ↓
Providers
├─ Console
├─ Debug
├─ Event Source
└─ File (Serilog optional)
    ↓
Formatted Output
```

## API Gateway Pattern (Future)

```
Client
  ↓
API Gateway
  ├─ Authentication
  ├─ Rate Limiting
  ├─ Request Validation
  └─ Response Caching
  ↓
Backend Services
├─ Complaint Service
├─ User Service
└─ Admin Service
```

## Technology Stack Rationale

| Component | Choice | Why |
|-----------|--------|-----|
| Framework | ASP.NET Core 8 | Modern, performant, unified platform |
| Database | SQL Server | Enterprise-grade, reliable, .NET integration |
| ORM | EF Core | LINQ, migrations, lazy loading |
| Frontend | Bootstrap 5 | Responsive, professional, well-tested |
| Auth | Cookie-based | Simple, suitable for monolithic app |
| Testing | xUnit | Modern, well-integrated with .NET |
| Logging | ILogger | Built-in, extensible, standard |

## Future Enhancements

1. **Microservices Architecture**
   - Separate services for complaints, users, admin
   - API Gateway for routing

2. **Real-time Updates**
   - SignalR for live notifications
   - WebSocket connections

3. **Advanced Security**
   - OAuth/OpenID Connect
   - Multi-factor authentication
   - Role-based dynamic policies

4. **Performance**
   - Redis caching
   - Message queues (RabbitMQ/Azure Service Bus)
   - Read replicas for database

5. **Observability**
   - Application Insights
   - Distributed tracing
   - Health checks
