using Microsoft.EntityFrameworkCore;
using OrdersService.Models;

namespace OrdersService.Data;

//Таблицы для заказов и outmessage
public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options) { }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OutMessage> OutMessages { get; set; }
}