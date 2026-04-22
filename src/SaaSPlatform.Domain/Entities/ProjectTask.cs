using System.ComponentModel.DataAnnotations;
using SaaSPlatform.Domain.Enums;
using SaaSPlatform.Domain.Interfaces;

namespace SaaSPlatform.Domain.Entities;

/// <summary>
/// Represents a task within a project. Tasks can be assigned to users and have
/// priority levels and status tracking. Named ProjectTask to avoid conflict
/// with System.Threading.Tasks.Task.
/// </summary>
public class ProjectTask : ITenantEntity
{
    public Guid Id { get; set; }

    [Required]
    [MaxLength(300)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(5000)]
    public string Description { get; set; } = string.Empty;

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public ProjectTaskStatus Status { get; set; } = ProjectTaskStatus.Todo;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DueDate { get; set; }

    // Relationships
    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public Guid? AssignedToUserId { get; set; }
    public User? AssignedToUser { get; set; }

    // Tenant scoping
    public Guid OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;
}
