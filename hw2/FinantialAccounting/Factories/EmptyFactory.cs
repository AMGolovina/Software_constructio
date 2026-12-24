namespace FinantialAccounting.Factories;

public abstract class EmptyFactory<T>
{
    public abstract T Create(params object[] args);

    public void CheckArgs(params object[] args)
    {
        if (args == null)
        {
            throw new ArgumentNullException("Пусто");
        }
    }
}
