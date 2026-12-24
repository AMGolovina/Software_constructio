namespace OrdersService.Models;

//Запись в бд для отправки в RabbitMQ
public class OutMessage
{
    public Guid Id { get; set; }
    public string Data { get; set; } = string.Empty;
    public bool IsSent { get; set; }
}
