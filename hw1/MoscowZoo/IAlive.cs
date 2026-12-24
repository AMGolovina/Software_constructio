namespace MoscowZoo;

/// <summary>
/// Определяет принадлежности наших типов к категории «живых».
/// </summary>
public interface IAlive
{
    int Food { get; }  // Количество еды в кг в сутки.
}
