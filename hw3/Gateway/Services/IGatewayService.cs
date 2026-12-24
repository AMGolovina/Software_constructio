using Gateway.Models;

namespace Gateway.Services;

public interface IGatewayService
{
    Task<(Guid TrackingId, bool Processed)> SubmitAsync(SubmitWorkDto dto, CancellationToken token);
    Task RetryAsync(Guid id, RetryWorkDto dto, CancellationToken token);
    Task<string> FetchReportsAsync(string taskId, CancellationToken token);
    Task<byte[]> DownloadAsync(Guid id, CancellationToken token);
    Task<string> WordCloudAsync(Guid id, CancellationToken token);
}
