
using Entities;
using Microsoft.EntityFrameworkCore; 
namespace Services.MyDbContext;

public class MyContext : DbContext
{
    public MyContext(DbContextOptions<MyContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Company> Companies { get; set; }
    public DbSet<Hability> Habilities { get; set; }
    public DbSet<JobOffer> JobOffers { get; set; }
    public DbSet<UserHability> UserHabilities { get; set; }
    public DbSet<UserJobOffer> UserJobOffers { get; set; }
    public DbSet<JobOfferHability> JobOfferHabilities { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasKey(c => c.UserId);

        modelBuilder.Entity<Role>()
            .HasKey(r => r.RoleId);

        modelBuilder.Entity<User>()
            .HasOne(c => c.Role)
            .WithMany(r => r.users)
            .HasForeignKey(c => c.RoleId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Role>().HasData(
            new Role { RoleId = 1, Name = "Candidates" }
        );

       modelBuilder.Entity<Hability>().HasData(
            new Hability { HabilityId = 1, Name = "C#" },
            new Hability { HabilityId = 2, Name = "JavaScript" },
            new Hability { HabilityId = 3, Name = "SQL" },
            new Hability { HabilityId = 4, Name = "HTML" },
            new Hability { HabilityId = 5, Name = "CSS" },
            new Hability { HabilityId = 6, Name = "Python" },
            new Hability { HabilityId = 7, Name = "Java" },
            new Hability { HabilityId = 8, Name = "PHP" },
            new Hability { HabilityId = 9, Name = "Ruby" },
            new Hability { HabilityId = 10, Name = "C++" }
        );

        // User <-> Hability
        modelBuilder.Entity<UserHability>()
       .HasKey(uh => new { uh.UserId, uh.HabilityId });

        modelBuilder.Entity<UserHability>()
            .HasOne(uh => uh.User)
            .WithMany(u => u.UserHabilities)
            .HasForeignKey(uh => uh.UserId);

        modelBuilder.Entity<UserHability>()
            .HasOne(uh => uh.Hability)
            .WithMany(h => h.UserHabilities)
            .HasForeignKey(uh => uh.HabilityId);

            

        // User <-> JobOffer
        modelBuilder.Entity<UserJobOffer>()
        .HasKey(uj => new { uj.UserId, uj.JobOfferId });

        modelBuilder.Entity<UserJobOffer>()
            .HasOne(uj => uj.User)
            .WithMany(u => u.UserJobOffers)
            .HasForeignKey(uj => uj.UserId);

        modelBuilder.Entity<UserJobOffer>()
            .HasOne(uj => uj.JobOffer)
            .WithMany(j => j.UserJobOffers)
            .HasForeignKey(uj => uj.JobOfferId);


        // JobOffer <-> Hability
        modelBuilder.Entity<JobOfferHability>()
            .HasKey(jh => new { jh.JobOfferId, jh.HabilityId });

        modelBuilder.Entity<JobOfferHability>()
            .HasOne(jh => jh.JobOffer)
            .WithMany(j => j.JobOfferHabilities)
            .HasForeignKey(jh => jh.JobOfferId);

        modelBuilder.Entity<JobOfferHability>()
            .HasOne(jh => jh.Hability)
            .WithMany(h => h.JobOfferHabilities)
            .HasForeignKey(jh => jh.HabilityId);


        // JobOffer -> Company (relación N:1)
        modelBuilder.Entity<JobOffer>()
            .HasOne(j => j.Companies)
            .WithMany(c => c.JobOffers)
            .HasForeignKey(j => j.CompanyId);

    }

}
