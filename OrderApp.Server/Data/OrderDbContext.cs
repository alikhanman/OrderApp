using Microsoft.EntityFrameworkCore;
using OrderApp.Server.Models;

namespace OrderApp.Server.Data;

public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options) { }

    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(e =>
        {
            e.Property(o => o.CustomerEmail).IsRequired().HasMaxLength(256);
            e.Property(o => o.Total).HasPrecision(18, 2);
        });
    }
}