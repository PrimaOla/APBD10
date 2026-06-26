using APBD10.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace APBD10.Data;

public static class AdminSeeder
{
    public const string AdminEmail = "admin@example.local";
    public const string LocalAdminPassword = "Admin12345!";

    public static async Task SeedAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await dbContext.Database.MigrateAsync();

        var admin = await dbContext.AppUsers
            .SingleOrDefaultAsync(user => user.Email == AdminEmail);

        if (admin is not null)
        {
            return;
        }

        admin = new AppUser
        {
            Email = AdminEmail,
            PasswordHash = string.Empty,
            Role = UserRoles.Admin,
            CreatedAt = DateTime.UtcNow
        };

        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<AppUser>>();
        admin.PasswordHash = hasher.HashPassword(admin, LocalAdminPassword);

        dbContext.AppUsers.Add(admin);
        await dbContext.SaveChangesAsync();
    }
}
