using LedgerFlow.Application.Abstractions;
using LedgerFlow.Application.DTOs;

namespace LedgerFlow.Application.Wallets;

public sealed class GetWalletQueryHandler(IWalletReadModelStore walletReadModelStore)
{
    public Task<WalletReadModel?> HandleAsync(string customerId, CancellationToken cancellationToken) =>
        walletReadModelStore.GetAsync(customerId, cancellationToken);
}
