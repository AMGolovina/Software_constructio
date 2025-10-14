namespace MoscowZoo;

/// <summary>
/// Хищное животное.
/// </summary>
public abstract class Predator : Animal
{
    protected Predator(int number, string name) : base(number, name) { }
}