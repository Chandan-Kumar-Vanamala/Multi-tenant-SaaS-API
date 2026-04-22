using Microsoft.EntityFrameworkCore;
using SaaSPlatform.Application.DTOs;
using SaaSPlatform.Application.Interfaces;
using SaaSPlatform.Domain.Entities;
using SaaSPlatform.Domain.Enums;
using SaaSPlatform.Infrastructure.Data;

namespace SaaSPlatform.Infrastructure.Services;

public class ProjectService : IProjectService
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public ProjectService(AppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<PagedResult<ProjectDto>> GetProjectsAsync(int page = 1, int pageSize = 20, string? status = null)
    {
        var query = _context.Projects.AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<ProjectStatus>(status, true, out var statusEnum))
            query = query.Where(p => p.Status == statusEnum);

        var totalCount = await query.CountAsync();

        var projects = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProjectDto(
                p.Id, p.Name, p.Description, p.Status.ToString(),
                p.CreatedAt, p.UpdatedAt, p.Tasks.Count
            ))
            .ToListAsync();

        return new PagedResult<ProjectDto>(projects, totalCount, page, pageSize);
    }

    public async Task<ProjectDto> GetProjectByIdAsync(Guid id)
    {
        var project = await _context.Projects
            .Include(p => p.Tasks)
            .FirstOrDefaultAsync(p => p.Id == id)
            ?? throw new KeyNotFoundException("Project not found.");

        return new ProjectDto(
            project.Id, project.Name, project.Description, project.Status.ToString(),
            project.CreatedAt, project.UpdatedAt, project.Tasks.Count
        );
    }

    public async Task<ProjectDto> CreateProjectAsync(CreateProjectDto dto)
    {
        var project = new Project
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Description = dto.Description,
            Status = ProjectStatus.Active,
            OrganizationId = _tenantContext.OrganizationId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        return new ProjectDto(
            project.Id, project.Name, project.Description, project.Status.ToString(),
            project.CreatedAt, project.UpdatedAt, 0
        );
    }

    public async Task<ProjectDto> UpdateProjectAsync(Guid id, UpdateProjectDto dto)
    {
        var project = await _context.Projects
            .Include(p => p.Tasks)
            .FirstOrDefaultAsync(p => p.Id == id)
            ?? throw new KeyNotFoundException("Project not found.");

        if (!string.IsNullOrWhiteSpace(dto.Name))
            project.Name = dto.Name;

        if (!string.IsNullOrWhiteSpace(dto.Description))
            project.Description = dto.Description;

        if (!string.IsNullOrWhiteSpace(dto.Status))
        {
            if (!Enum.TryParse<ProjectStatus>(dto.Status, true, out var statusEnum))
                throw new ArgumentException($"Invalid status: {dto.Status}");
            project.Status = statusEnum;
        }

        project.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return new ProjectDto(
            project.Id, project.Name, project.Description, project.Status.ToString(),
            project.CreatedAt, project.UpdatedAt, project.Tasks.Count
        );
    }

    public async Task DeleteProjectAsync(Guid id)
    {
        var project = await _context.Projects.FindAsync(id)
            ?? throw new KeyNotFoundException("Project not found.");

        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();
    }
}
