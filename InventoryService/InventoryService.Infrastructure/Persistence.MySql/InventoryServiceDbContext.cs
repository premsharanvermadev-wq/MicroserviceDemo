using InventoryService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Infrastructure.Persistence.MySql;

public class InventoryDbContext : DbContext
{
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options)
    {
    }

    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<InventoryItem>(entity =>
        {
            entity.ToTable("inventory_items");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                  .HasColumnName("id");

            entity.Property(e => e.Sku)
                  .HasColumnName("sku")
                  .HasMaxLength(64)
                  .IsRequired();

            entity.HasIndex(e => e.Sku)
                  .IsUnique();

            entity.Property(e => e.Name)
                  .HasColumnName("name")
                  .HasMaxLength(255)
                  .IsRequired();

            entity.Property(e => e.Description)
                  .HasColumnName("description")
                  .HasMaxLength(1000);

            entity.Property(e => e.QuantityAvailable)
                  .HasColumnName("quantity_available")
                  .HasDefaultValue(0);

            entity.Property(e => e.ReservedQuantity)
                  .HasColumnName("reserved_quantity")
                  .HasDefaultValue(0);

            entity.Property(e => e.UnitPrice)
                  .HasColumnName("unit_price")
                  .HasPrecision(18, 2);

            entity.Property(e => e.CreatedAt)
                  .HasColumnName("created_at")
                  .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(e => e.UpdatedAt)
                  .HasColumnName("updated_at")
                  .ValueGeneratedOnUpdate();
        });
    }
}