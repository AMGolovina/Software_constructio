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

    [HttpPost("scan")]
    public async Task<IActionResult> Scan([FromBody] AnalysisRequest req, CancellationToken token)
    {
        if (req.DocumentId == Guid.Empty || string.IsNullOrWhiteSpace(req.Submitter) ||
            string.IsNullOrWhiteSpace(req.AssignmentCode)) return BadRequest("Укажите документ, студента и задание.");
        req.Submitter = req.Submitter.Trim();
        req.AssignmentCode = req.AssignmentCode.Trim();

        try { return Ok(await _detector.CheckAsync(req, token)); }
        catch (HttpRequestException error) when (error.StatusCode == System.Net.HttpStatusCode.NotFound)
        { return NotFound("Файл не найден."); }
        catch (HttpRequestException) { return StatusCode(502, "Хранилище недоступно."); }
        catch (TaskCanceledException) when (!token.IsCancellationRequested)
        { return StatusCode(504, "Хранилище не ответило."); }
        catch (InvalidOperationException error) { return Conflict(error.Message); }
    }

    [HttpGet("results/{code}")]
    public IActionResult Results(string code) => Ok(_detector.GetReports(code));

    [HttpGet("wordcloud/{id:guid}")]
    public IActionResult WordCloud(Guid id)
    {
        string? svg = _detector.GetWordCloud(id);
        return svg == null ? NotFound() : Content(svg, "image/svg+xml", System.Text.Encoding.UTF8);
    }
}
