using Gateway.Models;
using Gateway.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text;

namespace Gateway.Controllers;

/// <summary>Единая точка входа для загрузки работ и запроса результатов.</summary>
[ApiController]
[Route("api/v1/file")]
public class FileController : ControllerBase
{
    private readonly IGatewayService _service;
    public FileController(IGatewayService service) => _service = service;

    [HttpPost("upload")]
    public async Task<IActionResult> UploadWork([FromForm] SubmitWorkDto dto, CancellationToken token)
    {
        if (dto.Content == null || dto.Content.Length == 0 || !Valid(dto.StudentName, dto.TaskId))
            return BadRequest("Укажите файл, студента и задание.");
        return await Call(async () =>
        {
            var result = await _service.SubmitAsync(dto, token);
            if (result.Processed) return Ok(new { result.TrackingId, Status = "Processed" });
            return StatusCode(503, new { result.TrackingId, Status = "Stored", Message = "Файл сохранен. Повторите анализ через retry." });
        }, token);
    }

    [HttpPost("retry/{id:guid}")]
    public Task<IActionResult> Retry(Guid id, [FromBody] RetryWorkDto dto, CancellationToken token)
    {
        if (!Valid(dto.StudentName, dto.TaskId)) return Task.FromResult<IActionResult>(BadRequest("Укажите студента и задание."));
        return Call(async () => { await _service.RetryAsync(id, dto, token); return Ok(new { TrackingId = id, Status = "Processed" }); }, token);
    }

    [HttpGet("reports/{taskId}")]
    public Task<IActionResult> GetReports(string taskId, CancellationToken token)
        => Call(async () => Content(await _service.FetchReportsAsync(taskId, token), "application/json"), token);

    [HttpGet("download/{id:guid}")]
    public Task<IActionResult> Download(Guid id, CancellationToken token)
        => Call(async () => File(await _service.DownloadAsync(id, token), "application/octet-stream", id.ToString()), token);

    [HttpGet("wordcloud/{id:guid}")]
    public Task<IActionResult> WordCloud(Guid id, CancellationToken token)
        => Call(async () => Content(await _service.WordCloudAsync(id, token), "image/svg+xml", Encoding.UTF8), token);

    private static bool Valid(string student, string task)
        => !string.IsNullOrWhiteSpace(student) && !string.IsNullOrWhiteSpace(task);

    private async Task<IActionResult> Call(Func<Task<IActionResult>> action, CancellationToken token)
    {
        try { return await action(); }
        catch (HttpRequestException error) when (error.StatusCode == HttpStatusCode.NotFound) { return NotFound(); }
        catch (HttpRequestException error) when (error.StatusCode == HttpStatusCode.Conflict) { return Conflict("Документ уже зарегистрирован с другими данными."); }
        catch (HttpRequestException) { return StatusCode(502, "Внутренний сервис недоступен."); }
        catch (TaskCanceledException) when (!token.IsCancellationRequested) { return StatusCode(504, "Внутренний сервис не ответил."); }
    }
}
