namespace MoscowZoo;

/// <summary>
/// Сервис реализующий прием на баланс зоопарка, сумарное потребление еды, допуск к контактному зопарку, вывод информации
/// о "инветаризационных вещах", находящихся на балансе зоопарка.
/// </summary>
public class Zoo : IZoo
{
    //Это ассоциаия с ветеринарной клиникой.
    private readonly IVeterinaryClinic _clinic; //Клиника, для проверки перед приемкой на баланс.

    private readonly List<Animal> _animals = new(); // Список всех животных.
    private readonly List<Thing> _things = new(); // Список всего инвентаря.
    private int _totalFood = 0;  // Общее кол-во еды.

    // Зависимость от клиники внедряется через конструктор(ассоциация).
    public Zoo(IVeterinaryClinic clinic)
    {
        _clinic = clinic;
        _things.Add(new Table(101));
        _things.Add(new Computer(102));
    }

    /// <summary>
    /// Ставит животное на баланс зоопарка.
    /// </summary>
    /// <param name="animal">Конкретное животное</param>
    /// <returns></returns>
    public bool AddAnimal(Animal animal)
    {
        // Ассоциация с классом вет клиники для проверки здоровья.
        if (_clinic.CheckHealth(animal) && !GetInventory().Any(item => item.Number == animal.Number))
        {
            int nextFood = checked(_totalFood + animal.Food);
            _animals.Add(animal);
            _totalFood = nextFood;
            return true;
        }
        return false;
    }

    /// <summary>
    /// Общее кол-во еды потребляемое животными в день.
    /// </summary>
    /// <returns></returns>
    public int CalculateTotalFood()
    {
        return _totalFood;
    }

    /// <summary>
    /// Добавление в контактный зоопарк, только травоядные.
    /// </summary>
    /// <returns></returns>
    public IEnumerable<Herbo> GetContactZooAnimals()
    {
        return _animals.OfType<Herbo>().Where(h => h.KindnessLevel > 5); // Травоядные с уровнем доброты > 5
    }

    /// <summary>
    /// Общий список "инветаризационных вещей" на балансе зоопарка.
    /// </summary>
    /// <returns></returns>
    public IEnumerable<IInventory> GetInventory()
    {
        var inventoryItems = new List<IInventory>();
        inventoryItems.AddRange(_animals);
        inventoryItems.AddRange(_things);
        return inventoryItems;
    }
}
