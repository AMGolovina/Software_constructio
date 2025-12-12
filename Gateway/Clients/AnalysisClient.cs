using Gateway.Clients;

namespace Gateway.Clients;

public class AnalysisClient : IAnalysisClient
{
    private readonly HttpClient _http;
    public AnalysisClient(HttpClient http) => _http = http;

    public async Task<bool> SendForCheckAsync(Guid docId, string user, string task)
    {
        try
        {
            var model = new { DocumentId = docId, Submitter = user, AssignmentCode = task };
            var resp = await _http.PostAsJsonAsync("/api/v1/check/scan", model);
            return resp.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<string> GetResultsAsync(string task)
    {
        try 
        { 
            return await _http.GetStringAsync($"/api/v1/check/results/{task}"); 
        }
        catch { return "[]"; }
    }
}