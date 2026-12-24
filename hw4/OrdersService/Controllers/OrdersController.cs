using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrdersService.Data;
using OrdersService.Models;

namespace OrdersService.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly OrderDbContext _context;
    public OrdersController(OrderDbContext context) => _context = context;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] OrderRequest request, CancellationToken token)
    {
        if (request.UserId == Guid.Empty || request.Amount <= 0 ||
            request.Amount > 9999999999999999.99m || decimal.Round(request.Amount, 2) != request.Amount)
            return BadRequest("Нужны userId и положительная сумма с точностью до копеек.");

        var order = new Order { Id = Guid.NewGuid(), UserId = request.UserId, Amount = request.Amount };
        _context.Orders.Add(order);
        _context.OutMessages.Add(new OutMessage
        {
            Id = Guid.NewGuid(),
            Data = JsonSerializer.Serialize(new { orderId = order.Id, userId = order.UserId, sum = order.Amount }),
            IsSent = false
        });

        // Один SaveChanges для заказа и Outbox создает единую транзакцию базы данных.
        await _context.SaveChangesAsync(token);
        return CreatedAtAction(nameof(Get), new { id = order.Id, userId = order.UserId }, order);
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] Guid userId, CancellationToken token)
    {
        if (userId == Guid.Empty) return BadRequest("Укажите userId.");
        return Ok(await _context.Orders.AsNoTracking().Where(order => order.UserId == userId)
            .OrderByDescending(order => order.CreatedAt).ToListAsync(token));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, [FromQuery] Guid userId, CancellationToken token)
    {
        if (userId == Guid.Empty) return BadRequest("Укажите userId.");
        var order = await _context.Orders.AsNoTracking()
            .FirstOrDefaultAsync(order => order.Id == id && order.UserId == userId, token);
        return order == null ? NotFound() : Ok(order);
    }
}
