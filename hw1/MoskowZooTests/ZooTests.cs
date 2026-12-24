using MoscowZoo;

namespace MoskowZooTests;

/// <summary>
/// Тесты для класса Zoo, использующие реальные зависимости.
/// </summary>
[TestFixture]
public class ZooTests
{
    private IZoo _zoo = null!;

    [SetUp]
    public void Setup()
    {
        _zoo = new Zoo(new VeterinaryClinic());
    }

    /// <summary>
    /// Проверяет, что здоровое животное успешно добавляется в зоопарк.
    /// </summary>
    [Test]
    public void AddHealthTest()
    {
        var tiger = new Tiger(1, 15) { IsHealthy = true };
        var result = _zoo.AddAnimal(tiger);
        Assert.That(result, Is.True);
    }

    /// <summary>
    /// Проверяет, что нездоровое животное не добавляется в зоопарк.
    /// </summary>
    [Test]
    public void AddUnhealthTest()
    {
        var wolf = new Wolf(2, 8) { IsHealthy = false };
        var result = _zoo.AddAnimal(wolf);
        Assert.That(result, Is.False);
    }

    /// <summary>
    /// Проверяет, что CalculateTotalFood возвращает правильную сумму еды.
    /// </summary>
    [Test]
    public void CalculateTotalFoodTest()
    {
        _zoo.AddAnimal(new Tiger(3, 15) { IsHealthy = true });
        _zoo.AddAnimal(new Rabbit(4, 2, 8) { IsHealthy = true });
        var totalFood = _zoo.CalculateTotalFood();
        Assert.That(totalFood, Is.EqualTo(17));
    }

    /// <summary>
    /// Проверяет, что отбирает только травоядных с добротой > 5.
    /// </summary>
    [Test]
    public void GetContactZooAnimalsTest()
    {
        _zoo.AddAnimal(new Rabbit(5, 2, 8) { IsHealthy = true });  // Подходит
        _zoo.AddAnimal(new Monkey(6, 5, 4) { IsHealthy = true });  // Не подходит (доброта)
        _zoo.AddAnimal(new Tiger(7, 15) { IsHealthy = true });      // Не подходит (хищник)
        var contactAnimals = _zoo.GetContactZooAnimals().ToList();

        Assert.That(contactAnimals.Count, Is.EqualTo(1));
        Assert.That(contactAnimals.First().Number, Is.EqualTo(5));
    }

    /// <summary>
    /// Проверяет, что возвращает и животных, и вещи.
    /// </summary>
    [Test]
    public void GetInventoryTest()
    {
        _zoo.AddAnimal(new Wolf(8, 10) { IsHealthy = true });
        var inventory = _zoo.GetInventory().ToList();

        Assert.That(inventory.Count, Is.EqualTo(3));
        Assert.That(inventory.Any(i => i.Number == 8), Is.True);
        Assert.That(inventory.Any(i => i.Number == 101), Is.True);
    }
}
