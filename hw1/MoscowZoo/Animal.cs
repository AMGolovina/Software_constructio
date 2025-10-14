namespace MoscowZoo;

public enum HealthStatus
{
    Healthy,
    Unhealthy
}

public abstract class Animal : IAlive, IInventory
{
    public abstract int Food { get; }
    public int Number { get; }
    public HealthStatus Health { get; set; }
    public string Name { get; }

    protected Animal(int number, string name)
    {
        Number = number;
        Name = name;
        // По умолчанию животное здорово при создании
        Health = HealthStatus.Healthy;
    }
}