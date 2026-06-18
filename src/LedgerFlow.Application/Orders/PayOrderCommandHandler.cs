using LedgerFlow.Application.Abstractions;
using LedgerFlow.Application.Common;
using LedgerFlow.Application.Events;

namespace LedgerFlow.Application.Orders;

public sealed class PayOrderCommandHandler(
    IOrderRepository orders,
    IWalletRepository wallets,
    IUnitOfWork unitOfWork,
    IEventBus eventBus)
{
    public async Task<Result<object>> HandleAsync(Guid orderId, string customerId, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(orderId, cancellationToken);
        if (order is null)
            return Result<object>.Failure("Order was not found.");

        if (!string.Equals(order.CustomerId, customerId, StringComparison.OrdinalIgnoreCase))
            return Result<object>.Failure("Order does not belong to the supplied customer.");

        var wallet = await wallets.GetByCustomerIdAsync(customerId, cancellationToken);
        if (wallet is null)
            return Result<object>.Failure("Wallet was not found.");

        try
        {
            wallet.Debit(order.TotalAmount, $"Payment for order {order.Id}");
            order.MarkPaid();

            await unitOfWork.SaveChangesAsync(cancellationToken);

            await eventBus.PublishAsync(
                new WalletDebitedIntegrationEvent(wallet.CustomerId, order.TotalAmount, wallet.Balance, order.Id),
                cancellationToken);

            await eventBus.PublishAsync(
                new OrderPaidIntegrationEvent(order.Id, order.CustomerId, order.TotalAmount, order.PaidAtUtc!.Value),
                cancellationToken);

            return Result<object>.Success(new
            {
                orderId = order.Id,
                status = order.Status.ToString(),
                walletBalance = wallet.Balance
            });
        }
        catch (Exception ex)
        {
            return Result<object>.Failure(ex.Message);
        }
    }
}
