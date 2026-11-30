namespace BankAccount.Core;

public record Transaction(DateTime Timestamp, string Type, decimal Amount);

public class Account
{
    private readonly List<Transaction> _transactions = new List<Transaction>();

    public decimal Balance { get; private set; }
    public IReadOnlyList<Transaction> Transactions => _transactions.AsReadOnly();

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Indbetalingen skal være større end 0.", nameof(amount));
        }

        Balance += amount;
        _transactions.Add(new Transaction(DateTime.Now, "Deposit", amount));
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Udbetalingen skal være større end 0.", nameof(amount));
        }
        if (amount > Balance)
        {
            throw new InvalidOperationException("Udbetalingen overstiger saldoen.");
        }

        Balance -= amount;
        _transactions.Add(new Transaction(DateTime.Now, "Withdraw", amount));
    }

    public void Transfer(Account targetAccount, decimal amount)
    {
        if (targetAccount == null)
        {
            throw new ArgumentNullException(nameof(targetAccount), "Målkontoen må ikke være null.");
        }
        if (amount <= 0)
        {
            throw new ArgumentException("Overførslen skal være større end 0.", nameof(amount));
        }
        if (amount > Balance)
        {
            throw new InvalidOperationException("Overførslen overstiger saldoen.");
        }

        Withdraw(amount);
        targetAccount.Deposit(amount);
    }
}
