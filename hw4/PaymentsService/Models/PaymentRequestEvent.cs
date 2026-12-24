namespace PaymentsService.Models;

public class PaymentRequestEvent
{
    public Guid OrderId { get; set; }
    public Guid UserId { get; set; }
    public decimal Sum { get; set; }
}
