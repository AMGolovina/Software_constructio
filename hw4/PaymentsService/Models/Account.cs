namespace PaymentsService.Models;

//Баланс конкретного пользователя
public class Account
{
    public Guid UserId { get; set; }
    public decimal Balance { get; set; }
}
