namespace SaaSPlatform.Application.DTOs;

// --- Auth DTOs ---

public record LoginRequest(string Email, string Password);

public record RegisterRequest(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string OrganizationName
);

public record AuthResponse(
    string Token,
    DateTime ExpiresAt,
    UserDto User
);

// --- Organization DTOs ---

public record OrganizationDto(
    Guid Id,
    string Name,
    string Slug,
    DateTime CreatedAt,
    bool IsActive,
    int UserCount,
    int ProjectCount
);

public record UpdateOrganizationDto(string Name);

// --- User DTOs ---

public record UserDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string Role,
    Guid OrganizationId,
    DateTime CreatedAt,
    bool IsActive
);

public record CreateUserDto(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string Role
);

public record UpdateUserDto(
    string? FirstName,
    string? LastName,
    string? Role,
    bool? IsActive
);

// --- Project DTOs ---

public record ProjectDto(
    Guid Id,
    string Name,
    string Description,
    string Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    int TaskCount
);

public record CreateProjectDto(string Name, string Description);

public record UpdateProjectDto(
    string? Name,
    string? Description,
    string? Status
);

// --- Task DTOs ---

public record TaskDto(
    Guid Id,
    string Title,
    string Description,
    string Priority,
    string Status,
    Guid ProjectId,
    Guid? AssignedToUserId,
    string? AssignedToUserName,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? DueDate
);

public record CreateTaskDto(
    string Title,
    string Description,
    string Priority,
    Guid? AssignedToUserId,
    DateTime? DueDate
);

public record UpdateTaskDto(
    string? Title,
    string? Description,
    string? Priority,
    string? Status,
    Guid? AssignedToUserId,
    DateTime? DueDate
);

// --- Pagination ---

public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize
)
{
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasNextPage => Page < TotalPages;
    public bool HasPreviousPage => Page > 1;
}

// --- Dashboard Stats ---

public record DashboardStats(
    int TotalProjects,
    int ActiveProjects,
    int TotalTasks,
    int CompletedTasks,
    int TotalUsers,
    int OverdueTasks,
    IReadOnlyList<TasksByStatusDto> TasksByStatus,
    IReadOnlyList<TasksByPriorityDto> TasksByPriority
);

public record TasksByStatusDto(string Status, int Count);
public record TasksByPriorityDto(string Priority, int Count);
