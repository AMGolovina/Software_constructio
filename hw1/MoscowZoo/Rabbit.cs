namespace MoscowZoo;

public class Rabbit : Herbo
{
    public override int Food => 2; // Потребляет 2 кг еды
    public Rabbit(int number, int kindnessLevel) : base(number, "Кролик", kindnessLevel) { }
}