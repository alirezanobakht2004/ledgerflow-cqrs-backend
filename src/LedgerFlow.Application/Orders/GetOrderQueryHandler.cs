using LedgerFlow.Application.Abstractions;
using LedgerFlow.Application.DTOs;

namespace LedgerFlow.Application.Orders;

public sealed class GetOrderQueryHandler(IOrderReadModelStore orderReadModelStore)
{
    public Task<OrderReadModel?> HandleAsync(Guid orderId, CancellationToken cancellationToken) =>
        orderReadModelStore.GetAsync(orderId, cancellationToken);
}
