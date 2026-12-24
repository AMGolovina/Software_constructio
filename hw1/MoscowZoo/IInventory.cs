namespace MoscowZoo;

/// <summary>
/// Определяет принадлежности наших типов к категории «инвентаризационная вещь».
/// </summary>
public interface IInventory
{
    string Name { get; }
    int Number { get; }  // Уникальный номер инвентаризуемой сущности.
}
