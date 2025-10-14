using MoscowZoo;

namespace MoskowZooTests;

public class AnimalTests
{
    [Test]
    public void Monkey_Creation_SetsCorrectProperties()
    {
        // Arrange
        var monkey = new Monkey(101, 7);

        // Assert
        Assert.AreEqual("Обезьяна", monkey.Name);
        Assert.AreEqual(101, monkey.Number);
        Assert.AreEqual(5, monkey.Food, "Обезьяна должна потреблять 5 кг еды.");
        Assert.AreEqual(7, monkey.KindnessLevel);
        Assert.IsInstanceOf<Herbo>(monkey, "Обезьяна должна быть травоядным.");
    }

    [Test]
    public void Rabbit_Creation_SetsCorrectProperties()
    {
        // Arrange
        var rabbit = new Rabbit(102, 9);

        // Assert
        Assert.AreEqual("Кролик", rabbit.Name);
        Assert.AreEqual(102, rabbit.Number);
        Assert.AreEqual(2, rabbit.Food, "Кролик должен потреблять 2 кг еды.");
        Assert.AreEqual(9, rabbit.KindnessLevel);
        Assert.IsInstanceOf<Herbo>(rabbit, "Кролик должен быть травоядным.");
    }

    [Test]
    public void Tiger_Creation_SetsCorrectProperties()
    {
        // Arrange
        var tiger = new Tiger(103);

        // Assert
        Assert.AreEqual("Тигр", tiger.Name);
        Assert.AreEqual(103, tiger.Number);
        Assert.AreEqual(15, tiger.Food, "Тигр должен потреблять 15 кг еды.");
        Assert.IsInstanceOf<Predator>(tiger, "Тигр должен быть хищником.");
    }

    [Test]
    public void Wolf_Creation_SetsCorrectProperties()
    {
        // Arrange
        var wolf = new Wolf(104);

        // Assert
        Assert.AreEqual("Волк", wolf.Name);
        Assert.AreEqual(104, wolf.Number);
        Assert.AreEqual(10, wolf.Food, "Волк должен потреблять 10 кг еды.");
        Assert.IsInstanceOf<Predator>(wolf, "Волк должен быть хищником.");
    }

    [Test]
    public void Animal_IsCreatedWithHealthyStatusByDefault()
    {
        // Arrange
        var monkey = new Monkey(105, 5);
        var tiger = new Tiger(106);

        // Assert
        Assert.AreEqual(HealthStatus.Healthy, monkey.Health);
        Assert.AreEqual(HealthStatus.Healthy, tiger.Health);
    }

    [Test]
    public void Animal_HealthStatusCanBeChanged()
    {
        // Arrange
        var rabbit = new Rabbit(107, 8);

        // Act
        rabbit.Health = HealthStatus.Unhealthy;

        // Assert
        Assert.AreEqual(HealthStatus.Unhealthy, rabbit.Health);
    }
}