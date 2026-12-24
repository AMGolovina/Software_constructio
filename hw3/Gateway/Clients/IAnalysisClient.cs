namespace Gateway.Clients;

public interface IAnalysisClient
{
    Task SendForCheckAsync(Guid docId, string user, string task, CancellationToken token);
    Task<string> GetResultsAsync(string task, CancellationToken token);
    Task<string> GetWordCloudAsync(Guid id, CancellationToken token);
}
