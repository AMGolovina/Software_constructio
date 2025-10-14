namespace MoscowZoo;

public interface IZoo
{
    bool AddAnimal(Animal animal);
    int CalculateTotalFood();
    IEnumerable<Herbo> GetContactZooAnimals();
    IEnumerable<IInventory> GetInventory();
}

public class Zoo : IZoo
{
    private readonly IVeterinaryClinic _clinic;
    private readonly List<Animal> _animals = new();
    private readonly List<Thing> _things = new(); // Для хранения инвентаря

    // Зависимость от клиники внедряется через конструктор
    public Zoo(IVeterinaryClinic clinic)
    {
        _clinic = clinic;
        
        // Добавим пару вещей для примера
        _things.Add(new Table(101));
        _things.Add(new Computer(102));
    }

    public bool AddAnimal(Animal animal)
    {
        if (_clinic.CheckHealth(animal))
        {
            _animals.Add(animal);
            return true;
        }
        return false;
    }

    public int CalculateTotalFood()
    {
        return _animals.Sum(a => a.Food);
    }

    public IEnumerable<Herbo> GetContactZooAnimals()
    {
        // Животные для контактного зоопарка - травоядные с уровнем доброты > 5
        return _animals.OfType<Herbo>().Where(h => h.KindnessLevel > 5);
    }

    public IEnumerable<IInventory> GetInventory()
    {
        var inventoryItems = new List<IInventory>();
        inventoryItems.AddRange(_animals);
        inventoryItems.AddRange(_things);
        return inventoryItems;
    }
}