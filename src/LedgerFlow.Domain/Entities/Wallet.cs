namespace LedgerFlow.Domain.Entities;

public sealed class Wallet
{
    private readonly List<WalletTransaction> _transactions = [];

    private Wallet() { }

    private Wallet(string customerId)
    {
        if (string.IsNullOrWhiteSpace(customerId)) throw new ArgumentException("Customer id is required.", nameof(customerId));

        Id = Guid.NewGuid();
        CustomerId = customerId.Trim();
        Balance = 0;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string CustomerId { get; private set; } = string.Empty;
    public decimal Balance { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public IReadOnlyCollection<WalletTransaction> Transactions => _transactions.AsReadOnly();

    public static Wallet Open(string customerId) => new(customerId);

    public void Credit(decimal amount, string reason)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Credit amount must be positive.");
        Balance += amount;
        _transactions.Add(new WalletTransaction(Id, amount, "Credit", reason));
    }

    public void Debit(decimal amount, string reason)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Debit amount must be positive.");
        if (Balance < amount) throw new InvalidOperationException("Insufficient wallet balance.");
        Balance -= amount;
        _transactions.Add(new WalletTransaction(Id, -amount, "Debit", reason));
    }
}
