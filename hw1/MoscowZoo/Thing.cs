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
        Number = number;
        Name = name;
    }
}