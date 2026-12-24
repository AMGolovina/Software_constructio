using Microsoft.EntityFrameworkCore;
using OrdersService.Models;

namespace OrdersService.Data;

public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options) { }
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OutMessage> OutMessages => Set<OutMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Order>().Property(order => order.Amount).HasPrecision(18, 2);
        builder.Entity<Order>().HasIndex(order => order.UserId);
        builder.Entity<OutMessage>().HasIndex(message => message.IsSent);
    }
}
