namespace Storing.Repositories;

//Доступ к файловой системе
public class FileRepository
{
    private readonly string _dir;
    public FileRepository()
    {
        _dir = Path.Combine(Directory.GetCurrentDirectory(), "files");
        Directory.CreateDirectory(_dir);
    }

    public async Task<Guid> WriteAsync(Stream data)
    {
        var id = Guid.NewGuid();
        var path = Path.Combine(_dir, id.ToString());
        using var fs = new FileStream(path, FileMode.Create);
        await data.CopyToAsync(fs);
        return id;
    }

    public async Task<byte[]?> ReadAsync(Guid id)
    {
        var path = Path.Combine(_dir, id.ToString());
        if (!File.Exists(path)) return null;
        return await File.ReadAllBytesAsync(path);
    }
}