using MoscowZoo;

namespace MoskowZooTests;

public class ZooTests
{
    private VeterinaryClinic _clinic;
    private Zoo _zoo;

    [SetUp]
    public void Setup()
    {
        _clinic = new VeterinaryClinic();
        _zoo = new Zoo(_clinic);
    }

    [Test]
    public void AddAnimal_WhenAnimalIsHealthy_ReturnsTrueAndAddsAnimal()
    {
        // Arrange
        var tiger = new Tiger(1); // по умолчанию Health = Healthy

        // Act
        var added = _zoo.AddAnimal(tiger);

        // Assert
        Assert.IsTrue(added);
        Assert.AreEqual(15, _zoo.CalculateTotalFood());
    }

    [Test]
    public void AddAnimal_WhenAnimalIsUnhealthy_ReturnsFalse_AndNotAdded()
    {
        // Arrange
        var wolf = new Wolf(2) { Health = HealthStatus.Unhealthy };

        // Act
        var added = _zoo.AddAnimal(wolf);

        // Assert
        Assert.IsFalse(added);
        Assert.AreEqual(0, _zoo.CalculateTotalFood());
    }

    [Test]
    public void CalculateTotalFood_WithMultipleAnimals_ReturnsCorrectSum()
    {
        // Arrange
        var tiger = new Tiger(1);            // 15
        var rabbit = new Rabbit(2, 7);       // 2
        Assert.IsTrue(_zoo.AddAnimal(tiger));
        Assert.IsTrue(_zoo.AddAnimal(rabbit));

        // Act
        var total = _zoo.CalculateTotalFood();

        // Assert
        Assert.AreEqual(17, total);
    }

    [Test]
    public void GetContactZooAnimals_ReturnsOnlyHerbivoresWithKindnessAbove5()
    {
        // Arrange
        Assert.IsTrue(_zoo.AddAnimal(new Rabbit(1, 8))); // подходит
        Assert.IsTrue(_zoo.AddAnimal(new Monkey(2, 4))); // не подходит (доброта 4)
        Assert.IsTrue(_zoo.AddAnimal(new Tiger(3)));     // не подходит (хищник)
        Assert.IsTrue(_zoo.AddAnimal(new Rabbit(4, 6))); // подходит

        // Act
        var contact = _zoo.GetContactZooAnimals().ToList();

        // Assert
        Assert.AreEqual(2, contact.Count);
        Assert.IsTrue(contact.Any(a => a.Name == "Кролик" && a.Number == 1));
        Assert.IsTrue(contact.Any(a => a.Name == "Кролик" && a.Number == 4));
    }

    [Test]
    public void GetInventory_ReturnsAllAnimalsAndPredefinedThings()
    {
        // Arrange
        Assert.IsTrue(_zoo.AddAnimal(new Wolf(10))); // животное с номером 10

        // Act
        var inventory = _zoo.GetInventory().ToList();

        // Assert
        // 1 добавленное животное + 2 вещи, созданные в конструкторе Zoo (Table#101, Computer#102)
        Assert.AreEqual(3, inventory.Count);
        Assert.IsTrue(inventory.Any(i => i.Number == 10));  // волк
        Assert.IsTrue(inventory.Any(i => i.Number == 101)); // стол
        Assert.IsTrue(inventory.Any(i => i.Number == 102)); // компьютер
    }
}