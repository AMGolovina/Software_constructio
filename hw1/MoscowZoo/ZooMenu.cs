namespace MoscowZoo;

/// <summary>Консольное меню для учёта животных и инвентаря.</summary>
public class ZooMenu
{
    private readonly IZoo _zoo;
    private readonly TextReader _input;
    private readonly TextWriter _output;

    public ZooMenu(IZoo zoo, TextReader input, TextWriter output)
    {
        _zoo = zoo;
        _input = input;
        _output = output;
    }

    public void Run()
    {
        while (true)
        {
            _output.WriteLine("\nМосковский зоопарк");
            _output.WriteLine("1. Принять животное\n2. Отчёт по животным и еде\n3. Контактный зоопарк\n4. Инвентарь\n0. Выход");
            _output.Write("Выбор: ");
            string? choice = _input.ReadLine()?.Trim();
            if (choice is null or "0") return;

            try
            {
                switch (choice)
                {
                    case "1": AddAnimal(); break;
                    case "2":
                        _output.WriteLine($"Животных: {_zoo.GetInventory().OfType<Animal>().Count()}");
                        _output.WriteLine($"Еды в день: {_zoo.CalculateTotalFood()} кг");
                        break;
                    case "3": Display(_zoo.GetContactZooAnimals()); break;
                    case "4": Display(_zoo.GetInventory()); break;
                    default: _output.WriteLine("Некорректный выбор."); break;
                }
            }
            catch (OperationCanceledException) { return; }
            catch (Exception error) when (error is ArgumentException or OverflowException)
            {
                _output.WriteLine($"Ошибка: {error.Message}");
            }
        }
    }

    private void AddAnimal()
    {
        _output.WriteLine("1. Обезьяна  2. Кролик  3. Тигр  4. Волк");
        int kind = ReadInt("Вид: ", 1, 4);
        int number = ReadInt("Инвентарный номер: ", 1, int.MaxValue);
        int food = ReadInt("Потребление еды (кг/день): ", 0, int.MaxValue);
        Animal animal = kind switch
        {
            1 => new Monkey(number, food, ReadInt("Доброта (0–10): ", 0, 10)),
            2 => new Rabbit(number, food, ReadInt("Доброта (0–10): ", 0, 10)),
            3 => new Tiger(number, food),
            _ => new Wolf(number, food)
        };
        animal.IsHealthy = ReadInt("Результат осмотра: 1 — здоров, 0 — не здоров: ", 0, 1) == 1;
        _output.WriteLine(_zoo.AddAnimal(animal)
            ? "Животное принято." : "Животное не принято (здоровье или номер уже используется).");
    }

    private int ReadInt(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            _output.Write(prompt);
            string? value = _input.ReadLine();
            if (value == null) throw new OperationCanceledException();
            if (int.TryParse(value, out int result) && result >= minimum && result <= maximum)
            {
                return result;
            }

            _output.WriteLine("Некорректное число.");
        }
    }

    private void Display(IEnumerable<IInventory> items)
    {
        var list = items.ToList();
        if (list.Count == 0) _output.WriteLine("Нет записей.");
        foreach (var item in list) _output.WriteLine($"№ {item.Number} — {item.Name}");
    }
}
