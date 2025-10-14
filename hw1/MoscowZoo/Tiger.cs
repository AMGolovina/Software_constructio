namespace MoscowZoo;

public class Tiger : Predator
{
    public override int Food => 15; // Потребляет 15 кг еды
    public Tiger(int number) : base(number, "Тигр") { }
}