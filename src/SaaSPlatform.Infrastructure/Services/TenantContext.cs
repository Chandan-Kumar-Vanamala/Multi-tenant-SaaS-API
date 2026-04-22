using SaaSPlatform.Application.Interfaces;

namespace SaaSPlatform.Infrastructure.Services;

/// <summary>
/// Scoped service that holds the current tenant context for the request.
/// Populated by TenantContextMiddleware from JWT claims.
/// </summary>
public class TenantContext : ITenantContext
{
    public Guid OrganizationId { get; private set; }
    public Guid UserId { get; private set; }
    public string UserRole { get; private set; } = string.Empty;
    public bool IsAuthenticated { get; private set; }

    public void SetContext(Guid organizationId, Guid userId, string role)
    {
        OrganizationId = organizationId;
        UserId = userId;
        UserRole = role;
        IsAuthenticated = true;
    }
}
