using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SaaSPlatform.Application.DTOs;
using SaaSPlatform.Application.Interfaces;
using SaaSPlatform.Infrastructure.Data;
using SaaSPlatform.Infrastructure.Services;

namespace SaaSPlatform.Tests.Unit;

public class AuthServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        var tenantContext = new TenantContext();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new AppDbContext(options, tenantContext);

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Secret"] = "TestSecretKeyThatIsAtLeast32CharactersLong!2024",
                ["Jwt:Issuer"] = "TestIssuer",
                ["Jwt:Audience"] = "TestAudience",
                ["Jwt:ExpiryMinutes"] = "60"
            })
            .Build();

        _authService = new AuthService(_context, config);
    }

    [Fact]
    public async Task Register_CreatesOrganizationAndUser()
    {
        var request = new RegisterRequest("test@example.com", "Password123!", "John", "Doe", "Test Org");

        var response = await _authService.RegisterAsync(request);

        Assert.NotNull(response.Token);
        Assert.Equal("test@example.com", response.User.Email);
        Assert.Equal("Admin", response.User.Role);

        // Verify org was created
        var org = await _context.Organizations.FirstOrDefaultAsync();
        Assert.NotNull(org);
        Assert.Equal("Test Org", org.Name);
    }

    [Fact]
    public async Task Register_DuplicateEmail_ThrowsException()
    {
        var request = new RegisterRequest("dup@example.com", "Password123!", "Jane", "Doe", "Org 1");
        await _authService.RegisterAsync(request);

        var duplicateRequest = new RegisterRequest("dup@example.com", "Password456!", "Bob", "Smith", "Org 2");

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _authService.RegisterAsync(duplicateRequest));
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsToken()
    {
        var register = new RegisterRequest("login@example.com", "Password123!", "Test", "User", "LoginOrg");
        await _authService.RegisterAsync(register);

        var loginRequest = new LoginRequest("login@example.com", "Password123!");
        var response = await _authService.LoginAsync(loginRequest);

        Assert.NotNull(response.Token);
        Assert.Equal("login@example.com", response.User.Email);
    }

    [Fact]
    public async Task Login_InvalidPassword_ThrowsUnauthorized()
    {
        var register = new RegisterRequest("wrong@example.com", "Password123!", "Test", "User", "WrongOrg");
        await _authService.RegisterAsync(register);

        var loginRequest = new LoginRequest("wrong@example.com", "WrongPassword!");

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _authService.LoginAsync(loginRequest));
    }

    [Fact]
    public async Task Login_NonexistentEmail_ThrowsUnauthorized()
    {
        var loginRequest = new LoginRequest("nonexistent@example.com", "Password123!");

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _authService.LoginAsync(loginRequest));
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
