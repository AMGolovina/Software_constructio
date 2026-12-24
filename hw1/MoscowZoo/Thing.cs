namespace MoscowZoo;

/// <summary>
/// Базовый класс для вещей.
/// </summary>
public abstract class Thing : IInventory
{
    public int Number { get; }
    public string Name { get; }

    protected Thing(int number, string name)
    {
        if (number <= 0) throw new ArgumentOutOfRangeException(nameof(number));
        Number = number;
        Name = name;
    }
}
