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
}