using BankAccount.Core;

namespace BankAccount.Tests;

public class AccountTests
{
    [Fact]
    public void Deposit_ValidAmount_IncreasesBalance()
    {
        // Arrange
        var account = new Account();

        // Act
        account.Deposit(250m);

        // Assert
        Assert.Equal(250m, account.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void Deposit_ZeroOrNegativeAmount_ThrowsArgumentException(decimal invalidAmount)
    {
        // Arrange
        var account = new Account();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => account.Deposit(invalidAmount));
    }

    [Fact]
    public void Withdraw_ValidAmount_DecreasesBalance()
    {
        // Arrange
        var account = new Account();
        account.Deposit(250m);

        // Act
        account.Withdraw(100m);

        // Assert
        Assert.Equal(150m, account.Balance);
    }

    [Fact]
    public void Withdraw_AmountGreaterThanBalance_ThrowsInvalidOperationException()
    {
        // Arrange
        var account = new Account();
        account.Deposit(100m);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => account.Withdraw(150m));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void Withdraw_ZeroOrNegativeAmount_ThrowsArgumentException(decimal invalidAmount)
    {
        // Arrange
        var account = new Account();
        account.Deposit(250m);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => account.Withdraw(invalidAmount));
    }

    [Fact]
    public void Transfer_ValidAmount_TransfersFunds()
    {
        // Arrange
        var account1 = new Account();
        var account2 = new Account();
        account1.Deposit(250m);

        // Act
        account1.Transfer(account2, 100m);

        // Assert
        Assert.Equal(150m, account1.Balance);
        Assert.Equal(100m, account2.Balance);
    }

    [Fact]
    public void deposit_ValidAmount_RecordsTransaction()
    {
        // Arrange
        var account = new Account();
        // Act
        account.Deposit(250m);
        account.Deposit(100m);
        // Assert
        Assert.Equal(2, account.Transactions.Count);
        Assert.Equal("Deposit", account.Transactions[0].Type);
        Assert.Equal(250m, account.Transactions[0].Amount);
        Assert.Equal("Deposit", account.Transactions[1].Type);
        Assert.Equal(100m, account.Transactions[1].Amount);
    }

    [Fact]
    public void Withdraw_ValidAmount_RecordsTransaction()
    {
        // Arrange
        var account = new Account();
        account.Deposit(250m);

        // Act
        account.Withdraw(100m); // <-- Tilføj denne linje!

        // Assert
        Assert.Equal(2, account.Transactions.Count);
        Assert.Equal("Deposit", account.Transactions[0].Type);
        Assert.Equal(250m, account.Transactions[0].Amount);
        Assert.Equal("Withdraw", account.Transactions[1].Type);
        Assert.Equal(100m, account.Transactions[1].Amount);
    }
}