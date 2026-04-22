using SaaSPlatform.Application.DTOs;

namespace SaaSPlatform.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<UserDto> GetCurrentUserAsync(Guid userId);
}

public interface IOrganizationService
{
    Task<OrganizationDto> GetOrganizationAsync(Guid organizationId);
    Task<OrganizationDto> UpdateOrganizationAsync(Guid organizationId, UpdateOrganizationDto dto);
}

public interface IUserService
{
    Task<PagedResult<UserDto>> GetUsersAsync(int page = 1, int pageSize = 20);
    Task<UserDto> GetUserByIdAsync(Guid id);
    Task<UserDto> CreateUserAsync(CreateUserDto dto);
    Task<UserDto> UpdateUserAsync(Guid id, UpdateUserDto dto);
    Task DeleteUserAsync(Guid id);
}

public interface IProjectService
{
    Task<PagedResult<ProjectDto>> GetProjectsAsync(int page = 1, int pageSize = 20, string? status = null);
    Task<ProjectDto> GetProjectByIdAsync(Guid id);
    Task<ProjectDto> CreateProjectAsync(CreateProjectDto dto);
    Task<ProjectDto> UpdateProjectAsync(Guid id, UpdateProjectDto dto);
    Task DeleteProjectAsync(Guid id);
}

public interface ITaskService
{
    Task<PagedResult<TaskDto>> GetTasksAsync(Guid projectId, int page = 1, int pageSize = 20, string? status = null);
    Task<TaskDto> GetTaskByIdAsync(Guid projectId, Guid taskId);
    Task<TaskDto> CreateTaskAsync(Guid projectId, CreateTaskDto dto);
    Task<TaskDto> UpdateTaskAsync(Guid projectId, Guid taskId, UpdateTaskDto dto);
    Task DeleteTaskAsync(Guid projectId, Guid taskId);
}

public interface IDashboardService
{
    Task<DashboardStats> GetDashboardStatsAsync();
}
