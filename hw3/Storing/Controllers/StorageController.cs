using Microsoft.AspNetCore.Mvc;
using Storing.Models;
using Storing.Services;

namespace Storing.Controllers;

[ApiController]
[Route("api/v1/storage")]
public class StorageController : ControllerBase
{
    private readonly IFileStoring _storing;
    public StorageController(IFileStoring storing) => _storing = storing;


    //API для загрузки
    [HttpPost("put")]
    public async Task<IActionResult> PutFile(IFormFile? payload)
    {
        if (payload == null || payload.Length == 0) return BadRequest("Файл пуст.");
        await using var stream = payload.OpenReadStream();
        var model = new FileUploadModel { Stream = stream, OriginalName = payload.FileName };
        var id = await _storing.SaveAsync(model);
        return Ok(new { Id = id });
    }

    //API для скачивания
    [HttpGet("get/{id}")]
    public async Task<IActionResult> GetFile(Guid id)
    {
        var bytes = await _storing.GetAsync(id);
        if (bytes == null) return NotFound();
        return File(bytes, "application/octet-stream");
    }
}
