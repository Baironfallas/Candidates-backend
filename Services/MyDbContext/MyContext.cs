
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
    }

}
