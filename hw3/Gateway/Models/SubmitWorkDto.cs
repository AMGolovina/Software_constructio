namespace Gateway.Models;

//DTO для передачи от свагера в контроллер
public class SubmitWorkDto
{
    //Файл
    public IFormFile Content { get; set; } = default!;
    //Имя
    public string StudentName { get; set; } = string.Empty;
    //ID задания, ну название задания
    public string TaskId { get; set; } = string.Empty;
}
