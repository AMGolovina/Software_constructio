using Microsoft.EntityFrameworkCore;
using PaymentsService.Data;
using PaymentsService.Models;
using System.Text.Json;

namespace PaymentsService.Services;

/// <summary>Идемпотентная обработка заказа: Inbox, списание и Outbox в единой транзакции.</summary>
public class PaymentProcessor
{
    private readonly PaymentDbContext _db;
    public PaymentProcessor(PaymentDbContext db) => _db = db;

    public async Task ProcessAsync(PaymentRequestEvent request, CancellationToken token)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(token);
        // ON CONFLICT блокирует повторную обработку даже при нескольких экземплярах сервиса.
        int inserted = await _db.Database.ExecuteSqlInterpolatedAsync(
            $"""INSERT INTO "InMessages" ("Id", "ProcessedDate") VALUES ({request.OrderId}, {DateTime.UtcNow}) ON CONFLICT ("Id") DO NOTHING""", token);
        if (inserted == 0)
        {
            await transaction.CommitAsync(token);
            return;
        }

        // Атомарное условное списание: проверка остатка и обновление происходят в одной SQL-команде.
        int debited = await _db.Accounts.Where(account => account.UserId == request.UserId && account.Balance >= request.Sum)
            .ExecuteUpdateAsync(update => update.SetProperty(account => account.Balance, account => account.Balance - request.Sum), token);

        string? reason = debited != 0 ? null
            : await _db.Accounts.AnyAsync(account => account.UserId == request.UserId, token) ? "NotEnoughMoney" : "NoAccount";

        _db.OutMessages.Add(new PaymentOutMessage
        {
            Id = Guid.NewGuid(),
            Data = JsonSerializer.Serialize(new PaymentStatusEvent
            {
                OrderId = request.OrderId,
                Status = reason == null ? "Success" : "Fail",
                Reason = reason
            }),
            IsSent = false
        });

        await _db.SaveChangesAsync(token);
        await transaction.CommitAsync(token);
    }
}
