using Microsoft.EntityFrameworkCore;
using NetSense.Core.Entities;

namespace NetSense.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<NetworkTarget> NetworkTargets => Set<NetworkTarget>();
    public DbSet<MetricSnapshot> MetricSnapshots => Set<MetricSnapshot>();
    public DbSet<Alert> Alerts => Set<Alert>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(u => u.Id);
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Username).HasMaxLength(50).IsRequired();
            e.Property(u => u.Email).HasMaxLength(256).IsRequired();
        });

        modelBuilder.Entity<NetworkTarget>(e =>
        {
            e.HasKey(t => t.Id);
            e.Property(t => t.Name).HasMaxLength(100).IsRequired();
            e.Property(t => t.Host).HasMaxLength(500).IsRequired();
            e.HasOne(t => t.Owner)
             .WithMany(u => u.Targets)
             .HasForeignKey(t => t.OwnerId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<MetricSnapshot>(e =>
        {
            e.HasKey(m => m.Id);
            e.HasIndex(m => new { m.TargetId, m.Timestamp });
            e.HasOne(m => m.Target)
             .WithMany(t => t.Metrics)
             .HasForeignKey(m => m.TargetId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Alert>(e =>
        {
            e.HasKey(a => a.Id);
            e.HasIndex(a => new { a.TargetId, a.Status });
            e.Property(a => a.Message).HasMaxLength(500);
            e.HasOne(a => a.Target)
             .WithMany(t => t.Alerts)
             .HasForeignKey(a => a.TargetId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
