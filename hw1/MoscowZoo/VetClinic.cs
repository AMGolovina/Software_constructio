namespace MoscowZoo;

public interface IVeterinaryClinic
{
    bool CheckHealth(Animal animal);
}

public class VeterinaryClinic : IVeterinaryClinic
{
    public bool CheckHealth(Animal animal)
    {
        // Примитивная логика: животное принимается, если оно здорово
        return animal.Health == HealthStatus.Healthy;
    }
}