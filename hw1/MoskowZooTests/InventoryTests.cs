using MoscowZoo;

namespace MoskowZooTests;

/// <summary>
/// Тесты для проверки корректности создания и свойств инвентаря.
/// </summary>
public class InventoryTests
{
    /// <summary>
    /// Проверяет, что все свойства и поля у Table устанавливаются правильно.
    /// </summary>
    [Test]
    public void TableTest()
    {
        var table = new Table(201);

        Assert.That(table.Number, Is.EqualTo(201));
        Assert.That(table.Name, Is.EqualTo("Стол"));
        Assert.That(table, Is.InstanceOf<Thing>());
    }

    /// <summary>
    /// Проверяет, что все свойства и поля у Computer устанавливаются правильно.
    /// </summary>
    [Test]
    public void ComputerTest()
    {
        var computer = new Computer(202);

        Assert.That(computer.Number, Is.EqualTo(202));
        Assert.That(computer.Name, Is.EqualTo("Компьютер"));
        Assert.That(computer, Is.InstanceOf<Thing>());
    }
}
