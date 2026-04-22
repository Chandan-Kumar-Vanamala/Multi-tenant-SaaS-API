using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaSPlatform.Application.DTOs;
using SaaSPlatform.Application.Interfaces;

namespace SaaSPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class OrganizationsController : ControllerBase
{
    private readonly IOrganizationService _orgService;
    private readonly ITenantContext _tenantContext;

    public OrganizationsController(IOrganizationService orgService, ITenantContext tenantContext)
    {
        _orgService = orgService;
        _tenantContext = tenantContext;
    }

    [HttpGet]
    public async Task<ActionResult<OrganizationDto>> GetOrganization()
    {
        var org = await _orgService.GetOrganizationAsync(_tenantContext.OrganizationId);
        return Ok(org);
    }

    [HttpPut]
    public async Task<ActionResult<OrganizationDto>> UpdateOrganization([FromBody] UpdateOrganizationDto dto)
    {
        var org = await _orgService.UpdateOrganizationAsync(_tenantContext.OrganizationId, dto);
        return Ok(org);
    }
}
