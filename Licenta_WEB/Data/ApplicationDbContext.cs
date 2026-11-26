
using Microsoft.EntityFrameworkCore;
using Licenta_WEB.Domain.Entities;

namespace Licenta_WEB.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    { }

    public DbSet<User> Users { get; set; }
    public DbSet<Destination> Destinations { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Activity> Activities { get; set; }
    public DbSet<AccessibilityInfo> AccessibilityInfos { get; set; }
    public DbSet<UserPreferences> UserPreferences { get; set; }
    public DbSet<Recommendation> Recommendations { get; set; }
    public DbSet<Vacation> Vacations { get; set; }
    public DbSet<VacationStop> VacationStops { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Table names
        modelBuilder.Entity<User>().ToTable("User");
        modelBuilder.Entity<Destination>().ToTable("Destination");
        modelBuilder.Entity<Category>().ToTable("Category");
        modelBuilder.Entity<Activity>().ToTable("Activity");
        modelBuilder.Entity<AccessibilityInfo>().ToTable("AccessibilityInfo");
        modelBuilder.Entity<UserPreferences>().ToTable("UserPreferences");
        modelBuilder.Entity<Recommendation>().ToTable("Recommendation");
        modelBuilder.Entity<Vacation>().ToTable("Vacation");
        modelBuilder.Entity<VacationStop>().ToTable("VacationStop");

        // User
        modelBuilder.Entity<User>()
            .Property(u => u.role)
            .HasColumnName("role")
            .HasConversion<string>();

        modelBuilder.Entity<User>()
            .HasOne(u => u.Preferences)
            .WithOne(p => p.User)
            .HasForeignKey<UserPreferences>(p => p.UserId);

        modelBuilder.Entity<User>()
            .HasMany(u => u.Vacations)
            .WithOne(v => v.User)
            .HasForeignKey(v => v.UserId);

        // Destination and Category
        modelBuilder.Entity<Destination>()
            .HasOne(d => d.Category)
            .WithMany(c => c.Destinations)
            .HasForeignKey(d => d.CategoryId);

        // Destination and Activity
        modelBuilder.Entity<Destination>()
            .HasMany(d => d.Activities)
            .WithOne(a => a.Destination)
            .HasForeignKey(a => a.DestinationId);

        // Destination and AccessibilityInfo (one-to-one)
        modelBuilder.Entity<Destination>()
            .HasOne(d => d.AccessibilityInfo)
            .WithOne(a => a.Destination)
            .HasForeignKey<AccessibilityInfo>(a => a.DestinationId)
            .IsRequired();

        // Recommendation
        modelBuilder.Entity<Recommendation>()
            .HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId);

        modelBuilder.Entity<Recommendation>()
            .HasOne(r => r.Destination)
            .WithMany()
            .HasForeignKey(r => r.DestinationId);

        // Vacation
        modelBuilder.Entity<Vacation>()
            .Property(v => v.Status)
            .HasConversion<string>();

        modelBuilder.Entity<Vacation>()
            .HasMany(v => v.Stops)
            .WithOne(s => s.Vacation)
            .HasForeignKey(s => s.VacationId);

        // VacationStop
        modelBuilder.Entity<VacationStop>()
            .HasOne(s => s.Destination)
            .WithMany(d => d.VacationStops)
            .HasForeignKey(s => s.DestinationId);
    }
}
