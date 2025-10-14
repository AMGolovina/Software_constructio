namespace MoscowZoo;

public class Wolf : Predator
{
    public override int Food => 10; // Потребляет 10 кг еды
    public Wolf(int number) : base(number, "Волк") { }
}