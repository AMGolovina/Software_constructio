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

        Assert.That(monkey.Number, Is.EqualTo(100));
        Assert.That(monkey.Name, Is.EqualTo("Обезьяна"));
        Assert.That(monkey.Food, Is.EqualTo(5));
        Assert.That(monkey.KindnessLevel, Is.EqualTo(4));
        Assert.That(monkey.IsHealthy, Is.True);
        Assert.That(monkey, Is.InstanceOf<Herbo>());
    }

    /// <summary>
    /// Проверяет, что все свойства и поля у Rabbit устанавливаются правильно.
    /// </summary>
    [Test]
    public void RabbitTest()
    {
        var rabbit = new Rabbit(102, 2, 9);

        Assert.That(rabbit.Number, Is.EqualTo(102));
        Assert.That(rabbit.Name, Is.EqualTo("Кролик"));
        Assert.That(rabbit.Food, Is.EqualTo(2));
        Assert.That(rabbit.KindnessLevel, Is.EqualTo(9));
        Assert.That(rabbit.IsHealthy, Is.True);
        Assert.That(rabbit, Is.InstanceOf<Herbo>());
    }

    /// <summary>
    /// Проверяет, что все свойства и поля у Tiger устанавливаются правильно.
    /// </summary>
    [Test]
    public void TigerTest()
    {
        var tiger = new Tiger(103, 15);

        Assert.That(tiger.Number, Is.EqualTo(103));
        Assert.That(tiger.Name, Is.EqualTo("Тигр"));
        Assert.That(tiger.Food, Is.EqualTo(15));
        Assert.That(tiger.IsHealthy, Is.True);
        Assert.That(tiger, Is.InstanceOf<Predator>());
    }

    /// <summary>
    /// Проверяет, что все свойства и поля у Wolf устанавливаются правильно.
    /// </summary>
    [Test]
    public void WolfTest()
    {
        var wolf = new Wolf(104, 8);

        Assert.That(wolf.Number, Is.EqualTo(104));
        Assert.That(wolf.Name, Is.EqualTo("Волк"));
        Assert.That(wolf.Food, Is.EqualTo(8));
        Assert.That(wolf.IsHealthy, Is.True);
        Assert.That(wolf, Is.InstanceOf<Predator>());
    }
}
