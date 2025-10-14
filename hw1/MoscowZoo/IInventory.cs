namespace MoscowZoo;

/// <summary>
/// Определяет принадлежности наших типов к категории «инвентаризационная вещь».
/// </summary>
public interface IInventory
{
    int Number { get; }  // Уникальный номер инвентаризуемой сущности.
}