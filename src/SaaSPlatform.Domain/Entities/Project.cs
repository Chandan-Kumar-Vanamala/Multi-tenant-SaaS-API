using System.ComponentModel.DataAnnotations;
using SaaSPlatform.Domain.Enums;
using SaaSPlatform.Domain.Interfaces;

namespace SaaSPlatform.Domain.Entities;

/// <summary>
/// Represents a project within an organization. Projects contain tasks and are
/// the primary work container in the SaaS platform.
/// </summary>
public class Project : ITenantEntity
{
    public Guid Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    public ProjectStatus Status { get; set; } = ProjectStatus.Active;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Tenant scoping
    public Guid OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;

    // Navigation
    public ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
}
