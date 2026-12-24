namespace OrdersService.Models;

//Результат оплаты заказа
public class PaymentStatusEvent
{
    public Guid OrderId { get; set; }
    public string Status { get; set; } = default!;
    public string? Reason { get; set; }
}
