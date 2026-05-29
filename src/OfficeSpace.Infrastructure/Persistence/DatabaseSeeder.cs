using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OfficeSpace.Application.Common.Interfaces;
using OfficeSpace.Domain.Entities;
using OfficeSpace.Domain.Enums;

namespace OfficeSpace.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();

        if (!await db.Roles.AnyAsync())
        {
            db.Roles.AddRange(
                new Role { Name = RoleName.User },
                new Role { Name = RoleName.Admin });
            await db.SaveChangesAsync();
        }

        var adminRole = await db.Roles.FirstAsync(r => r.Name == RoleName.Admin);
        var userRole = await db.Roles.FirstAsync(r => r.Name == RoleName.User);

        if (!await db.Users.AnyAsync(u => u.Email == "admin@admin.org"))
        {
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
            var admin = new User
            {
                Id = Guid.NewGuid(),
                Email = "admin@admin.org",
                FullName = "System Admin",
                PasswordHash = hasher.Hash("Admin123"),
                CreatedAt = DateTime.UtcNow
            };
            db.Users.Add(admin);
            db.UserRoles.Add(new UserRole { UserId = admin.Id, RoleId = adminRole.Id });
            await db.SaveChangesAsync();
        }

        if (!await db.Offices.AnyAsync())
        {
            var office = new Office
            {
                Id = Guid.NewGuid(),
                Name = "HQ — Floor 3",
                Address = "Moscow st. 1",
                Floor = 3
            };
            db.Offices.Add(office);
            db.Resources.AddRange(
                new Resource { Id = Guid.NewGuid(), Name = "Desk A-01", Type = ResourceType.Desk, OfficeId = office.Id },
                new Resource { Id = Guid.NewGuid(), Name = "Desk A-02", Type = ResourceType.Desk, OfficeId = office.Id },
                new Resource { Id = Guid.NewGuid(), Name = "Meeting Room Orion", Type = ResourceType.MeetingRoom, OfficeId = office.Id },
                new Resource { Id = Guid.NewGuid(), Name = "MacBook Pro (test)", Type = ResourceType.Device, OfficeId = office.Id });
            await db.SaveChangesAsync();
        }

        if (!await db.Users.AnyAsync(u => u.Email == "user@user.org"))
        {
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
            var demo = new User
            {
                Id = Guid.NewGuid(),
                Email = "user@user.org",
                FullName = "Demo User",
                PasswordHash = hasher.Hash("User123!"),
                CreatedAt = DateTime.UtcNow
            };
            db.Users.Add(demo);
            db.UserRoles.Add(new UserRole { UserId = demo.Id, RoleId = userRole.Id });
            await db.SaveChangesAsync();
        }
    }
}
