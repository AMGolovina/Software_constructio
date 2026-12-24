namespace PaymentsService.Models;

//Факт обработки заказа
public class InMessage
{
    public Guid Id { get; set; }
    public DateTime ProcessedDate { get; set; } = DateTime.UtcNow;
}
