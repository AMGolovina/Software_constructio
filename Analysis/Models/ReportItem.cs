namespace Analysis.Models;

//Модель одной записи в базу данных
public class ReportItem
{
    public string Student { get; set; } = string.Empty;
    public bool IsPlagiarized { get; set; }
    public string Assignment { get; set; } = string.Empty; // Для фильтрации
    public string Hash { get; set; } = string.Empty;       // Для сравнения
}