using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using OrdersService.Data;
using OrdersService.Models;

namespace OrdersService.Controllers;

//HTTP API для работы с заказами
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderDbContext _context;

    public OrdersController(OrderDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] OrderRequest request)
    {
        using var tr = await _context.Database.BeginTransactionAsync();
        try
        {
            var order = new Order 
            { 
                Id = Guid.NewGuid(), 
                UserId = request.UserId, 
                Amount = request.Amount 
            };
            _context.Orders.Add(order);
            
            var json = 
                JsonSerializer.Serialize(new { orderId = order.Id, userId = order.UserId, sum = order.Amount });
            _context.OutMessages.Add(new OutMessage
            {
                Id = Guid.NewGuid(),
                Data = json,
                IsSent = false
            });

            await _context.SaveChangesAsync();
            await tr.CommitAsync();

            return Ok(new { order.Id, status = "Created" });
        }
        catch
        {
            await tr.RollbackAsync();
            throw;
        }
    }
}