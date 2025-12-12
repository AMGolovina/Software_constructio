namespace Gateway.Clients;

//Для взаимодействия с Storing
public interface IStoringClient
{
    //Загрузка файла и возврат его Guid
    Task<Guid?> UploadAsync(Stream fileStream, string fileName);
}