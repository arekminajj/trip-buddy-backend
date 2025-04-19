using tripbuddy.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : IdentityDbContext<User>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    { }

    public DbSet<Trip> Trips { get; set; }
    public DbSet<Location> Locations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User owns many Trips
        modelBuilder.Entity<User>()
            .HasMany(u => u.Trips)
            .WithOne(t => t.Owner)
            .HasForeignKey(t => t.OwnerId)
            .HasPrincipalKey(u => u.Id);

        // Many-to-Many: Trip - Members
        modelBuilder.Entity<Trip>()
            .HasMany(t => t.Members)
            .WithMany();
    }
}