using LawEnforcementWebPortal.Data;
using LawEnforcementWebPortal.Models;
using LawEnforcementWebPortal.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace LawEnforcementWebPortal.Tests.Infrastructure;

public class TestApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureServices(services =>
        {
            var dbContextDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
            if (dbContextDescriptor is not null)
            {
                services.Remove(dbContextDescriptor);
            }

            var contextDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(ApplicationDbContext));
            if (contextDescriptor is not null)
            {
                services.Remove(contextDescriptor);
            }

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                options.DefaultChallengeScheme = TestAuthHandler.SchemeName;
                options.DefaultScheme = TestAuthHandler.SchemeName;
            }).AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                TestAuthHandler.SchemeName,
                _ => { });

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(_connection));
        });
    }

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();

        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.EnsureCreatedAsync();
        await SeedAsync(dbContext);
    }

    public new async Task DisposeAsync()
    {
        await _connection.DisposeAsync();
    }

    public async Task ExecuteDbContextAsync(Func<ApplicationDbContext, Task> action)
    {
        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await action(dbContext);
    }

    public async Task<T> ExecuteDbContextAsync<T>(Func<ApplicationDbContext, Task<T>> action)
    {
        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        return await action(dbContext);
    }

    private static async Task SeedAsync(ApplicationDbContext dbContext)
    {
        dbContext.Complaints.RemoveRange(dbContext.Complaints);
        dbContext.Citizens.RemoveRange(dbContext.Citizens);
        dbContext.Admins.RemoveRange(dbContext.Admins);
        await dbContext.SaveChangesAsync();

        var passwordService = new PasswordService();

        var citizenOne = new Citizen
        {
            Id = 101,
            FullName = "Citizen One",
            Email = "citizen1@example.com",
            PhoneNumber = "1234567890",
            PasswordHash = passwordService.HashPassword("CitizenOne123!")
        };

        var citizenTwo = new Citizen
        {
            Id = 202,
            FullName = "Citizen Two",
            Email = "citizen2@example.com",
            PhoneNumber = "0987654321",
            PasswordHash = passwordService.HashPassword("CitizenTwo123!")
        };

        var admin = new Admin
        {
            Id = 301,
            Name = "Admin User",
            Email = "admin@example.com",
            PasswordHash = passwordService.HashPassword("AdminPass123!")
        };

        var legacyCitizen = new Citizen
        {
            Id = 303,
            FullName = "Legacy Citizen",
            Email = "legacy@example.com",
            PhoneNumber = "1112223333",
            PasswordHash = PasswordHelper.HashPassword("LegacyCitizen123!")
        };

        dbContext.Citizens.AddRange(citizenOne, citizenTwo, legacyCitizen);
        dbContext.Admins.Add(admin);
        dbContext.Complaints.AddRange(
            new Complaint
            {
                Id = 401,
                ComplaintNumber = "FIR-202405080001",
                Subject = "Missing Wallet",
                Description = "Wallet was missing near the station after commuting home.",
                IncidentLocation = "Central Station",
                IncidentDate = new DateTime(2026, 5, 1),
                SubmittedAt = new DateTime(2026, 5, 2, 9, 30, 0),
                Status = ComplaintStatus.Submitted,
                CitizenId = citizenOne.Id
            },
            new Complaint
            {
                Id = 402,
                ComplaintNumber = "FIR-202405080002",
                Subject = "Vehicle Damage",
                Description = "Car window was damaged overnight in the apartment parking area.",
                IncidentLocation = "North Apartments",
                IncidentDate = new DateTime(2026, 5, 3),
                SubmittedAt = new DateTime(2026, 5, 4, 10, 15, 0),
                Status = ComplaintStatus.UnderReview,
                CitizenId = citizenTwo.Id
            });

        await dbContext.SaveChangesAsync();
    }
}
