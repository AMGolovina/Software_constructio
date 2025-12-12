namespace Gateway.Clients;

//Для взаимодействия с Analysis
public interface IAnalysisClient
{
    //Отправить на проверку
    Task<bool> SendForCheckAsync(Guid docId, string user, string task);
    
    //Получаем JSON с отчетом
    Task<string> GetResultsAsync(string task);
}