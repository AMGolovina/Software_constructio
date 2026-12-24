namespace MoscowZoo;

/// <summary>
/// Контракт для работы с Zoo.
/// </summary>
public interface IZoo
{
    bool AddAnimal(Animal animal); // Принять животное на баланс зоопарка.
    int CalculateTotalFood();  // Вся еда в день.
    IEnumerable<Herbo> GetContactZooAnimals();  // Можно ли в контактный зоопарк.
    IEnumerable<IInventory> GetInventory();  // Весь список "инветаризационных вещей".
}
