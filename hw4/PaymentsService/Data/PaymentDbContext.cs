using Microsoft.EntityFrameworkCore;
using PaymentsService.Models;

namespace PaymentsService.Data;

public class PaymentDbContext : DbContext
{
    public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options) { }
    public DbSet<InMessage> InMessages => Set<InMessage>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<PaymentOutMessage> OutMessages => Set<PaymentOutMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Account>().HasKey(account => account.UserId);
        builder.Entity<Account>().Property(account => account.Balance).HasPrecision(18, 2);
        builder.Entity<Account>().ToTable(table => table.HasCheckConstraint("CK_Account_Balance", "\"Balance\" >= 0"));
        builder.Entity<PaymentOutMessage>().HasIndex(message => message.IsSent);
    }
}
