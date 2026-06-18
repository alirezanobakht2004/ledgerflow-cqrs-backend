namespace LedgerFlow.Domain.Entities;

public sealed class WalletTransaction
{
    private WalletTransaction() { }

    public WalletTransaction(Guid walletId, decimal amount, string type, string reason)
    {
        Id = Guid.NewGuid();
        WalletId = walletId;
        Amount = amount;
        Type = type;
        Reason = reason;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid WalletId { get; private set; }
    public decimal Amount { get; private set; }
    public string Type { get; private set; } = string.Empty;
    public string Reason { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }
}
