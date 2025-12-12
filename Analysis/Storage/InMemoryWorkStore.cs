using Analysis.Models;
using System.Collections.Concurrent;

namespace Analysis.Storage;

//Имитация базы-данных
public class InMemoryWorkStore
{
    private readonly ConcurrentBag<ReportItem> _items = new();

    public void Add(ReportItem item) => _items.Add(item);

    public bool IsDuplicate(string assignment, string hash, string author)
    {
        return _items.Any(x => x.Assignment == assignment && x.Hash == hash && x.Student != author);
    }

    public IEnumerable<ReportItem> GetAll(string assignment)
    {
        return _items.Where(x => x.Assignment == assignment);
    }
}