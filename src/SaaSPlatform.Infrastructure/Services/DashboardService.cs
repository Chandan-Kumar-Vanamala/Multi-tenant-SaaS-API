using Microsoft.EntityFrameworkCore;
using SaaSPlatform.Application.DTOs;
using SaaSPlatform.Application.Interfaces;
using SaaSPlatform.Domain.Enums;
using SaaSPlatform.Infrastructure.Data;

namespace SaaSPlatform.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardStats> GetDashboardStatsAsync()
    {
        var totalProjects = await _context.Projects.CountAsync();
        var activeProjects = await _context.Projects.CountAsync(p => p.Status == ProjectStatus.Active);
        var totalTasks = await _context.ProjectTasks.CountAsync();
        var completedTasks = await _context.ProjectTasks.CountAsync(t => t.Status == ProjectTaskStatus.Done);
        var totalUsers = await _context.Users.CountAsync();
        var overdueTasks = await _context.ProjectTasks
            .CountAsync(t => t.DueDate.HasValue && t.DueDate < DateTime.UtcNow && t.Status != ProjectTaskStatus.Done);

        var tasksByStatus = await _context.ProjectTasks
            .GroupBy(t => t.Status)
            .Select(g => new TasksByStatusDto(g.Key.ToString(), g.Count()))
            .ToListAsync();

        var tasksByPriority = await _context.ProjectTasks
            .GroupBy(t => t.Priority)
            .Select(g => new TasksByPriorityDto(g.Key.ToString(), g.Count()))
            .ToListAsync();

        return new DashboardStats(
            totalProjects, activeProjects, totalTasks, completedTasks,
            totalUsers, overdueTasks, tasksByStatus, tasksByPriority
        );
    }
}
