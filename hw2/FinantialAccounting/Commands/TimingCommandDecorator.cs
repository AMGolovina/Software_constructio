using System.Diagnostics;

namespace FinantialAccounting.Commands;

public class TimingCommandDecorator : ICommand
{
    private readonly ICommand _command;

    public TimingCommandDecorator(ICommand command)
    {
        _command = command;
    }

    public void Execute()
    {
        var sw = Stopwatch.StartNew();
        try { _command.Execute(); }
        finally
        {
            sw.Stop();
            Console.WriteLine($"Время выполнения: {sw.ElapsedMilliseconds} мс");
        }
    }
}
