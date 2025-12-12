using Gateway.Models;

namespace Gateway.Services;

//Методы для передачи контролеру
public interface IGatewayService
{
    // Загрузка работы студента
    Task<Guid?> SubmitAsync(SubmitWorkDto dto);
    
    // Получение отчета по заданию
    Task<string> FetchReportsAsync(string taskId);
}