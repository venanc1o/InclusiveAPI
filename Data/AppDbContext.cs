using InclusiveCode.API.Models;
using Microsoft.EntityFrameworkCore;

namespace InclusiveCode.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<User>()
            .Property(u => u.Nome)
            .HasMaxLength(120);

        modelBuilder.Entity<User>()
            .Property(u => u.Email)
            .HasMaxLength(180);
    }
}