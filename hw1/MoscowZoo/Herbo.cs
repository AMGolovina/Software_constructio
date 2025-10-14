namespace MoscowZoo;

public abstract class Herbo : Animal
{
    /// <summary>
    /// Уровень доброты от 1 до 10.
    /// </summary>
    public int KindnessLevel { get; }

    protected Herbo(int number, string name, int kindnessLevel) : base(number, name)
    {
        KindnessLevel = kindnessLevel;
    }
}