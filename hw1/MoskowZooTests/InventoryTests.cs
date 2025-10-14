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

        Assert.AreEqual(201, table.Number);
        Assert.AreEqual("Стол", table.Name);
        Assert.IsInstanceOf<Thing>(table);
    }

    /// <summary>
    /// Проверяет, что все свойства и поля у Computer устанавливаются правильно.
    /// </summary>
    [Test]
    public void ComputerTest()
    {
        var computer = new Computer(202);

        Assert.AreEqual(202, computer.Number);
        Assert.AreEqual("Компьютер", computer.Name);
        Assert.IsInstanceOf<Thing>(computer);
    }
}