using System.Text;
using Microsoft.EntityFrameworkCore;
using PaymentsService.Data;
using RabbitMQ.Client;

namespace PaymentsService.BackgroundServices;

/// <summary>Отправляет сообщения Outbox и отмечает их после подтверждения брокером.</summary>
public class PaymentsRabbitSender : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly IConfiguration _configuration;
    private readonly ILogger<PaymentsRabbitSender> _logger;

    public PaymentsRabbitSender(IServiceProvider services, IConfiguration configuration, ILogger<PaymentsRabbitSender> logger)
    {
        _services = services; _configuration = configuration; _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken token)
    {
        var factory = new ConnectionFactory
        {
            HostName = _configuration["RabbitMq:Host"] ?? "localhost",
            UserName = _configuration["RabbitMq:UserName"] ?? "shop",
            Password = _configuration["RabbitMq:Password"] ?? "shop-demo",
            AutomaticRecoveryEnabled = false
        };

        while (!token.IsCancellationRequested)
        {
            try
            {
                await using var connection = await factory.CreateConnectionAsync(token);
                var options = new CreateChannelOptions(publisherConfirmationsEnabled: true,
                    publisherConfirmationTrackingEnabled: true);
                await using var channel = await connection.CreateChannelAsync(options, token);
                await channel.QueueDeclareAsync("payments_status_channel", true, false, false, cancellationToken: token);
                while (channel.IsOpen && !token.IsCancellationRequested)
                {
                    using var scope = _services.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<PaymentDbContext>();
                    var pending = await db.OutMessages.Where(message => !message.IsSent).Take(100).ToListAsync(token);
                    foreach (var message in pending)
                    {
                        var properties = new BasicProperties { Persistent = true, MessageId = message.Id.ToString() };
                        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
                        timeout.CancelAfter(TimeSpan.FromSeconds(10));
                        // BasicPublishAsync с publisher tracking завершается после подтверждения публикации.
                        await channel.BasicPublishAsync("", "payments_status_channel", mandatory: true, basicProperties: properties,
                            body: Encoding.UTF8.GetBytes(message.Data), cancellationToken: timeout.Token);
                        message.IsSent = true;
                        await db.SaveChangesAsync(token);
                    }

                    await Task.Delay(500, token);
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { return; }
            catch (Exception error)
            {
                _logger.LogWarning(error, "Ошибка отправки Outbox. Повтор через 3 секунды.");
                await Task.Delay(3000, token);
            }
        }
    }
}
