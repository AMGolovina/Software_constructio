using Microsoft.AspNetCore.Mvc;

namespace PaymentsService.Controllers;

//Проверка, что сервис запущен и отвечает на HTTP-запросы
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { status = "ok" });
}