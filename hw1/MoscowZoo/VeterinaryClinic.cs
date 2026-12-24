namespace MoscowZoo;

/// <summary>
/// Базовая реализация классак ветеринарной клиники.
/// </summary>
public class VeterinaryClinic : IVeterinaryClinic
{
    /// <summary>
    /// Проверка здоровья.
    /// </summary>
    /// <param name="animal">Животное, чье состояние надо проверить</param>
    /// <returns></returns>
    public bool CheckHealth(Animal animal)
    {
        return animal.IsHealthy;  // Просто возвращаем значение свойства IsHealthy.
    }
}
