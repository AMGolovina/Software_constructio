using Microsoft.Extensions.DependencyInjection;

namespace MoscowZoo;

class Program
{
    static void Main(string[] args)
    {
        // Все зависимости регистрируются в одном месте, а сервисы получают их через конструктор.
        using var provider = new ServiceCollection()
            .AddSingleton<IVeterinaryClinic, VeterinaryClinic>()
            .AddSingleton<IZoo, Zoo>()
            .AddSingleton<TextReader>(Console.In)
            .AddSingleton<TextWriter>(Console.Out)
            .AddTransient<ZooMenu>()
            .BuildServiceProvider();

        provider.GetRequiredService<ZooMenu>().Run();
    }
}
