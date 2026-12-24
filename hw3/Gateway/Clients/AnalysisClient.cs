namespace Gateway.Clients;

public class AnalysisClient : IAnalysisClient
{
    private readonly HttpClient _http;
    public AnalysisClient(HttpClient http) => _http = http;

    public async Task SendForCheckAsync(Guid docId, string user, string task, CancellationToken token)
    {
        var model = new { DocumentId = docId, Submitter = user, AssignmentCode = task };
        using var response = await _http.PostAsJsonAsync("/api/v1/check/scan", model, token);
        response.EnsureSuccessStatusCode();
    }

    public Task<string> GetResultsAsync(string task, CancellationToken token)
        => _http.GetStringAsync($"/api/v1/check/results/{Uri.EscapeDataString(task)}", token);

    public Task<string> GetWordCloudAsync(Guid id, CancellationToken token)
        => _http.GetStringAsync($"/api/v1/check/wordcloud/{id}", token);
}
