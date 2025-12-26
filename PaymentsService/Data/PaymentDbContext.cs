using Microsoft.EntityFrameworkCore;
using PaymentsService.Models;

namespace PaymentsService.Data;

//Таблицы, связанные с обработкой оплат
public class PaymentDbContext : DbContext
{
    public PaymentDbContext(DbContextOptions options) : base(options) { }

    public DbSet<InMessage> InMessages { get; set; } = default!;
    public DbSet<Account> Accounts { get; set; } = default!;
    public DbSet<PaymentOutMessage> OutMessages { get; set; } = default!;
}