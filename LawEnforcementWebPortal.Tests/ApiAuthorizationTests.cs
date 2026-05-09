using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using LawEnforcementWebPortal.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace LawEnforcementWebPortal.Tests;

public class ApiAuthorizationTests : IClassFixture<TestApplicationFactory>
{
    private readonly TestApplicationFactory _factory;

    public ApiAuthorizationTests(TestApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Citizen_CanAccessOwnProfileAndComplaints()
    {
        using var client = CreateAuthenticatedClient("101", "Citizen");

        var profileResponse = await client.GetAsync("/api/CitizensApi/101");
        var complaintsResponse = await client.GetAsync("/api/CitizensApi/101/complaints");

        Assert.Equal(HttpStatusCode.OK, profileResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, complaintsResponse.StatusCode);
    }

    [Fact]
    public async Task Citizen_CannotAccessAnotherCitizensProfileOrComplaints()
    {
        using var client = CreateAuthenticatedClient("101", "Citizen");

        var profileResponse = await client.GetAsync("/api/CitizensApi/202");
        var complaintsResponse = await client.GetAsync("/api/CitizensApi/202/complaints");

        Assert.Equal(HttpStatusCode.Forbidden, profileResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, complaintsResponse.StatusCode);
    }

    [Fact]
    public async Task Citizen_CanAccessOwnComplaintButNotComplaintList()
    {
        using var client = CreateAuthenticatedClient("101", "Citizen");

        var ownComplaintResponse = await client.GetAsync("/api/ComplaintsApi/401");
        var allComplaintsResponse = await client.GetAsync("/api/ComplaintsApi");

        Assert.Equal(HttpStatusCode.OK, ownComplaintResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, allComplaintsResponse.StatusCode);

        var json = await ownComplaintResponse.Content.ReadAsStringAsync();
        Assert.DoesNotContain("\"Citizen\":", json);
    }

    [Fact]
    public async Task Citizen_CannotAccessAnotherCitizensComplaint()
    {
        using var client = CreateAuthenticatedClient("101", "Citizen");

        var response = await client.GetAsync("/api/ComplaintsApi/402");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Admin_CanAccessComplaintListAndComplaintDetails()
    {
        using var client = CreateAuthenticatedClient("301", "Admin");

        var listResponse = await client.GetAsync("/api/ComplaintsApi");
        var detailResponse = await client.GetAsync("/api/ComplaintsApi/401");

        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, detailResponse.StatusCode);

        var detailJson = await detailResponse.Content.ReadAsStringAsync();
        using var detailDoc = JsonDocument.Parse(detailJson);
        Assert.True(detailDoc.RootElement.TryGetProperty("citizen", out var citizenElement));
        Assert.Equal("Citizen One", citizenElement.GetProperty("fullName").GetString());
    }

    private HttpClient CreateAuthenticatedClient(string userId, string role)
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        client.DefaultRequestHeaders.Add("X-Test-UserId", userId);
        client.DefaultRequestHeaders.Add("X-Test-Role", role);
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        return client;
    }
}
