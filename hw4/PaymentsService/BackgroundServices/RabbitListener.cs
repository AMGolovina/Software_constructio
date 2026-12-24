using System.Text.Json;
using PaymentsService.Models;
using PaymentsService.Services;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace PaymentsService.BackgroundServices;

/// <summary>Получает заказы и подтверждает доставку только после завершения транзакции.</summary>
public class RabbitListener : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly IConfiguration _configuration;
    private readonly ILogger<RabbitListener> _logger;

    public RabbitListener(IServiceProvider services, IConfiguration configuration, ILogger<RabbitListener> logger)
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
                await channel.QueueDeclareAsync("orders_channel", true, false, false, cancellationToken: token);
                await channel.BasicQosAsync(0, 1, false, token);
                var consumer = new AsyncEventingBasicConsumer(channel);
                consumer.ReceivedAsync += async (_, delivery) =>
                {
                    try
                    {
                        var request = JsonSerializer.Deserialize<PaymentRequestEvent>(delivery.Body.Span,
                            new JsonSerializerOptions(JsonSerializerDefaults.Web));
                        if (request == null || request.OrderId == Guid.Empty || request.UserId == Guid.Empty ||
                            request.Sum <= 0 || request.Sum > 9999999999999999.99m || decimal.Round(request.Sum, 2) != request.Sum)
                            throw new JsonException("Некорректное событие заказа.");

                        using var scope = _services.CreateScope();
                        await scope.ServiceProvider.GetRequiredService<PaymentProcessor>().ProcessAsync(request, token);
                        await channel.BasicAckAsync(delivery.DeliveryTag, false, token);
                    }
                    catch (JsonException error)
                    {
                        _logger.LogWarning(error, "Некорректное сообщение заказа.");
                        if (channel.IsOpen) await channel.BasicRejectAsync(delivery.DeliveryTag, false, token);
                    }
                    catch (OperationCanceledException) when (token.IsCancellationRequested) { }
                    catch (Exception error)
                    {
                        _logger.LogError(error, "Ошибка обработки заказа. Сообщение будет доставлено повторно.");
                        await Task.Delay(1000, token);
                        if (channel.IsOpen) await channel.BasicNackAsync(delivery.DeliveryTag, false, true, token);
                    }
                };
                await channel.BasicConsumeAsync("orders_channel", autoAck: false, consumer: consumer, cancellationToken: token);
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
