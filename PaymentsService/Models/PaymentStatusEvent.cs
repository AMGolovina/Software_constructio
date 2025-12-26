namespace PaymentsService.Models;

//Событие-результат оплаты
public class PaymentStatusEvent
{
    public Guid OrderId { get; set; }
    public string Status { get; set; } = default!; 
    public string? Reason { get; set; }
}