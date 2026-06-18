using LedgerFlow.Domain.Entities;

namespace LedgerFlow.Tests;

public sealed class WalletTests
{
    [Fact]
    public void Debit_Should_Decrease_Balance_When_Funds_Are_Available()
    {
        var wallet = Wallet.Open("user-1");
        wallet.Credit(100_000, "test credit");

        wallet.Debit(40_000, "test debit");

        Assert.Equal(60_000, wallet.Balance);
    }

    [Fact]
    public void Debit_Should_Throw_When_Funds_Are_Not_Available()
    {
        var wallet = Wallet.Open("user-1");
        wallet.Credit(10_000, "test credit");

        Assert.Throws<InvalidOperationException>(() => wallet.Debit(20_000, "test debit"));
    }
}
