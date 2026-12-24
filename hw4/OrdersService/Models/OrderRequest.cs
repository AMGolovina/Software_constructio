namespace OrdersService.Models;

//Запрос на создание заказа
public class OrderRequest
{
    public Guid UserId { get; set; }
    public decimal Amount { get; set; }
}
