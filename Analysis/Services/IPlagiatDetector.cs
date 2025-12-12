using Analysis.Models;

namespace Analysis.Services;

//Детектор плагиата
public interface IPlagiatDetector
{
    //Проверка
    Task CheckAsync(AnalysisRequest req);
    
    //Отчет
    IEnumerable<ReportItem> GetReports(string code);
}