using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OrdersService.Data;
using OrdersService.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace OrdersService.BackgroundServices;

/// <summary>Получает результаты оплаты и обновляет ожидающий заказ, не меняя терминальный статус повторно.</summary>
public class PaymentStatusListener : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly IConfiguration _configuration;
    private readonly ILogger<PaymentStatusListener> _logger;

    public PaymentStatusListener(IServiceProvider services, IConfiguration configuration, ILogger<PaymentStatusListener> logger)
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
                await using var channel = await connection.CreateChannelAsync(cancellationToken: token);
                await channel.QueueDeclareAsync("payments_status_channel", true, false, false, cancellationToken: token);
                await channel.BasicQosAsync(0, 1, false, token);
                var consumer = new AsyncEventingBasicConsumer(channel);
                consumer.ReceivedAsync += async (_, delivery) =>
                {
                    try
                    {
                        var evt = JsonSerializer.Deserialize<PaymentStatusEvent>(delivery.Body.Span,
                            new JsonSerializerOptions(JsonSerializerDefaults.Web));
                        if (evt == null || evt.OrderId == Guid.Empty || evt.Status is not ("Success" or "Fail"))
                            throw new JsonException("Некорректный результат оплаты.");

                        using var scope = _services.CreateScope();
                        var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
                        string status = evt.Status == "Success" ? "Paid" : "Failed";
                        string? reason = evt.Status == "Fail" ? evt.Reason : null;
                        int updated = await db.Orders.Where(order => order.Id == evt.OrderId && order.Status == "Created")
                            .ExecuteUpdateAsync(update => update.SetProperty(order => order.Status, status)
                                .SetProperty(order => order.FailReason, reason), token);
                        if (updated == 0 && !await db.Orders.AnyAsync(order => order.Id == evt.OrderId, token))
                            throw new JsonException("Заказ для результата оплаты не найден.");
                        await channel.BasicAckAsync(delivery.DeliveryTag, false, token);
                    }
                    catch (JsonException error)
                    {
                        _logger.LogWarning(error, "Некорректное сообщение результата оплаты.");
                        if (channel.IsOpen) await channel.BasicRejectAsync(delivery.DeliveryTag, false, token);
                    }
                    catch (OperationCanceledException) when (token.IsCancellationRequested) { }
                    catch (Exception error)
                    {
                        _logger.LogError(error, "Ошибка обновления заказа.");
                        await Task.Delay(1000, token);
                        if (channel.IsOpen) await channel.BasicNackAsync(delivery.DeliveryTag, false, true, token);
                    }
                };
                await channel.BasicConsumeAsync("payments_status_channel", autoAck: false, consumer: consumer, cancellationToken: token);
                while (connection.IsOpen && channel.IsOpen && !token.IsCancellationRequested)
                    await Task.Delay(500, token);
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { return; }
            catch (Exception error)
            {
                _logger.LogWarning(error, "Соединение с RabbitMQ недоступно, повтор через 3 секунды.");
                await Task.Delay(3000, token);
            }
        }
    }
}
