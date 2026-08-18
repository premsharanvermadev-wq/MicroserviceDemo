namespace OrderService.Infrastructure.Persistence.SqlServer
{
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using InventoryService.Domain.Entities;
    public class OrderServiceDbContext:DbContext
    {
        public OrderServiceDbContext(DbContextOptions<OrderServiceDbContext> options) : base(options)
        { 
        }
        
        public DbSet<InventoryItem> InventoryItems { get; set; }

    }
}
