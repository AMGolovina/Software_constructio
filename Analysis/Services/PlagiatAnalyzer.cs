using Analysis.Models;
using Analysis.Storage;
using System.Security.Cryptography;
using System.Text;

namespace Analysis.Services;

public class PlagiarismAnalyzer : IPlagiatDetector
{
    //База-данных
    private readonly InMemoryWorkStore _db;
    //Запрос к storing
    private readonly IHttpClientFactory _http;

    public PlagiarismAnalyzer(InMemoryWorkStore db, IHttpClientFactory http)
    {
        _db = db;
        _http = http;
    }

    public async Task CheckAsync(AnalysisRequest req)
    {
        var client = _http.CreateClient("Store");
        var bytes = await client.GetByteArrayAsync($"/api/v1/storage/get/{req.DocumentId}");
        
        var hash = Convert.ToHexString(SHA256.HashData(bytes));
        
        var isPlagiarism = _db.IsDuplicate(req.AssignmentCode, hash, req.Submitter);

        var text = Encoding.UTF8.GetString(bytes);
        var safe = text.Length > 200 ? text[..200] : text;
        

        _db.Add(new ReportItem 
        { 
            Student = req.Submitter, 
            IsPlagiarized = isPlagiarism,
            Assignment = req.AssignmentCode,
            Hash = hash
        });
    }

    public IEnumerable<ReportItem> GetReports(string code)
    {
        return _db.GetAll(code);
    }
}