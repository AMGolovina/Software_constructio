namespace Storing.Repositories;

//Доступ к файловой системе
public class FileRepository
{
    private readonly string _dir;
    public FileRepository(IConfiguration configuration)
    {
        _dir = configuration["DataDirectory"] ?? Path.Combine(Directory.GetCurrentDirectory(), "files");
        Directory.CreateDirectory(_dir);
    }

    public async Task<Guid> WriteAsync(Stream data)
    {
        var id = Guid.NewGuid();
        var path = Path.Combine(_dir, id.ToString());
        FileStream fs = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        try
        {
            await using (fs)
                await data.CopyToAsync(fs);
            return id;
        }
        catch
        {
            File.Delete(path);
            throw;
        }
    }

    public async Task<byte[]?> ReadAsync(Guid id)
    {
        var path = Path.Combine(_dir, id.ToString());
        if (!File.Exists(path)) return null;
        return await File.ReadAllBytesAsync(path);
    }
}
