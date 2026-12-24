namespace OrdersService.Models;

//Сущность для бд
public class Order
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string Status { get; set; } = "Created";
    public string? FailReason { get; set; }
}
