using Microsoft.EntityFrameworkCore;
using TeknikServis.Entities;

namespace TeknikServis.DataAccess;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {        
    }
    
    public DbSet<User> Users => Set<User>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<SparePart> SpareParts => Set<SparePart>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
        .HasIndex(u => u.Email)
        .IsUnique();

        modelBuilder.Entity<SparePart>()
        .Property(p => p.UnitPrice)
        .HasPrecision(18, 2);

        modelBuilder.Entity<Ticket>()
        .Property(t => t.ServiceFee)
        .HasPrecision(18, 2);
    }
}