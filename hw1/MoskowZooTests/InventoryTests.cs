using MoscowZoo;    

namespace MoskowZooTests;

public class InventoryTests
{
    [Test]
    public void Table_Creation_SetsCorrectProperties()
    {
        // Arrange
        int inventoryNumber = 201;

        // Act
        var table = new Table(inventoryNumber);

        // Assert
        Assert.AreEqual(inventoryNumber, table.Number);
        Assert.AreEqual("Стол", table.Name);
        Assert.IsInstanceOf<Thing>(table, "Стол должен быть наследником класса Thing.");
        Assert.IsInstanceOf<IInventory>(table, "Стол должен реализовывать интерфейс IInventory.");
    }

    [Test]
    public void Computer_Creation_SetsCorrectProperties()
    {
        // Arrange
        int inventoryNumber = 202;

        // Act
        var computer = new Computer(inventoryNumber);

        // Assert
        Assert.AreEqual(inventoryNumber, computer.Number);
        Assert.AreEqual("Компьютер", computer.Name);
        Assert.IsInstanceOf<Thing>(computer, "Компьютер должен быть наследником класса Thing.");
        Assert.IsInstanceOf<IInventory>(computer, "Компьютер должен реализовывать интерфейс IInventory.");
    }
}