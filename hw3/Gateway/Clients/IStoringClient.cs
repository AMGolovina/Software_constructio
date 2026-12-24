namespace Gateway.Clients;

public interface IStoringClient
{
    Task<Guid> UploadAsync(Stream fileStream, string fileName, CancellationToken token);
    Task<byte[]> DownloadAsync(Guid id, CancellationToken token);
}
