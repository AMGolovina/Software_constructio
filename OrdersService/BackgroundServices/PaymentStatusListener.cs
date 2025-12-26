using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OrdersService.Data;
using OrdersService.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace OrdersService.BackgroundServices;

//Фоновый сервис слушает очередь статусов оплаты из RabbitMQ и обновляет соответствующий заказ в БД
public class PaymentStatusListener : BackgroundService
{
    private readonly IServiceProvider _sp;

    public PaymentStatusListener(IServiceProvider sp) => _sp = sp;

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
            try { connection = await factory.CreateConnectionAsync(token); }
            catch { await Task.Delay(3000, token); }
        }

        using var channel = await connection!.CreateChannelAsync(cancellationToken: token);
        await channel.QueueDeclareAsync("payments_status_channel", durable: true, exclusive: false, autoDelete: false, cancellationToken: token);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (_, args) =>
        {
            var raw = Encoding.UTF8.GetString(args.Body.ToArray());
            var evt = JsonSerializer.Deserialize<PaymentStatusEvent>(raw);

            if (evt == null) return;

            using var scope = _sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();

            var order = await db.Orders.FirstOrDefaultAsync(o => o.Id == evt.OrderId, token);
            if (order != null)
            {
                order.Status = evt.Status == "Success" ? "Paid" : "Failed";
                order.FailReason = evt.Status == "Fail" ? evt.Reason : null;
                await db.SaveChangesAsync(token);
            }
        };

        await channel.BasicConsumeAsync("payments_status_channel", autoAck: true, consumer: consumer, cancellationToken: token);
        await Task.Delay(Timeout.Infinite, token);
    }
}
