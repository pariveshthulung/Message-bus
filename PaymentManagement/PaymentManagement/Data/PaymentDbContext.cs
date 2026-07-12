using Microsoft.EntityFrameworkCore;

namespace PaymentManagement.Data;

public class PaymentDbContext : DbContext
{
    public PaymentDbContext(DbContextOptions<PaymentDbContext> dbContextOptions)
        : base(dbContextOptions) { }

    public DbSet<Payment> Products { get; set; }
}
