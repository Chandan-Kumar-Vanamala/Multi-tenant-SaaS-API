using Microsoft.EntityFrameworkCore;
using SaaSPlatform.Application.DTOs;
using SaaSPlatform.Application.Interfaces;
using SaaSPlatform.Domain.Entities;
using SaaSPlatform.Domain.Enums;
using SaaSPlatform.Infrastructure.Data;

namespace SaaSPlatform.Infrastructure.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public TaskService(AppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<PagedResult<TaskDto>> GetTasksAsync(Guid projectId, int page = 1, int pageSize = 20, string? status = null)
    {
        // Verify project exists and belongs to tenant (enforced by query filter)
        var projectExists = await _context.Projects.AnyAsync(p => p.Id == projectId);
        if (!projectExists)
            throw new KeyNotFoundException("Project not found.");

        var query = _context.ProjectTasks
            .Where(t => t.ProjectId == projectId);

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<ProjectTaskStatus>(status, true, out var statusEnum))
            query = query.Where(t => t.Status == statusEnum);

        var totalCount = await query.CountAsync();

        var tasks = await query
            .OrderByDescending(t => t.Priority)
            .ThenByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TaskDto(
                t.Id, t.Title, t.Description,
                t.Priority.ToString(), t.Status.ToString(),
                t.ProjectId, t.AssignedToUserId,
                t.AssignedToUser != null ? $"{t.AssignedToUser.FirstName} {t.AssignedToUser.LastName}" : null,
                t.CreatedAt, t.UpdatedAt, t.DueDate
            ))
            .ToListAsync();

        return new PagedResult<TaskDto>(tasks, totalCount, page, pageSize);
    }

    public async Task<TaskDto> GetTaskByIdAsync(Guid projectId, Guid taskId)
    {
        var task = await _context.ProjectTasks
            .Include(t => t.AssignedToUser)
            .FirstOrDefaultAsync(t => t.Id == taskId && t.ProjectId == projectId)
            ?? throw new KeyNotFoundException("Task not found.");

        return MapToTaskDto(task);
    }

    public async Task<TaskDto> CreateTaskAsync(Guid projectId, CreateTaskDto dto)
    {
        var projectExists = await _context.Projects.AnyAsync(p => p.Id == projectId);
        if (!projectExists)
            throw new KeyNotFoundException("Project not found.");

        if (!Enum.TryParse<TaskPriority>(dto.Priority, true, out var priority))
            throw new ArgumentException($"Invalid priority: {dto.Priority}");

        // Validate assignee belongs to same org
        if (dto.AssignedToUserId.HasValue)
        {
            var userExists = await _context.Users.AnyAsync(u => u.Id == dto.AssignedToUserId.Value);
            if (!userExists)
                throw new KeyNotFoundException("Assigned user not found in your organization.");
        }

        var task = new ProjectTask
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Description = dto.Description,
            Priority = priority,
            Status = ProjectTaskStatus.Todo,
            ProjectId = projectId,
            AssignedToUserId = dto.AssignedToUserId,
            OrganizationId = _tenantContext.OrganizationId,
            DueDate = dto.DueDate,
            CreatedAt = DateTime.UtcNow
        };

        _context.ProjectTasks.Add(task);
        await _context.SaveChangesAsync();

        // Reload with assignee info
        await _context.Entry(task).Reference(t => t.AssignedToUser).LoadAsync();
        return MapToTaskDto(task);
    }

    public async Task<TaskDto> UpdateTaskAsync(Guid projectId, Guid taskId, UpdateTaskDto dto)
    {
        var task = await _context.ProjectTasks
            .Include(t => t.AssignedToUser)
            .FirstOrDefaultAsync(t => t.Id == taskId && t.ProjectId == projectId)
            ?? throw new KeyNotFoundException("Task not found.");

        if (!string.IsNullOrWhiteSpace(dto.Title))
            task.Title = dto.Title;

        if (!string.IsNullOrWhiteSpace(dto.Description))
            task.Description = dto.Description;

        if (!string.IsNullOrWhiteSpace(dto.Priority))
        {
            if (!Enum.TryParse<TaskPriority>(dto.Priority, true, out var priority))
                throw new ArgumentException($"Invalid priority: {dto.Priority}");
            task.Priority = priority;
        }

        if (!string.IsNullOrWhiteSpace(dto.Status))
        {
            if (!Enum.TryParse<ProjectTaskStatus>(dto.Status, true, out var status))
                throw new ArgumentException($"Invalid status: {dto.Status}");
            task.Status = status;
        }

        if (dto.AssignedToUserId.HasValue)
        {
            var userExists = await _context.Users.AnyAsync(u => u.Id == dto.AssignedToUserId.Value);
            if (!userExists)
                throw new KeyNotFoundException("Assigned user not found in your organization.");
            task.AssignedToUserId = dto.AssignedToUserId;
        }

        if (dto.DueDate.HasValue)
            task.DueDate = dto.DueDate;

        task.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return MapToTaskDto(task);
    }

    public async Task DeleteTaskAsync(Guid projectId, Guid taskId)
    {
        var task = await _context.ProjectTasks
            .FirstOrDefaultAsync(t => t.Id == taskId && t.ProjectId == projectId)
            ?? throw new KeyNotFoundException("Task not found.");

        _context.ProjectTasks.Remove(task);
        await _context.SaveChangesAsync();
    }

    private static TaskDto MapToTaskDto(ProjectTask task) => new(
        task.Id, task.Title, task.Description,
        task.Priority.ToString(), task.Status.ToString(),
        task.ProjectId, task.AssignedToUserId,
        task.AssignedToUser != null ? $"{task.AssignedToUser.FirstName} {task.AssignedToUser.LastName}" : null,
        task.CreatedAt, task.UpdatedAt, task.DueDate
    );
}
