namespace FinantialAccounting.Domain;

/// <summary>Посетитель отделяет экспорт от объектов доменной модели.</summary>
public interface IFinanceVisitor
{
    void Visit(BankAccount account);
    void Visit(Category category);
    void Visit(Operation operation);
}
