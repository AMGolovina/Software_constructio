namespace Storing.Models;

//Модель для передачи данных внутри сервера
public class FileUploadModel
{
    public Stream Stream { get; set; } = default!;
    public string OriginalName { get; set; } = string.Empty;
}
