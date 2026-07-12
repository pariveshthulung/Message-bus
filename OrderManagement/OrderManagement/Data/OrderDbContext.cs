using System;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data;

public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> dbContextOptions)
        : base(dbContextOptions) { }

    public DbSet<Order> Products { get; set; }
}
