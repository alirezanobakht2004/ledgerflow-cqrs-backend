using LedgerFlow.Application.Abstractions;
using LedgerFlow.Application.Common;
using LedgerFlow.Application.DTOs;
using LedgerFlow.Application.Events;
using LedgerFlow.Domain.Entities;

namespace LedgerFlow.Application.Wallets;

public sealed class CreditWalletCommandHandler(
    IWalletRepository wallets,
    IUnitOfWork unitOfWork,
    IEventBus eventBus)
{
    public async Task<Result<WalletReadModel>> HandleAsync(string customerId, CreditWalletRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var wallet = await wallets.GetByCustomerIdAsync(customerId, cancellationToken);

            if (wallet is null)
            {
                wallet = Wallet.Open(customerId);
                await wallets.AddAsync(wallet, cancellationToken);
            }

            wallet.Credit(request.Amount, request.Reason);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            await eventBus.PublishAsync(
                new WalletCreditedIntegrationEvent(wallet.CustomerId, request.Amount, wallet.Balance),
                cancellationToken);

            return Result<WalletReadModel>.Success(new WalletReadModel(wallet.CustomerId, wallet.Balance, DateTime.UtcNow));
        }
        catch (Exception ex)
        {
            return Result<WalletReadModel>.Failure(ex.Message);
        }
    }
}
