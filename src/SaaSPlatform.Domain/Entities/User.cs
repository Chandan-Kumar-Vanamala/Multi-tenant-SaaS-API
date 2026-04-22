using System.ComponentModel.DataAnnotations;
using SaaSPlatform.Domain.Enums;
using SaaSPlatform.Domain.Interfaces;

namespace SaaSPlatform.Domain.Entities;

/// <summary>
/// Represents a user within an organization. Each user belongs to exactly one org
/// and has a role (Admin, User, Viewer) that controls their access level.
/// </summary>
public class User : ITenantEntity
{
    public Guid Id { get; set; }

    [Required]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.User;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    // Tenant scoping
    public Guid OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;

    // Navigation
    public ICollection<ProjectTask> AssignedTasks { get; set; } = new List<ProjectTask>();
}
