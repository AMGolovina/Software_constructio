namespace MoscowZoo;

/// <summary>
/// Базовая сущность для всех классов зоопарка, реализизует IAlive и IInventory.
/// </summary>
public abstract class Animal : IAlive, IInventory
{
    public virtual int Food { get; }
    public int Number { get; }
    public bool IsHealthy { get; set; } = true; //Состояние здоровья животного, по умолчанию true.
    public string Name { get; } // Название животного.

    /// <summary>
    /// Конструктор, могут вызывать только конструкторы классов-наследников.
    /// </summary>
    /// <param name="number">Уникальный номер животного.</param>
    /// <param name="name">Название животного.</param>
    protected Animal(int number, string name, int food)
    {
        if (number <= 0) throw new ArgumentOutOfRangeException(nameof(number));
        if (food < 0) throw new ArgumentOutOfRangeException(nameof(food));
        Number = number;
        Name = name;
        Food =  food;
    }
}
