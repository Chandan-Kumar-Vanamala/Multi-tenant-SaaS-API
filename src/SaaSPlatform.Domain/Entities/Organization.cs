using System.ComponentModel.DataAnnotations;

namespace SaaSPlatform.Domain.Entities;

/// <summary>
/// Represents a tenant organization. This is the top-level isolation boundary.
/// All tenant-scoped entities reference an Organization via OrganizationId.
/// </summary>
public class Organization
{
    public Guid Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Slug { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    // Navigation properties
    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<Project> Projects { get; set; } = new List<Project>();
}
