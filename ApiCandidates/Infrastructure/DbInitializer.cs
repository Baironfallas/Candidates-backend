using Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Services.Data;

namespace ApiCandidates.Infrastructure;

public static class DbInitializer
{
    // Applies pending migrations and creates the admin user from configuration (Admin:Email / Admin:Password).
    // Credentials come from user-secrets or environment variables, never from source control.
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration config)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();

        await context.Database.MigrateAsync();

        var email = config["Admin:Email"]?.Trim().ToLowerInvariant();
        var password = config["Admin:Password"];
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            logger.LogInformation("Admin:Email / Admin:Password not configured; skipping admin seed.");
            return;
        }

        if (await context.Users.AnyAsync(u => u.Email == email))
            return;

        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
        var admin = new User
        {
            Name = "Admin",
            Surname = "System",
            Email = email,
            RoleId = Role.AdminId
        };
        admin.PasswordHash = hasher.HashPassword(admin, password);

        context.Users.Add(admin);
        await context.SaveChangesAsync();
        logger.LogInformation("Admin user {Email} created.", email);
    }
}
