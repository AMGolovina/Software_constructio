namespace MoscowZoo;

public class Monkey : Herbo
{
    public override int Food => 5; // Потребляет 5 кг еды
    public Monkey(int number, int kindnessLevel) : base(number, "Обезьяна", kindnessLevel) { }
}