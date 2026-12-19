using Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Services.Data;

namespace ApiCandidates.Infrastructure;

public static class DbInitializer
{
    // Applies pending migrations, seeds sample companies/job offers and creates the admin user
    // from configuration (Admin:Email / Admin:Password).
    // Credentials come from user-secrets or environment variables, never from source control.
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration config)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();

        await context.Database.MigrateAsync();
        await SeedSampleDataAsync(context, logger);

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

    // Sample companies and job offers so a fresh database has something to browse.
    // Skill ids match the ones seeded with HasData in AppDbContext. Runs only on an empty Companies table.
    private static async Task SeedSampleDataAsync(AppDbContext context, ILogger logger)
    {
        if (await context.Companies.AnyAsync())
            return;

        var techNova = new Company { Name = "TechNova Solutions", Website = "https://technova.example.com", Email = "jobs@technova.example.com" };
        var dataBridge = new Company { Name = "DataBridge Analytics", Website = "https://databridge.example.com", Email = "talent@databridge.example.com" };
        var pixelForge = new Company { Name = "PixelForge Studio", Website = "https://pixelforge.example.com", Email = "careers@pixelforge.example.com" };

        context.JobOffers.AddRange(
            Offer(techNova, "Junior .NET Developer", "Desarrollo de APIs REST con ASP.NET Core y Entity Framework.", 1, 3),
            Offer(techNova, "Full Stack Developer", "Aplicaciones web con React en el frontend y .NET en el backend.", 1, 2, 4, 5),
            Offer(dataBridge, "Data Analyst", "Análisis de datos y construcción de reportes con SQL y Python.", 3, 6),
            Offer(dataBridge, "Backend Developer Java", "Mantenimiento de microservicios en Java con bases de datos relacionales.", 7, 3),
            Offer(pixelForge, "Frontend Developer", "Maquetación de interfaces accesibles y responsivas.", 2, 4, 5),
            Offer(pixelForge, "Web Developer PHP", "Desarrollo y mantenimiento de sitios web con PHP y MySQL.", 8, 3, 4),
            Offer(pixelForge, "Game Programmer", "Programación de lógica de juego y herramientas internas en C++.", 10)
        );

        await context.SaveChangesAsync();
        logger.LogInformation("Sample companies and job offers created.");
    }

    private static JobOffer Offer(Company company, string position, string description, params int[] skillIds) => new()
    {
        Company = company,
        Position = position,
        Description = description,
        JobOfferSkills = skillIds.Select(id => new JobOfferSkill { SkillId = id }).ToList()
    };
}
