using Microsoft.EntityFrameworkCore;
using UserService.Domain.Entities;

namespace userservice.infrastructure.persistence;

public class UserServiceDbContext : DbContext
{
    public UserServiceDbContext(DbContextOptions<UserServiceDbContext> options)
        : base(options)
    {
    }

    // EF will populate this; keep non-nullable for nullable-reference projects.
    public DbSet<User> Users { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(builder =>
        {
            builder.ToTable("users");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.FirstName)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(u => u.LastName)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(u => u.Email)
                   .HasMaxLength(255)
                   .IsRequired();

            builder.HasIndex(u => u.Email)
                   .IsUnique();

            // Persist CreatedAt as DB-generated default (Postgres now()) and set as generated on add
            builder.Property(u => u.CreatedAt)
                   .HasDefaultValueSql("now()")
                   .ValueGeneratedOnAdd();
        });

        base.OnModelCreating(modelBuilder);
    }
}