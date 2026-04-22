using Microsoft.EntityFrameworkCore;
using SaaSPlatform.Application.DTOs;
using SaaSPlatform.Application.Interfaces;
using SaaSPlatform.Domain.Entities;
using SaaSPlatform.Domain.Enums;
using SaaSPlatform.Infrastructure.Data;

namespace SaaSPlatform.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public UserService(AppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<PagedResult<UserDto>> GetUsersAsync(int page = 1, int pageSize = 20)
    {
        var query = _context.Users.AsQueryable();
        var totalCount = await query.CountAsync();

        var users = await query
            .OrderBy(u => u.LastName).ThenBy(u => u.FirstName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new UserDto(
                u.Id, u.Email, u.FirstName, u.LastName,
                u.Role.ToString(), u.OrganizationId, u.CreatedAt, u.IsActive
            ))
            .ToListAsync();

        return new PagedResult<UserDto>(users, totalCount, page, pageSize);
    }

    public async Task<UserDto> GetUserByIdAsync(Guid id)
    {
        var user = await _context.Users.FindAsync(id)
            ?? throw new KeyNotFoundException("User not found.");

        return new UserDto(
            user.Id, user.Email, user.FirstName, user.LastName,
            user.Role.ToString(), user.OrganizationId, user.CreatedAt, user.IsActive
        );
    }

    public async Task<UserDto> CreateUserAsync(CreateUserDto dto)
    {
        // Check email uniqueness globally
        var exists = await _context.Users
            .IgnoreQueryFilters()
            .AnyAsync(u => u.Email.ToLower() == dto.Email.ToLower());

        if (exists)
            throw new InvalidOperationException("A user with this email already exists.");

        if (!Enum.TryParse<UserRole>(dto.Role, true, out var role))
            throw new ArgumentException($"Invalid role: {dto.Role}. Valid roles: Admin, User, Viewer.");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = dto.Email.ToLower(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Role = role,
            OrganizationId = _tenantContext.OrganizationId,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return new UserDto(
            user.Id, user.Email, user.FirstName, user.LastName,
            user.Role.ToString(), user.OrganizationId, user.CreatedAt, user.IsActive
        );
    }

    public async Task<UserDto> UpdateUserAsync(Guid id, UpdateUserDto dto)
    {
        var user = await _context.Users.FindAsync(id)
            ?? throw new KeyNotFoundException("User not found.");

        if (!string.IsNullOrWhiteSpace(dto.FirstName))
            user.FirstName = dto.FirstName;

        if (!string.IsNullOrWhiteSpace(dto.LastName))
            user.LastName = dto.LastName;

        if (!string.IsNullOrWhiteSpace(dto.Role))
        {
            if (!Enum.TryParse<UserRole>(dto.Role, true, out var role))
                throw new ArgumentException($"Invalid role: {dto.Role}");
            user.Role = role;
        }

        if (dto.IsActive.HasValue)
            user.IsActive = dto.IsActive.Value;

        await _context.SaveChangesAsync();

        return new UserDto(
            user.Id, user.Email, user.FirstName, user.LastName,
            user.Role.ToString(), user.OrganizationId, user.CreatedAt, user.IsActive
        );
    }

    public async Task DeleteUserAsync(Guid id)
    {
        var user = await _context.Users.FindAsync(id)
            ?? throw new KeyNotFoundException("User not found.");

        // Prevent self-deletion
        if (user.Id == _tenantContext.UserId)
            throw new InvalidOperationException("You cannot delete your own account.");

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
    }
}
