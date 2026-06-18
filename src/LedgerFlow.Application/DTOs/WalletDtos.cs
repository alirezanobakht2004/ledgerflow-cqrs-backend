namespace LedgerFlow.Application.DTOs;

public sealed record CreditWalletRequest(decimal Amount, string Reason);
public sealed record WalletReadModel(string CustomerId, decimal Balance, DateTime UpdatedAtUtc);
