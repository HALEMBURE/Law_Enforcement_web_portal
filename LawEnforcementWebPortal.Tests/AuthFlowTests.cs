using System.Net;
using System.Text.RegularExpressions;
using LawEnforcementWebPortal.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LawEnforcementWebPortal.Tests;

public class AuthFlowTests : IClassFixture<TestApplicationFactory>
{
    private static readonly Regex RequestVerificationTokenRegex =
        new("__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"", RegexOptions.Compiled);

    private readonly TestApplicationFactory _factory;

    public AuthFlowTests(TestApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Register_AllowsStrongPassword_AndRedirectsToComplaintTracking()
    {
        using var client = CreateFormClient();
        var token = await GetRequestVerificationTokenAsync(client, "/Account/Register");

        var response = await client.PostAsync("/Account/Register", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["FullName"] = "Fresh Citizen",
            ["Email"] = "fresh@example.com",
            ["PhoneNumber"] = "9998887777",
            ["Password"] = "FreshCitizen123!",
            ["ConfirmPassword"] = "FreshCitizen123!"
        }));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Complaint/Track", response.Headers.Location?.OriginalString);

        var storedHash = await _factory.ExecuteDbContextAsync(async db =>
            (await db.Citizens.FirstAsync(c => c.Email == "fresh@example.com")).PasswordHash);
        Assert.DoesNotMatch("^[A-F0-9]{64}$", storedHash);
    }

    [Fact]
    public async Task Register_RejectsWeakPassword()
    {
        using var client = CreateFormClient();
        var token = await GetRequestVerificationTokenAsync(client, "/Account/Register");

        var response = await client.PostAsync("/Account/Register", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["FullName"] = "Weak Citizen",
            ["Email"] = "weak@example.com",
            ["PhoneNumber"] = "8887776666",
            ["Password"] = "weak",
            ["ConfirmPassword"] = "weak"
        }));

        var html = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("at least 8 characters", html);
    }

    [Fact]
    public async Task CitizenLogin_AllowsValidCredentials()
    {
        using var client = CreateFormClient();
        var token = await GetRequestVerificationTokenAsync(client, "/Account/Login");

        var response = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["Email"] = "citizen1@example.com",
            ["Password"] = "CitizenOne123!",
            ["IsAdminLogin"] = "false"
        }));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Complaint/Track", response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task AdminLogin_AllowsValidCredentials()
    {
        using var client = CreateFormClient();
        var token = await GetRequestVerificationTokenAsync(client, "/Account/Login?admin=true");

        var response = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["Email"] = "admin@example.com",
            ["Password"] = "AdminPass123!",
            ["IsAdminLogin"] = "true"
        }));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Admin/Dashboard", response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task LegacyCitizenLogin_UpgradesStoredPasswordHash()
    {
        using var client = CreateFormClient();
        var beforeHash = await _factory.ExecuteDbContextAsync(async db =>
            (await db.Citizens.FirstAsync(c => c.Email == "legacy@example.com")).PasswordHash);
        Assert.Matches("^[A-F0-9]{64}$", beforeHash);

        var token = await GetRequestVerificationTokenAsync(client, "/Account/Login");
        var response = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["Email"] = "legacy@example.com",
            ["Password"] = "LegacyCitizen123!",
            ["IsAdminLogin"] = "false"
        }));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Complaint/Track", response.Headers.Location?.OriginalString);

        var afterHash = await _factory.ExecuteDbContextAsync(async db =>
            (await db.Citizens.FirstAsync(c => c.Email == "legacy@example.com")).PasswordHash);
        Assert.DoesNotMatch("^[A-F0-9]{64}$", afterHash);
        Assert.NotEqual(beforeHash, afterHash);
    }

    private HttpClient CreateFormClient()
    {
        return _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true
        });
    }

    private static async Task<string> GetRequestVerificationTokenAsync(HttpClient client, string url)
    {
        var response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();
        var html = await response.Content.ReadAsStringAsync();

        var match = RequestVerificationTokenRegex.Match(html);
        Assert.True(match.Success, $"Could not find antiforgery token on page {url}.");
        return match.Groups[1].Value;
    }
}
