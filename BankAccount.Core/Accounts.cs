namespace BankAccount.Core;

public class Account
{
    public decimal Balance { get; private set; }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Indbetalingen skal være større end 0.", nameof(amount));
        }

        Balance += amount;
    }
}