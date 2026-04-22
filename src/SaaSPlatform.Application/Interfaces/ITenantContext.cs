namespace SaaSPlatform.Application.Interfaces;

/// <summary>
/// Provides the current tenant context (OrganizationId and UserId) for the request.
/// Populated by middleware from JWT claims.
/// </summary>
public interface ITenantContext
{
    Guid OrganizationId { get; }
    Guid UserId { get; }
    string UserRole { get; }
    bool IsAuthenticated { get; }
    void SetContext(Guid organizationId, Guid userId, string role);
}
