using Analysis.Models;
using Analysis.Storage;
using System.Security.Cryptography;

namespace Analysis.Services;

public class PlagiarismAnalyzer : IPlagiatDetector
{
    private readonly WorkStore _db;
    private readonly IHttpClientFactory _http;

    public PlagiarismAnalyzer(WorkStore db, IHttpClientFactory http)
    {
        _db = db;
        _http = http;
    }

    public async Task<ReportItem> CheckAsync(AnalysisRequest req, CancellationToken token)
    {
        var client = _http.CreateClient("Store");
        var bytes = await client.GetByteArrayAsync($"/api/v1/storage/get/{req.DocumentId}", token);
        string hash = Convert.ToHexString(SHA256.HashData(bytes));
        return _db.Save(req, hash, WordCloud.Generate(bytes));
    }

    public IEnumerable<ReportItem> GetReports(string code) => _db.GetAll(code);
    public string? GetWordCloud(Guid id) => _db.GetCloud(id);
}
