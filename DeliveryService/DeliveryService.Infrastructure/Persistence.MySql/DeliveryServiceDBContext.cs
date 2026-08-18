using Microsoft.EntityFrameworkCore;
using DeliveryService.Domain.Entities;
namespace DeliveryService.Infrastructure.Persistence.MySql
{
    /// <summary>
    /// EF Core DbContext for the DeliveryService when using MySQL.
    /// Configure the context in DI with `AddDbContext<DeliveryServiceDBContext>(options => options.UseMySql(...))`.
    /// </summary>
    public sealed class DeliveryServiceDBContext : DbContext
    {
        /// <summary>
        /// Creates a new instance of <see cref="DeliveryServiceDBContext"/>.
        /// </summary>
        /// <param name="options">The <see cref="DbContextOptions{DeliveryServiceDBContext}"/>.</param>
        public DeliveryServiceDBContext(DbContextOptions<DeliveryServiceDBContext> options)
            : base(options)
        {
        }

        // Add DbSet properties for your aggregate roots / entities.
        // Example (uncomment and replace `Delivery` with your entity type):
         public DbSet<Delivery> Deliveries { get; set; } = null!;

        /// <inheritdoc />
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure entity mappings and constraints here, for example:
            // modelBuilder.Entity<Delivery>(eb =>
            // {
            //     eb.HasKey(e => e.Id);
            //     eb.Property(e => e.CreatedAt).IsRequired();
            // });
        }
    }
}
