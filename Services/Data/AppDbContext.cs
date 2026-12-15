using Entities;
using Microsoft.EntityFrameworkCore;

namespace Services.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<JobOffer> JobOffers => Set<JobOffer>();
    public DbSet<UserSkill> UserSkills => Set<UserSkill>();
    public DbSet<UserJobOffer> UserJobOffers => Set<UserJobOffer>();
    public DbSet<JobOfferSkill> JobOfferSkills => Set<JobOfferSkill>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Role>().HasData(
            new Role { RoleId = Role.CandidateId, Name = "Candidates" },
            new Role { RoleId = Role.AdminId, Name = Role.Admin }
        );

        modelBuilder.Entity<Skill>().HasData(
            new Skill { SkillId = 1, Name = "C#" },
            new Skill { SkillId = 2, Name = "JavaScript" },
            new Skill { SkillId = 3, Name = "SQL" },
            new Skill { SkillId = 4, Name = "HTML" },
            new Skill { SkillId = 5, Name = "CSS" },
            new Skill { SkillId = 6, Name = "Python" },
            new Skill { SkillId = 7, Name = "Java" },
            new Skill { SkillId = 8, Name = "PHP" },
            new Skill { SkillId = 9, Name = "Ruby" },
            new Skill { SkillId = 10, Name = "C++" }
        );

        modelBuilder.Entity<UserSkill>()
            .HasKey(us => new { us.UserId, us.SkillId });

        modelBuilder.Entity<UserJobOffer>()
            .HasKey(uj => new { uj.UserId, uj.JobOfferId });

        modelBuilder.Entity<JobOfferSkill>()
            .HasKey(js => new { js.JobOfferId, js.SkillId });

        modelBuilder.Entity<JobOffer>()
            .HasOne(j => j.Company)
            .WithMany(c => c.JobOffers)
            .HasForeignKey(j => j.CompanyId);
    }
}
