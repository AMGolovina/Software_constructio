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

    public async Task<(Guid TrackingId, bool Processed)> SubmitAsync(SubmitWorkDto dto, CancellationToken token)
    {
        await using var stream = dto.Content.OpenReadStream();
        Guid id = await _storing.UploadAsync(stream, dto.Content.FileName, token);
        try
        {
            await _analysis.SendForCheckAsync(id, dto.StudentName, dto.TaskId, token);
            return (id, true);
        }
        catch (HttpRequestException) { return (id, false); }
        catch (TaskCanceledException) when (!token.IsCancellationRequested) { return (id, false); }
    }

    public Task RetryAsync(Guid id, RetryWorkDto dto, CancellationToken token)
        => _analysis.SendForCheckAsync(id, dto.StudentName, dto.TaskId, token);

    public Task<string> FetchReportsAsync(string taskId, CancellationToken token)
        => _analysis.GetResultsAsync(taskId, token);

    public Task<byte[]> DownloadAsync(Guid id, CancellationToken token)
        => _storing.DownloadAsync(id, token);

    public Task<string> WordCloudAsync(Guid id, CancellationToken token)
        => _analysis.GetWordCloudAsync(id, token);
}
