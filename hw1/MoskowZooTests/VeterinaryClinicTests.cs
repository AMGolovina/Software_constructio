using MoscowZoo;

namespace MoskowZooTests;

/// <summary>
/// Тесты для проверки работы ветеринарной клиники.
/// </summary>
[TestFixture]
public class VeterinaryClinicTests
{
    private IVeterinaryClinic _clinic = null!;

    [SetUp]
    public void Setup()
    {
        _clinic = new VeterinaryClinic();
    }

    /// <summary>
    /// Проверяет, что метод CheckHealth возвращает true для здорового животного.
    /// </summary>
    [Test]
    public void GoodHealthTest()
    {
        var animal = new Tiger(1, 15) { IsHealthy = true };
        var result = _clinic.CheckHealth(animal);
        Assert.That(result, Is.True);
    }

    /// <summary>
    /// Проверяет, что метод CheckHealth возвращает false для нездорового животного.
    /// </summary>
    [Test]
    public void BadHealthTest()
    {
        var animal = new Tiger(1, 15) { IsHealthy = false };
        var result = _clinic.CheckHealth(animal);
        Assert.That(result, Is.False);
    }
}
