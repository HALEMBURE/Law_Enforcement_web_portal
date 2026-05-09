using LawEnforcementWebPortal.Models;
using Microsoft.EntityFrameworkCore;

namespace LawEnforcementWebPortal.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Citizen> Citizens => Set<Citizen>();
    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<Complaint> Complaints => Set<Complaint>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Citizen>()
            .HasIndex(c => c.Email)
            .IsUnique();

        modelBuilder.Entity<Admin>()
            .HasIndex(a => a.Email)
            .IsUnique();

        modelBuilder.Entity<Complaint>()
            .HasIndex(c => c.ComplaintNumber)
            .IsUnique();
    }
}
