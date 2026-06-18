using LedgerFlow.Application.DTOs;
using LedgerFlow.Application.Events;

namespace LedgerFlow.Application.Abstractions;

public interface IOrderReadModelStore
{
    Task<OrderReadModel?> GetAsync(Guid orderId, CancellationToken cancellationToken);
    Task UpsertCreatedAsync(OrderCreatedIntegrationEvent integrationEvent, CancellationToken cancellationToken);
    Task MarkPaidAsync(OrderPaidIntegrationEvent integrationEvent, CancellationToken cancellationToken);
}

public interface IWalletReadModelStore
{
    Task<WalletReadModel?> GetAsync(string customerId, CancellationToken cancellationToken);
    Task UpsertAsync(string customerId, decimal balance, CancellationToken cancellationToken);
}

public interface IAuditLogStore
{
    Task AppendAsync(IntegrationEvent integrationEvent, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<AuditLogReadModel>> GetByAggregateAsync(string aggregateId, CancellationToken cancellationToken);
}
