# Contributing Guide

## Code Standards

### C# Style Guide

Follow Microsoft's C# Coding Conventions:

```csharp
// Use meaningful names
public class ComplaintService
{
    // Use PascalCase for class/method names
    public async Task<Complaint> CreateComplaintAsync(CreateComplaintRequest request)
    {
        // Use var for obvious types
        var complaint = new Complaint();
        
        // Use meaningful variable names
        var createdAt = DateTime.UtcNow;
        
        return complaint;
    }
}

// Use LINQ appropriately
var activeComplaints = _context.Complaints
    .Where(c => c.Status != ComplaintStatus.Resolved)
    .OrderByDescending(c => c.SubmittedAt)
    .ToList();
```

### File Organization

```
LawEnforcementWebPortal/
├── Controllers/       # MVC Controllers + API Controllers
├── Models/           # Domain models
├── Services/         # Business logic
├── Data/             # Database context & migrations
├── Middleware/       # Custom middleware
├── ViewModels/       # View-specific models
├── Views/            # Razor templates
└── wwwroot/          # Static files
```

### Naming Conventions

| Identifier | Style | Example |
|-----------|-------|---------|
| Namespace | PascalCase | `LawEnforcementWebPortal.Services` |
| Class | PascalCase | `ComplaintService` |
| Interface | IPascalCase | `ILoggingService` |
| Method | PascalCase | `CreateComplaint()` |
| Parameter | camelCase | `complaintId` |
| Local variable | camelCase | `createDate` |
| Constant | UPPER_SNAKE_CASE | `MAX_RETRY_COUNT` |
| Property | PascalCase | `FirstName` |
| Database column | PascalCase | `ComplaintNumber` |

## Git Workflow

### Branch Naming
```
feature/feature-name
bugfix/bug-description
hotfix/critical-issue
refactor/component-name
```

### Commit Messages
```
feat: add complaint API endpoint
fix: resolve password validation regex
refactor: improve error handling middleware
docs: update deployment guide
test: add password validator tests
```

### Pull Request Process
1. Create feature branch
2. Make focused changes
3. Write/update tests
4. Update documentation
5. Submit PR with description
6. Address review comments
7. Squash commits if needed
8. Merge to main

## Testing Requirements

### Unit Tests
- Test individual methods in isolation
- Use xUnit framework
- Mock dependencies appropriately
- Aim for 70%+ code coverage

```csharp
[Fact]
public void MethodName_WhenCondition_ExpectBehavior()
{
    // Arrange
    var input = new TestData();
    
    // Act
    var result = ClassUnderTest.Method(input);
    
    // Assert
    Assert.True(result.Success);
}
```

### Integration Tests
- Test database operations
- Test API endpoints
- Test authentication flow
- Use test database

## Code Review Checklist

- [ ] Code follows style guide
- [ ] Tests added/updated
- [ ] No hardcoded values
- [ ] No security vulnerabilities
- [ ] No performance issues
- [ ] Comments added where needed
- [ ] Documentation updated
- [ ] Migrations created if DB changed

## Common Tasks

### Adding a New Feature

1. **Create Model** with validation
```csharp
public class NewFeature
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
}
```

2. **Create Service**
```csharp
public interface INewFeatureService
{
    Task<NewFeature> CreateAsync(CreateRequest request);
}

public class NewFeatureService : INewFeatureService
{
    private readonly ApplicationDbContext _context;
    private readonly ILoggingService _logger;
    
    public NewFeatureService(ApplicationDbContext context, ILoggingService logger)
    {
        _context = context;
        _logger = logger;
    }
    
    public async Task<NewFeature> CreateAsync(CreateRequest request)
    {
        _logger.LogInformation("Creating new feature");
        // Implementation
    }
}
```

3. **Register Service** in Program.cs
```csharp
builder.Services.AddScoped<INewFeatureService, NewFeatureService>();
```

4. **Create Controller**
```csharp
[ApiController]
[Route("api/[controller]")]
public class NewFeaturesController : ControllerBase
{
    private readonly INewFeatureService _service;
    
    public NewFeaturesController(INewFeatureService service)
    {
        _service = service;
    }
    
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] CreateRequest request)
    {
        // Implementation
    }
}
```

### Adding Database Migration

```bash
# Create migration
dotnet ef migrations add AddNewFeature

# Review migration file
# Update migration if needed

# Apply migration
dotnet ef database update
```

### Adding Tests

```bash
# Add test project if not exists
dotnet new xunit -n LawEnforcementWebPortal.Tests

# Add test file
dotnet add package xunit
dotnet add package xunit.runner.visualstudio

# Run tests
dotnet test
```

## Security Guidelines

1. **Never hardcode secrets**
   - Use environment variables
   - Use Azure Key Vault in production
   
2. **Validate all input**
   - Use data annotations
   - Implement custom validators
   
3. **Use parameterized queries**
   - Always use EF Core for database access
   
4. **Hash passwords**
   - Use PasswordHelper.HashPassword()
   
5. **Implement authorization**
   - Use [Authorize] attribute
   - Check user roles
   
6. **Log security events**
   - Log authentication failures
   - Log authorization denials

## Performance Guidelines

1. **Use async/await** for I/O operations
2. **Avoid N+1 queries** with Include()
3. **Use pagination** for large datasets
4. **Index frequently queried columns**
5. **Cache appropriate data**
6. **Monitor query performance**

## Documentation

### Code Comments
```csharp
// Avoid obvious comments
int count = 5; // Bad: Obviously setting count to 5

// Do explain why
int maxRetries = 5; // Retry up to 5 times to handle transient failures
```

### Method Documentation
```csharp
/// <summary>
/// Validates password strength according to security policies
/// </summary>
/// <param name="password">The password to validate</param>
/// <returns>Tuple of (IsValid, ErrorMessage)</returns>
public (bool IsValid, string ErrorMessage) ValidatePassword(string password)
{
    // Implementation
}
```

### README Updates
Update README.md when:
- Adding new features
- Changing deployment process
- Adding new dependencies
- Updating API endpoints

## Dependency Management

### Adding NuGet Packages
```bash
dotnet add package PackageName
```

### Updating Packages
```bash
dotnet list package --outdated
dotnet add package PackageName --version X.X.X
```

### Remove Unused Packages
```bash
dotnet list package --vulnerable
```

## Debugging Tips

### Enable Debug Logging
```csharp
builder.Logging.SetMinimumLevel(LogLevel.Debug);
```

### Inspect Database Queries
```csharp
dbContext.Database.EnableSensitiveDataLogging();
```

### Use Debugger
- Set breakpoints in VS Code/Visual Studio
- Use Debug Console
- Inspect variables at runtime

## Resources

- [Microsoft C# Docs](https://docs.microsoft.com/en-us/dotnet/csharp/)
- [ASP.NET Core Docs](https://docs.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [xUnit Documentation](https://xunit.net/docs/getting-started/netcore)

## Questions?

Contact the development team or create an issue in the repository.
