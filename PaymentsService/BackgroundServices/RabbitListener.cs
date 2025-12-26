using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PaymentsService.Data;
using PaymentsService.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace PaymentsService.BackgroundServices;

//Логика оплаты
public class RabbitListener : BackgroundService
{
    private readonly IServiceProvider _sp;

    public RabbitListener(IServiceProvider sp)
    {
        _sp = sp;
    }

    protected override async Task ExecuteAsync(CancellationToken token)
    {
        var factory = new ConnectionFactory
        {
            HostName = "rabbitmq",
            UserName = "guest",
            Password = "guest"
        };

        IConnection? connection = null;
        while (connection == null && !token.IsCancellationRequested)
        {
            try
            {
                connection = await factory.CreateConnectionAsync(token);
            }
            catch
            {
                await Task.Delay(3000, token);
            }
        }

        using var channel = await connection!.CreateChannelAsync(cancellationToken: token);

        await channel.QueueDeclareAsync(
            queue: "orders_channel",
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: token
        );

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, args) =>
        {
            var rawJson = Encoding.UTF8.GetString(args.Body.ToArray());

            JsonDocument doc;
            try
            {
                doc = JsonDocument.Parse(rawJson);
            }
            catch
            {
                return;
            }

            var orderId = Guid.Parse(doc.RootElement.GetProperty("orderId").GetString()!);
            var userId = Guid.Parse(doc.RootElement.GetProperty("userId").GetString()!);
            var sum = doc.RootElement.GetProperty("sum").GetDecimal();

            using var scope = _sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<PaymentDbContext>();

            await using var tr = await db.Database.BeginTransactionAsync(token);

            var alreadyProcessed = await db.InMessages.AnyAsync(x => x.Id == orderId, token);
            if (alreadyProcessed)
            {
                Console.WriteLine($"[SKIP] Duplicate order {orderId}");
                await tr.RollbackAsync(token);
                return;
            }

            Console.WriteLine($"[PAY] Processing order: {orderId}");

            db.InMessages.Add(new InMessage { Id = orderId });
            await db.SaveChangesAsync(token);

            var acc = await db.Accounts.FirstOrDefaultAsync(a => a.UserId == userId, token);

            PaymentStatusEvent evt;

            if (acc == null)
            {
                evt = new PaymentStatusEvent
                {
                    OrderId = orderId,
                    Status = "Fail",
                    Reason = "NoAccount"
                };
            }
            else if (acc.Balance < sum)
            {
                evt = new PaymentStatusEvent
                {
                    OrderId = orderId,
                    Status = "Fail",
                    Reason = "NotEnoughMoney"
                };
            }
            else
            {
                acc.Balance -= sum;

                evt = new PaymentStatusEvent
                {
                    OrderId = orderId,
                    Status = "Success"
                };
            }

            db.OutMessages.Add(new PaymentOutMessage
            {
                Id = Guid.NewGuid(),
                Data = JsonSerializer.Serialize(evt),
                IsSent = false
            });

            await db.SaveChangesAsync(token);
            await tr.CommitAsync(token);
        };

        await channel.BasicConsumeAsync(
            queue: "orders_channel",
            autoAck: true,
            consumer: consumer,
            cancellationToken: token
        );

        await Task.Delay(Timeout.Infinite, token);
    }
}

