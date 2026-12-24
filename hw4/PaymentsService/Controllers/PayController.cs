using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaymentsService.Data;
using PaymentsService.Models;

namespace PaymentsService.Controllers;

[ApiController]
[Route("api/accounts")]
public class PayController : ControllerBase
{
    private const decimal MaximumBalance = 9999999999999999.99m;
    private readonly PaymentDbContext _context;

    public PayController(PaymentDbContext context) => _context = context;

    [HttpPost]
    public async Task<IActionResult> Create(AccountRequest request, CancellationToken token)
    {
        if (request.UserId == Guid.Empty) return BadRequest("Укажите userId.");
        // Уникальный первичный ключ не позволяет двум запросам создать два счета.
        int created = await _context.Database.ExecuteSqlInterpolatedAsync(
            $"""INSERT INTO "Accounts" ("UserId", "Balance") VALUES ({request.UserId}, {0m}) ON CONFLICT ("UserId") DO NOTHING""", token);
        if (created == 0) return Conflict("Счет уже существует.");
        return CreatedAtAction(nameof(Get), new { userId = request.UserId }, new Account { UserId = request.UserId });
    }

    [HttpPost("{userId:guid}/topup")]
    public async Task<IActionResult> TopUp(Guid userId, TopUpRequest request, CancellationToken token)
    {
        if (userId == Guid.Empty || request.Amount <= 0 || request.Amount > MaximumBalance ||
            decimal.Round(request.Amount, 2) != request.Amount) return BadRequest("Некорректная сумма.");
        int updated = await _context.Accounts.Where(account => account.UserId == userId &&
                account.Balance <= MaximumBalance - request.Amount)
            .ExecuteUpdateAsync(update => update.SetProperty(account => account.Balance,
                account => account.Balance + request.Amount), token);
        if (updated != 0) return await Get(userId, token);
        return await _context.Accounts.AnyAsync(account => account.UserId == userId, token)
            ? Conflict("Превышен допустимый баланс.") : NotFound("Счет не найден.");
    }

    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> Get(Guid userId, CancellationToken token)
    {
        if (userId == Guid.Empty) return BadRequest("Укажите userId.");
        var account = await _context.Accounts.AsNoTracking().FirstOrDefaultAsync(a => a.UserId == userId, token);
        return account == null ? NotFound("Счет не найден.") : Ok(account);
    }
}
