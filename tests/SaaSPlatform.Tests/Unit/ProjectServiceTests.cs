using Microsoft.EntityFrameworkCore;
using SaaSPlatform.Application.DTOs;
using SaaSPlatform.Application.Interfaces;
using SaaSPlatform.Domain.Entities;
using SaaSPlatform.Infrastructure.Data;
using SaaSPlatform.Infrastructure.Services;

namespace SaaSPlatform.Tests.Unit;

public class ProjectServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly ProjectService _projectService;
    private readonly Guid _orgId = Guid.NewGuid();
    private readonly Guid _otherOrgId = Guid.NewGuid();

    public ProjectServiceTests()
    {
        var tenantContext = new TenantContext();
        tenantContext.SetContext(_orgId, Guid.NewGuid(), "Admin");

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new AppDbContext(options, tenantContext);

        // Seed orgs
        _context.Organizations.AddRange(
            new Organization { Id = _orgId, Name = "Org A", Slug = "org-a" },
            new Organization { Id = _otherOrgId, Name = "Org B", Slug = "org-b" }
        );

        // Seed a project in the OTHER org to test isolation
        _context.Projects.Add(new Project
        {
            Id = Guid.NewGuid(),
            Name = "Other Org Project",
            Description = "Should not be visible",
            OrganizationId = _otherOrgId
        });
        _context.SaveChanges();

        _projectService = new ProjectService(_context, tenantContext);
    }

    [Fact]
    public async Task CreateProject_Success()
    {
        var dto = new CreateProjectDto("Test Project", "A test project");

        var result = await _projectService.CreateProjectAsync(dto);

        Assert.Equal("Test Project", result.Name);
        Assert.Equal("Active", result.Status);
    }

    [Fact]
    public async Task GetProjects_OnlyReturnsTenantProjects()
    {
        // Create a project in our org
        await _projectService.CreateProjectAsync(new CreateProjectDto("My Project", "Desc"));

        var result = await _projectService.GetProjectsAsync();

        // Should only see our project, NOT the other org's project
        Assert.Equal(1, result.TotalCount);
        Assert.Equal("My Project", result.Items[0].Name);
    }

    [Fact]
    public async Task GetProjects_FilterByStatus()
    {
        await _projectService.CreateProjectAsync(new CreateProjectDto("Active Project", "Active"));

        var activeResult = await _projectService.GetProjectsAsync(status: "Active");
        var completedResult = await _projectService.GetProjectsAsync(status: "Completed");

        Assert.Equal(1, activeResult.TotalCount);
        Assert.Equal(0, completedResult.TotalCount);
    }

    [Fact]
    public async Task UpdateProject_Success()
    {
        var created = await _projectService.CreateProjectAsync(new CreateProjectDto("Original", "Desc"));

        var updated = await _projectService.UpdateProjectAsync(created.Id,
            new UpdateProjectDto("Updated", null, "Completed"));

        Assert.Equal("Updated", updated.Name);
        Assert.Equal("Completed", updated.Status);
    }

    [Fact]
    public async Task DeleteProject_Success()
    {
        var created = await _projectService.CreateProjectAsync(new CreateProjectDto("To Delete", "Desc"));

        await _projectService.DeleteProjectAsync(created.Id);

        var result = await _projectService.GetProjectsAsync();
        Assert.Equal(0, result.TotalCount);
    }

    [Fact]
    public async Task GetProject_NotFound_ThrowsException()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _projectService.GetProjectByIdAsync(Guid.NewGuid()));
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
