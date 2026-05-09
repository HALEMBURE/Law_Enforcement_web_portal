# Law Enforcement Web Portal

A comprehensive ASP.NET Core MVC application designed for managing citizen complaints and FIR (First Information Report) submissions with admin oversight capabilities.

## Features

### Citizen Features
- ✅ Secure registration and authentication
- ✅ FIR complaint submission with detailed information
- ✅ Real-time complaint status tracking
- ✅ View admin remarks and updates
- ✅ Complaint history access

### Admin Features
- ✅ Centralized complaint dashboard
- ✅ View all citizen complaints
- ✅ Update complaint status
- ✅ Add remarks and notes
- ✅ Export complaint data

### Security Features
- 🔒 Password hashing with SHA-256
- 🔒 Role-based access control (RBAC)
- 🔒 Cookie-based authentication
- 🔒 Input validation and sanitization
- 🔒 HTTPS enforcement
- 🔒 Security headers (CSP, X-Frame-Options, etc.)
- 🔒 SQL injection prevention (EF Core)

## Tech Stack

- **Framework**: ASP.NET Core MVC (.NET 8)
- **Language**: C#
- **Database**: SQLite with Entity Framework Core
- **Frontend**: Bootstrap 5, JavaScript
- **Authentication**: Cookie-based with Claims
- **Logging**: Built-in ILogger with structured logging
- **Testing**: xUnit framework

## Architecture

```
LawEnforcementWebPortal/
├── Controllers/
│   ├── AccountController.cs      # User authentication
│   ├── AdminController.cs        # Admin operations
│   ├── ComplaintController.cs    # Complaint management
│   ├── ComplaintsApiController.cs # REST API
│   └── CitizensApiController.cs  # REST API
├── Models/
│   ├── Admin.cs                  # Admin model with validation
│   ├── Citizen.cs                # Citizen model with validation
│   ├── Complaint.cs              # Complaint model with validation
│   ├── ComplaintStatus.cs        # Status enum
│   └── PasswordHelper.cs         # Password utilities
├── Data/
│   ├── ApplicationDbContext.cs   # Database context
│   └── Migrations/               # EF Core migrations
├── Services/
│   ├── LoggingService.cs         # Logging interface
│   └── PasswordValidator.cs      # Password validation
├── Middleware/
│   ├── ExceptionHandlingMiddleware.cs
│   └── SecurityHeadersMiddleware.cs
├── Views/                        # Razor templates
└── wwwroot/                      # Static files
```

## Installation & Setup

### Prerequisites
- .NET 8 SDK
- Visual Studio 2022 or VS Code

### Local Development

1. **Clone/Extract Project**
```bash
cd college_project/LawEnforcementWebPortal
```

2. **Install Dependencies**
```bash
dotnet restore
```

3. **Configure Database**
The project uses SQLite by default. No configuration is needed as it will automatically create `lawportal.db` in the project root.

4. **Apply Migrations**
```bash
dotnet ef database update
```

5. **Run Application**
```bash
dotnet run
```

6. **Access Application**
- URL: https://localhost:7001
- Default Admin: admin@lawportal.com / Admin@123

## API Documentation

### Complaints API

#### Get Complaint Details
```http
GET /api/complaints/{id}
Authorization: Bearer {token}
```

#### List Complaints (Paginated)
```http
GET /api/complaints?page=1&pageSize=10
Authorization: Bearer {token}
```

#### Update Status (Admin Only)
```http
PUT /api/complaints/{id}/status
Authorization: Bearer {token}
Content-Type: application/json

{
  "status": "InProgress"
}
```

#### Add Admin Remarks (Admin Only)
```http
POST /api/complaints/{id}/remarks
Authorization: Bearer {token}
Content-Type: application/json

{
  "remarks": "Investigation in progress"
}
```

### Citizens API

#### Get Citizen Profile
```http
GET /api/citizens/{id}
Authorization: Bearer {token}
```

#### Get Citizen Complaints
```http
GET /api/citizens/{id}/complaints?page=1&pageSize=10
Authorization: Bearer {token}
```

## Database Schema

### Citizens Table
- Id (PK)
- FullName (Required, 2-100 chars)
- Email (Required, Unique)
- PhoneNumber (Required, 10-15 chars)
- PasswordHash (Required)

### Admins Table
- Id (PK)
- Name (Required, 2-100 chars)
- Email (Required, Unique)
- PasswordHash (Required)

### Complaints Table
- Id (PK)
- ComplaintNumber (Required, Unique)
- Subject (Required, 5-150 chars)
- Description (Required, 20-1000 chars)
- IncidentLocation (Required, 5-200 chars)
- IncidentDate (Required)
- SubmittedAt (Required)
- Status (Submitted, UnderReview, InProgress, Resolved, Rejected)
- AdminRemarks (Optional, 0-500 chars)
- CitizenId (FK)

## Password Requirements

Passwords must meet these criteria:
- Minimum 8 characters
- At least one uppercase letter (A-Z)
- At least one lowercase letter (a-z)
- At least one digit (0-9)
- At least one special character (!@#$%^&*()_+-=[]{}:',.<>?/\|`~)

## Testing

Run unit and integration tests:
```bash
dotnet test LawEnforcementWebPortal.Tests/
```

Test files include:
- `PasswordHelperTests.cs` - Password hashing verification
- `PasswordValidatorTests.cs` - Password strength validation

## Deployment

### Docker Deployment
```bash
docker-compose up -d
```

### Cloud Deployment
See [DEPLOYMENT.md](../DEPLOYMENT.md) for:
- Azure App Service
- AWS Elastic Beanstalk
- Kubernetes
- Docker deployment options

## Security Best Practices

1. **Production Database**: Use strong SA password
2. **Environment Variables**: Store sensitive data in env vars
3. **HTTPS**: Always use HTTPS in production
4. **Backups**: Regular database backups
5. **Logging**: Monitor application logs
6. **Updates**: Keep dependencies updated

## Logging

Logs are configured in `Program.cs`:
- Console output
- Debug output
- Event Source

Access logs during runtime and debug issues.

## Error Handling

Custom exception middleware handles:
- ArgumentException (400 Bad Request)
- KeyNotFoundException (404 Not Found)
- UnauthorizedAccessException (401 Unauthorized)
- General exceptions (500 Internal Server Error)

## Performance Features

- Responsive Bootstrap 5 UI
- Pagination for large datasets
- Proper database indexing
- Connection pooling
- Optimized queries with Include()

## Browser Support

- Chrome (latest)
- Firefox (latest)
- Edge (latest)
- Safari (latest)

## Project Structure

```
college_project/
├── LawEnforcementWebPortal/           # Main application
├── LawEnforcementWebPortal.Tests/     # Unit tests
├── Dockerfile                         # Docker build configuration
├── docker-compose.yml                 # Docker Compose setup
├── DEPLOYMENT.md                      # Deployment guide
└── college_project.sln                # Solution file
```

## Common Issues & Solutions

### Database Connection Error
- Verify connection string in appsettings.json
- Ensure SQL Server is running
- Check database name

### Migration Error
- Run: `dotnet ef database update --verbose`
- Check pending migrations: `dotnet ef migrations list`

### Authentication Issues
- Clear browser cookies
- Verify admin credentials
- Check browser console for errors

## Future Enhancements

- [ ] Email notifications
- [ ] SMS updates
- [ ] Advanced reporting
- [ ] Case assignment
- [ ] Multi-language support
- [ ] Mobile app
- [ ] Integration with external APIs

## Contributing

1. Create feature branch
2. Make changes
3. Run tests
4. Submit pull request

## License

This project is for educational purposes.

## Support

For questions or issues, contact the development team.

## Changelog

### Version 2.0 (Latest)
- Added EF Core migrations
- Comprehensive data validation
- Error handling & logging
- REST API endpoints
- Advanced security features
- Unit & integration tests
- Enhanced UI/UX
- Docker deployment support

### Version 1.0
- Initial project setup
- Core functionality
- Basic UI

## Technical Notes

- **ORM**: Entity Framework Core 8.0
- **Authentication Scheme**: Cookie-based
- **Password Hashing**: SHA-256
- **Default Timeout**: 2 hours
- **Session Policy**: Sliding expiration

## Environment Variables

```
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=https://+:443;http://+:80
ConnectionStrings__DefaultConnection=<connection-string>
```
