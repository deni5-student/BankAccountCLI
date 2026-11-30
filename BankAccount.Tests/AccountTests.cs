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
}