using System.Text;
using Microsoft.EntityFrameworkCore;
using OrdersService.Data;
using RabbitMQ.Client;

namespace OrdersService.BackgroundServices;

//Периодически читает из БД неотправленные OutMessages
public class RabbitSender : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;

    public RabbitSender(IServiceProvider sp)
    {
        _serviceProvider = sp;
    }

    protected override async Task ExecuteAsync(CancellationToken token)
    {
        var factory = new ConnectionFactory() 
        { 
            HostName = "rabbitmq", 
            UserName = "guest", 
            Password = "guest" 
        };

        IConnection connection = null;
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
        await channel.QueueDeclareAsync(queue: "orders_channel", durable: true, exclusive: false, autoDelete: false, cancellationToken: token);

        while (!token.IsCancellationRequested)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
                
                var pending = await db.OutMessages
                    .Where(x => !x.IsSent)
                    .ToListAsync(token);

                foreach (var msg in pending)
                {
                    var body = Encoding.UTF8.GetBytes(msg.Data);
                    
                    await channel.BasicPublishAsync(exchange: "", routingKey: "orders_channel", body: body, cancellationToken: token);
                    
                    msg.IsSent = true;
                }

                if (pending.Count > 0) 
                    await db.SaveChangesAsync(token);
            }
            
            await Task.Delay(1000, token);
        }
    }
}
