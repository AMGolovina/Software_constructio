namespace MoscowZoo;

/// <summary>
/// Травоядное животное.
/// </summary>
public abstract class Herbo : Animal
{
    public int KindnessLevel { get; }  // Уровень доброты от 1 до 10.

    protected Herbo(int number, string name, int food, int kindnessLevel)
        : base(number, name, food)
    {
        KindnessLevel = kindnessLevel;
    }
}