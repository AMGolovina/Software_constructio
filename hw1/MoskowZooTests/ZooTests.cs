using MoscowZoo;

namespace MoskowZooTests;

/// <summary>
/// Тесты для класса Zoo, использующие реальные зависимости.
/// </summary>
[TestFixture]
public class ZooTests
{
    private IZoo _zoo;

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
        Assert.IsTrue(result);
    }

    /// <summary>
    /// Проверяет, что нездоровое животное не добавляется в зоопарк.
    /// </summary>
    [Test]
    public void AddUnhealthTest()
    {
        var wolf = new Wolf(2, 8) { IsHealthy = false };
        var result = _zoo.AddAnimal(wolf);
        Assert.IsFalse(result);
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
        Assert.AreEqual(17, totalFood);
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

        Assert.AreEqual(1, contactAnimals.Count);
        Assert.AreEqual(5, contactAnimals.First().Number);
    }

    /// <summary>
    /// Проверяет, что возвращает и животных, и вещи.
    /// </summary>
    [Test]
    public void GetInventoryTest()
    {
        _zoo.AddAnimal(new Wolf(8, 10) { IsHealthy = true });
        var inventory = _zoo.GetInventory().ToList();

        Assert.AreEqual(3, inventory.Count); 
        Assert.IsTrue(inventory.Any(i => i.Number == 8));
        Assert.IsTrue(inventory.Any(i => i.Number == 101));
    }
}