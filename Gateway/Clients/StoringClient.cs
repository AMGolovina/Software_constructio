using Gateway.Clients;

namespace Gateway.Clients;

public class StoringClient : IStoringClient
{
    private readonly HttpClient _http;
    public StoringClient(HttpClient http) => _http = http;

    public async Task<Guid?> UploadAsync(Stream fileStream, string fileName)
    {
        try
        {
            using var content = new MultipartFormDataContent();
            content.Add(new StreamContent(fileStream), "payload", fileName);
            
            var resp = await _http.PostAsync("/api/v1/storage/put", content);
            if (!resp.IsSuccessStatusCode) return null;
            
            var result = await resp.Content.ReadFromJsonAsync<StoreResponse>();
            return result?.Id;
        }
        catch { return null; }
    }
    
    private record StoreResponse(Guid Id);
}