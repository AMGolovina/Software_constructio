namespace Analysis.Models;

//Модель запроса на анализ
public class AnalysisRequest
{
    public Guid DocumentId { get; set; }
    public string Submitter { get; set; } = string.Empty;
    public string AssignmentCode { get; set; } = string.Empty;
}
