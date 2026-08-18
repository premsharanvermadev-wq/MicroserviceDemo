namespace ProductService.Infrastructure.Persistence.Postgress
{
    using Microsoft.EntityFrameworkCore;
    using ProductService.Domain.Entity;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class ProductServiceDbContext : DbContext
    {
        public ProductServiceDbContext(DbContextOptions<ProductServiceDbContext> options)
            : base(options)
        {
        }
        // EF will populate this; keep non-nullable for nullable-reference projects.
        public DbSet<Product> Products { get; set; } = null!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(builder =>
            {
                builder.ToTable("products");
                builder.HasKey(p => p.Id);
                builder.Property(p => p.Name)
                       .HasMaxLength(100)
                       .IsRequired();
                builder.Property(p => p.Description)
                       .HasMaxLength(500);
                builder.Property(p => p.Price)
                       .IsRequired();
                builder.Property(p => p.CreatedAt)
                       .HasDefaultValueSql("now()")
                       .ValueGeneratedOnAdd();
            });
            base.OnModelCreating(modelBuilder);
        }
    }
}
