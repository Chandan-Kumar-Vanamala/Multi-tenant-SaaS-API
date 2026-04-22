using SaaSPlatform.Domain.Entities;
using SaaSPlatform.Domain.Enums;

namespace SaaSPlatform.Infrastructure.Data;

public static class SeedData
{
    public static void Seed(AppDbContext context)
    {
        if (context.Organizations.Any()) return;

        var org1Id = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var org2Id = Guid.Parse("22222222-2222-2222-2222-222222222222");

        var org1 = new Organization { Id = org1Id, Name = "Acme Corporation", Slug = "acme-corp", CreatedAt = DateTime.UtcNow, IsActive = true };
        var org2 = new Organization { Id = org2Id, Name = "Globex Industries", Slug = "globex-ind", CreatedAt = DateTime.UtcNow, IsActive = true };

        context.Organizations.AddRange(org1, org2);

        // Org 1 users
        var admin1 = new User { Id = Guid.Parse("a1111111-1111-1111-1111-111111111111"), Email = "admin@acme.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"), FirstName = "Alice", LastName = "Admin", Role = UserRole.Admin, OrganizationId = org1Id, CreatedAt = DateTime.UtcNow, IsActive = true };
        var user1 = new User { Id = Guid.Parse("a2222222-2222-2222-2222-222222222222"), Email = "user@acme.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("User123!"), FirstName = "Bob", LastName = "Builder", Role = UserRole.User, OrganizationId = org1Id, CreatedAt = DateTime.UtcNow, IsActive = true };
        var viewer1 = new User { Id = Guid.Parse("a3333333-3333-3333-3333-333333333333"), Email = "viewer@acme.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("View123!"), FirstName = "Carol", LastName = "Viewer", Role = UserRole.Viewer, OrganizationId = org1Id, CreatedAt = DateTime.UtcNow, IsActive = true };

        // Org 2 users
        var admin2 = new User { Id = Guid.Parse("b1111111-1111-1111-1111-111111111111"), Email = "admin@globex.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"), FirstName = "David", LastName = "Director", Role = UserRole.Admin, OrganizationId = org2Id, CreatedAt = DateTime.UtcNow, IsActive = true };

        context.Users.AddRange(admin1, user1, viewer1, admin2);

        // Org 1 projects
        var proj1 = new Project { Id = Guid.Parse("c1111111-1111-1111-1111-111111111111"), Name = "Website Redesign", Description = "Complete overhaul of the company website with modern design", Status = ProjectStatus.Active, OrganizationId = org1Id, CreatedAt = DateTime.UtcNow };
        var proj2 = new Project { Id = Guid.Parse("c2222222-2222-2222-2222-222222222222"), Name = "Mobile App v2", Description = "Native mobile app for iOS and Android", Status = ProjectStatus.Active, OrganizationId = org1Id, CreatedAt = DateTime.UtcNow };

        // Org 2 projects  
        var proj3 = new Project { Id = Guid.Parse("c3333333-3333-3333-3333-333333333333"), Name = "ERP Integration", Description = "Integrate with SAP ERP system", Status = ProjectStatus.Active, OrganizationId = org2Id, CreatedAt = DateTime.UtcNow };

        context.Projects.AddRange(proj1, proj2, proj3);

        // Org 1 tasks
        context.ProjectTasks.AddRange(
            new ProjectTask { Id = Guid.NewGuid(), Title = "Design homepage mockup", Description = "Create wireframes and high-fidelity mockups for the new homepage", Priority = TaskPriority.High, Status = ProjectTaskStatus.InProgress, ProjectId = proj1.Id, AssignedToUserId = user1.Id, OrganizationId = org1Id, DueDate = DateTime.UtcNow.AddDays(7), CreatedAt = DateTime.UtcNow },
            new ProjectTask { Id = Guid.NewGuid(), Title = "Set up CI/CD pipeline", Description = "Configure GitHub Actions for automated deployments", Priority = TaskPriority.Critical, Status = ProjectTaskStatus.Todo, ProjectId = proj1.Id, AssignedToUserId = admin1.Id, OrganizationId = org1Id, DueDate = DateTime.UtcNow.AddDays(3), CreatedAt = DateTime.UtcNow },
            new ProjectTask { Id = Guid.NewGuid(), Title = "Write API documentation", Description = "Document all REST API endpoints using OpenAPI spec", Priority = TaskPriority.Medium, Status = ProjectTaskStatus.Done, ProjectId = proj1.Id, AssignedToUserId = user1.Id, OrganizationId = org1Id, CreatedAt = DateTime.UtcNow },
            new ProjectTask { Id = Guid.NewGuid(), Title = "Implement push notifications", Description = "Add Firebase push notifications for both platforms", Priority = TaskPriority.High, Status = ProjectTaskStatus.Todo, ProjectId = proj2.Id, AssignedToUserId = user1.Id, OrganizationId = org1Id, DueDate = DateTime.UtcNow.AddDays(14), CreatedAt = DateTime.UtcNow },
            new ProjectTask { Id = Guid.NewGuid(), Title = "User testing session", Description = "Conduct usability testing with 10 participants", Priority = TaskPriority.Low, Status = ProjectTaskStatus.Todo, ProjectId = proj2.Id, OrganizationId = org1Id, DueDate = DateTime.UtcNow.AddDays(21), CreatedAt = DateTime.UtcNow }
        );

        context.SaveChanges();
    }
}
