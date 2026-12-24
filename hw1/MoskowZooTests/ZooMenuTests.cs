using MoscowZoo;

namespace MoskowZooTests;

public class ZooMenuTests
{
    [Test]
    public void MenuAcceptsHealthyAnimalsAndDisplaysReports()
    {
        using var input = new StringReader("1\n2\n10\n2\n8\n1\n1\n4\n11\n5\n0\n2\n3\n4\n0\n");
        using var output = new StringWriter();
        var menu = new ZooMenu(new Zoo(new VeterinaryClinic()), input, output);
        menu.Run();
        string text = output.ToString();
        Assert.That(text, Does.Contain("Животное принято.").And.Contain("Животное не принято"));
        Assert.That(text, Does.Contain("Животных: 1").And.Contain("Еды в день: 2 кг"));
        Assert.That(text, Does.Contain("№ 10 — Кролик").And.Contain("№ 101 — Стол"));
    }

    [Test]
    public void InvalidInputAndDuplicateNumbersLeaveCollectionUnchanged()
    {
        IZoo zoo = new Zoo(new VeterinaryClinic());
        using var input = new StringReader("7\n1\n9\n3\n101\n-1\n9\n1\n1\n3\n12\n9\n1\n1\n4\n12\n1\n1\n2\n0\n");
        using var output = new StringWriter();
        new ZooMenu(zoo, input, output).Run();
        Assert.That(zoo.GetInventory().OfType<Animal>().Count(), Is.EqualTo(1));
        Assert.That(zoo.CalculateTotalFood(), Is.EqualTo(9));
        Assert.That(output.ToString(), Does.Contain("Некорректное число."));
    }

    [Test]
    public void AnimalValidationAndEndOfInput()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Tiger(-1, 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Wolf(1, -3));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Rabbit(1, 2, 11));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Table(0));
        using var output = new StringWriter();
        new ZooMenu(new Zoo(new VeterinaryClinic()), new StringReader("1\n"), output).Run();
        Assert.That(output.ToString(), Does.Contain("Вид:"));
    }
}
