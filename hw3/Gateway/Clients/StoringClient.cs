namespace Gateway.Clients;

public class StoringClient : IStoringClient
{
    private readonly HttpClient _http;
    public StoringClient(HttpClient http) => _http = http;

    public async Task<Guid> UploadAsync(Stream fileStream, string fileName, CancellationToken token)
    {
        using var content = new MultipartFormDataContent();
        content.Add(new StreamContent(fileStream), "payload", fileName);
        using var response = await _http.PostAsync("/api/v1/storage/put", content, token);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<StoreResponse>(cancellationToken: token);
        return result?.Id ?? throw new HttpRequestException("Хранилище не вернуло ID файла.");
    }

    public Task<byte[]> DownloadAsync(Guid id, CancellationToken token)
        => _http.GetByteArrayAsync($"/api/v1/storage/get/{id}", token);

    private record StoreResponse(Guid Id);
}
