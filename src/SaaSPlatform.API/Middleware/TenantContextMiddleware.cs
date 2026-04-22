using System.Security.Claims;
using SaaSPlatform.Application.Interfaces;

namespace SaaSPlatform.API.Middleware;

public class TenantContextMiddleware
{
    private readonly RequestDelegate _next;

    public TenantContextMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var orgIdClaim = context.User.FindFirst("organizationId")?.Value;
            var roleClaim = context.User.FindFirst(ClaimTypes.Role)?.Value;

            if (Guid.TryParse(userIdClaim, out var userId) &&
                Guid.TryParse(orgIdClaim, out var orgId) &&
                !string.IsNullOrEmpty(roleClaim))
            {
                tenantContext.SetContext(orgId, userId, roleClaim);
            }
        }

        await _next(context);
    }
}
