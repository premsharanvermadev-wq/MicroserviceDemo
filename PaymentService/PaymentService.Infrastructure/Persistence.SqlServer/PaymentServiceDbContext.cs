namespace PaymentService.Infrastructure.Persistence.SqlServer
{
    using PaymentService.Domain;
    using Microsoft.EntityFrameworkCore;
    using PaymentService.Domain.Entitty;

    public class PaymentServiceDbContext : DbContext
    {
        public PaymentServiceDbContext(DbContextOptions<PaymentServiceDbContext> options)
            : base(options)
        {
        }

        //example dbset placeholders for future use:
        public DbSet<Payment> Payments { get; set; }
        //public DbSet<Customer> Customers { get; set; }
    }
}
