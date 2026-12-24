namespace FinantialAccounting.Commands;

public class HistoryCommand
{
    private readonly Stack<ICommand> _stack = new();

    public void ExecuteCommand(ICommand command)
    {
        command.Execute();
        _stack.Push(command);
    }
}
