namespace PaymentsService.Models;

//Outbox-сообщение
public class PaymentOutMessage
{
    public Guid Id { get; set; }
    public string Data { get; set; } = default!;
    public bool IsSent { get; set; }
}
