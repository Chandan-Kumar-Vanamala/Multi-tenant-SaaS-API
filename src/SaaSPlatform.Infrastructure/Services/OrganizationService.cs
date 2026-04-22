using Microsoft.EntityFrameworkCore;
using SaaSPlatform.Application.DTOs;
using SaaSPlatform.Application.Interfaces;
using SaaSPlatform.Infrastructure.Data;

namespace SaaSPlatform.Infrastructure.Services;

public class OrganizationService : IOrganizationService
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public OrganizationService(AppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<OrganizationDto> GetOrganizationAsync(Guid organizationId)
    {
        var org = await _context.Organizations
            .Include(o => o.Users)
            .Include(o => o.Projects)
            .FirstOrDefaultAsync(o => o.Id == organizationId)
            ?? throw new KeyNotFoundException("Organization not found.");

        return new OrganizationDto(
            org.Id, org.Name, org.Slug, org.CreatedAt, org.IsActive,
            org.Users.Count, org.Projects.Count
        );
    }

    public async Task<OrganizationDto> UpdateOrganizationAsync(Guid organizationId, UpdateOrganizationDto dto)
    {
        var org = await _context.Organizations
            .Include(o => o.Users)
            .Include(o => o.Projects)
            .FirstOrDefaultAsync(o => o.Id == organizationId)
            ?? throw new KeyNotFoundException("Organization not found.");

        if (!string.IsNullOrWhiteSpace(dto.Name))
            org.Name = dto.Name;

        await _context.SaveChangesAsync();

        return new OrganizationDto(
            org.Id, org.Name, org.Slug, org.CreatedAt, org.IsActive,
            org.Users.Count, org.Projects.Count
        );
    }
}
