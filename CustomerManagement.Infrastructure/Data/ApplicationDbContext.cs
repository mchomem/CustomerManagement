using Microsoft.EntityFrameworkCore;
using CustomerManagement.Domain.Entities;
using System.Reflection;

namespace CustomerManagement.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public DbSet<Customer> Customers { get; set; }
    public DbSet<TypeAccount> TypeAccounts { get; set; }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TypeAccount>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.HasMany(e => e.Customers)
                  .WithOne(c => c.TypeAccount)
                  .HasForeignKey(c => c.TypeAccountId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Birthdate).IsRequired();
            entity.Property(e => e.Active).IsRequired();
            entity.Property(e => e.TypeAccountId).IsRequired();
        });

        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        var diamondId = Guid.NewGuid();
        var goldId = Guid.NewGuid();
        var platineId = Guid.NewGuid();
        var silverId = Guid.NewGuid();
        var ironId = Guid.NewGuid();

        modelBuilder.Entity<TypeAccount>().HasData(
            new { Id = diamondId, Name = "Diamond" },
            new { Id = goldId, Name = "Gold" },
            new { Id = platineId, Name = "Platine" },
            new { Id = silverId, Name = "Silver" },
            new { Id = ironId, Name = "Iron" }
        );
    }
}
