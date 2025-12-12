using Gateway.Models;
using Gateway.Services;
using Microsoft.AspNetCore.Mvc;

namespace Gateway.Controllers;

//Точка входа для внешних запросов
[ApiController]
[Route("api/v1/file")]
public class FileController : ControllerBase
{
    private readonly IGatewayService _service;

    public FileController(IGatewayService service)
    {
        _service = service;
    }

    //Загрузка работы
    [HttpPost("upload")]
    public async Task<IActionResult> UploadWork([FromForm] SubmitWorkDto dto)
    {
        var result = await _service.SubmitAsync(dto);
        if (result == null) return StatusCode(502, "Service unavailable");
        return Ok(new { TrackingId = result });
    }

    //Получение отчетов
    [HttpGet("reports/{taskId}")]
    public async Task<IActionResult> GetReports(string taskId)
    {
        var json = await _service.FetchReportsAsync(taskId);
        return Content(json, "application/json");
    }
}