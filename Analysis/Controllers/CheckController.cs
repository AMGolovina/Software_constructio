using Analysis.Models;
using Analysis.Services;
using Microsoft.AspNetCore.Mvc;

namespace Analysis.Controllers;

[ApiController]
[Route("api/v1/check")]
public class CheckController : ControllerBase
{
    private readonly IPlagiatDetector _detector;
    public CheckController(IPlagiatDetector detector) => _detector = detector;

    //Проверка
    [HttpPost("scan")]
    public async Task<IActionResult> Scan([FromBody] AnalysisRequest req)
    {
        await _detector.CheckAsync(req);
        return Ok(new { Status = "Processed" });
    }

    //Получение результатов
    [HttpGet("results/{code}")]
    public IActionResult Results(string code)
    {
        return Ok(_detector.GetReports(code));
    }
}