using Gateway.Clients;
using Gateway.Models;

namespace Gateway.Services;

public class GatewayService : IGatewayService
{
    private readonly IStoringClient _storing;
    private readonly IAnalysisClient _analysis;

    public GatewayService(IStoringClient storing, IAnalysisClient analysis)
    {
        _storing = storing;
        _analysis = analysis;
    }

    public async Task<Guid?> SubmitAsync(SubmitWorkDto dto)
    {
        //Сохраняем файл
        await using var stream = dto.Content.OpenReadStream();
        var fileId = await _storing.UploadAsync(stream, dto.Content.FileName);
        
        if (fileId == null) return null;

        //Отправляем на анализ
        var sent = await _analysis.SendForCheckAsync(fileId.Value, dto.StudentName, dto.TaskId);
        return sent ? fileId : null;
    }

    public async Task<string> FetchReportsAsync(string taskId)
    {
        //Просто отправляем на анализ
        return await _analysis.GetResultsAsync(taskId);
    }
}