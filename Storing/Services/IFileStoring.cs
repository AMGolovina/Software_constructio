using Storing.Models;

namespace Storing.Services;

//Интерфейс хранилища
public interface IFileStoring
{
    //Сохранить файл
    Task<Guid> SaveAsync(FileUploadModel model);
    
    //Получить файл по ID
    Task<byte[]?> GetAsync(Guid id);
}