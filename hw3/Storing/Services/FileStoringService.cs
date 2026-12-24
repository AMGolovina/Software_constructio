using Storing.Models;
using Storing.Repositories;

namespace Storing.Services;

public class FileStoringService : IFileStoring
{
    private readonly FileRepository _repo;
    public FileStoringService(FileRepository repo) => _repo = repo;

    public async Task<Guid> SaveAsync(FileUploadModel model)
    {
        return await _repo.WriteAsync(model.Stream);
    }

    public async Task<byte[]?> GetAsync(Guid id)
    {
        return await _repo.ReadAsync(id);
    }
}
