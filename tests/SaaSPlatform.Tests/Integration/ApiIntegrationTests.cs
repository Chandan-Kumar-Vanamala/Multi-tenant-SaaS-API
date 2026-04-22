using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SaaSPlatform.Application.DTOs;
using SaaSPlatform.Application.Interfaces;
using SaaSPlatform.Infrastructure.Data;
using SaaSPlatform.Infrastructure.Services;

namespace SaaSPlatform.Tests.Integration;

public class ApiIntegrationTests : IClassFixture<ApiIntegrationTests.CustomFactory>
{
    private readonly CustomFactory _factory;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public class CustomFactory : WebApplicationFactory<Program>
    {
        private readonly string _dbName = Guid.NewGuid().ToString();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureServices(services =>
            {
                // Remove all DbContext registrations
                var descriptors = services.Where(d =>
                    d.ServiceType == typeof(DbContextOptions<AppDbContext>) ||
                    d.ServiceType == typeof(AppDbContext)).ToList();
                foreach (var d in descriptors) services.Remove(d);

                services.AddDbContext<AppDbContext>((sp, options) =>
                {
                    options.UseInMemoryDatabase(_dbName);
                });
            });
        }
    }

    public ApiIntegrationTests(CustomFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Register_And_Login_Flow()
    {
        var client = _factory.CreateClient();

        var registerResponse = await client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest("integ@test.com", "Test123!", "Int", "Test", "Integration Org"));
        registerResponse.EnsureSuccessStatusCode();

        var authResponse = await registerResponse.Content.ReadFromJsonAsync<AuthResponse>(_jsonOptions);
        Assert.NotNull(authResponse?.Token);

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest("integ@test.com", "Test123!"));
        loginResponse.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task ProtectedEndpoint_WithoutAuth_Returns401()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/projects");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Projects_CRUD_WithAuth()
    {
        var client = _factory.CreateClient();

        var registerResponse = await client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest("crud2@test.com", "Test123!", "Crud", "User", "CRUD Org"));
        var auth = await registerResponse.Content.ReadFromJsonAsync<AuthResponse>(_jsonOptions);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.Token);

        var createResponse = await client.PostAsJsonAsync("/api/projects",
            new CreateProjectDto("Test Project", "Integration test project"));
        createResponse.EnsureSuccessStatusCode();
        var project = await createResponse.Content.ReadFromJsonAsync<ProjectDto>(_jsonOptions);
        Assert.Equal("Test Project", project?.Name);

        var getResponse = await client.GetAsync("/api/projects");
        getResponse.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task TenantIsolation_DifferentOrgs_CannotSeeEachOthersData()
    {
        var client = _factory.CreateClient();

        var reg1 = await client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest("iso1@test.com", "Test123!", "User1", "Org1", "Organization One"));
        var auth1 = await reg1.Content.ReadFromJsonAsync<AuthResponse>(_jsonOptions);

        var reg2 = await client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest("iso2@test.com", "Test123!", "User2", "Org2", "Organization Two"));
        var auth2 = await reg2.Content.ReadFromJsonAsync<AuthResponse>(_jsonOptions);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth1!.Token);
        await client.PostAsJsonAsync("/api/projects",
            new CreateProjectDto("Org1 Secret Project", "Only Org1 should see this"));

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth2!.Token);
        var response = await client.GetAsync("/api/projects");
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<PagedResult<ProjectDto>>(content, _jsonOptions);

        Assert.Equal(0, result?.TotalCount);
    }
}
