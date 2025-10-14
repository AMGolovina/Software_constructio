using MoscowZoo;

namespace MoskowZooTests;

/// <summary>
/// Тесты для проверки корректности создания и свойств животных.
/// </summary>
public class AnimalTests
{
    /// <summary>
    /// Проверяет, что все свойства и поля у Monkey устанавливаются правильно.
    /// </summary>
    [Test]
    public void MonkeyTest()
    {
        var monkey = new Monkey(100, 5, 4);

        Assert.AreEqual(100, monkey.Number);
        Assert.AreEqual("Обезьяна", monkey.Name);
        Assert.AreEqual(5, monkey.Food);
        Assert.AreEqual(4, monkey.KindnessLevel);
        Assert.IsTrue(monkey.IsHealthy);
        Assert.IsInstanceOf<Herbo>(monkey);
    }

    /// <summary>
    /// Проверяет, что все свойства и поля у Rabbit устанавливаются правильно.
    /// </summary>
    [Test]
    public void RabbitTest()
    {
        var rabbit = new Rabbit(102, 2, 9);

        Assert.AreEqual(102, rabbit.Number);
        Assert.AreEqual("Кролик", rabbit.Name);
        Assert.AreEqual(2, rabbit.Food);
        Assert.AreEqual(9, rabbit.KindnessLevel);
        Assert.IsTrue(rabbit.IsHealthy);
        Assert.IsInstanceOf<Herbo>(rabbit);
    }

    /// <summary>
    /// Проверяет, что все свойства и поля у Tiger устанавливаются правильно.
    /// </summary>
    [Test]
    public void TigerTest()
    {
        var tiger = new Tiger(103, 15);

        Assert.AreEqual(103, tiger.Number);
        Assert.AreEqual("Тигр", tiger.Name);
        Assert.AreEqual(15, tiger.Food);
        Assert.IsTrue(tiger.IsHealthy);
        Assert.IsInstanceOf<Predator>(tiger);
    }

    /// <summary>
    /// Проверяет, что все свойства и поля у Wolf устанавливаются правильно.
    /// </summary>
    [Test]
    public void WolfTest()
    {
        var wolf = new Wolf(104, 8);

        Assert.AreEqual(104, wolf.Number);
        Assert.AreEqual("Волк", wolf.Name);
        Assert.AreEqual(8, wolf.Food);
        Assert.IsTrue(wolf.IsHealthy);
        Assert.IsInstanceOf<Predator>(wolf);
    }
}