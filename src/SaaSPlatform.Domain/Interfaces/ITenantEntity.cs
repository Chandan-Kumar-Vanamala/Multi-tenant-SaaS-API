namespace SaaSPlatform.Domain.Interfaces;

/// <summary>
/// Marker interface for entities that are scoped to a specific organization (tenant).
/// EF Core Global Query Filters will automatically apply WHERE OrganizationId = @currentTenantId
/// to all queries against entities implementing this interface.
/// </summary>
public interface ITenantEntity
{
    Guid OrganizationId { get; set; }
}
