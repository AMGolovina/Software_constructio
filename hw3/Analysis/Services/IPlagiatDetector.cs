using Analysis.Models;

namespace Analysis.Services;

public interface IPlagiatDetector
{
    Task<ReportItem> CheckAsync(AnalysisRequest req, CancellationToken token);
    IEnumerable<ReportItem> GetReports(string code);
    string? GetWordCloud(Guid id);
}
