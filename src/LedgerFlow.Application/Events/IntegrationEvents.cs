using LedgerFlow.Application.DTOs;

namespace LedgerFlow.Application.Events;

public abstract record IntegrationEvent(string EventId, string EventType, DateTime OccurredAtUtc, string AggregateId)
{
    protected IntegrationEvent(string eventType, string aggregateId)
        : this(Guid.NewGuid().ToString("N"), eventType, DateTime.UtcNow, aggregateId)
    {
    }
}

public sealed record OrderCreatedIntegrationEvent(
    Guid OrderId,
    string CustomerId,
    decimal TotalAmount,
    IReadOnlyCollection<OrderItemReadModel> Items)
    : IntegrationEvent(nameof(OrderCreatedIntegrationEvent), OrderId.ToString());

public sealed record OrderPaidIntegrationEvent(
    Guid OrderId,
    string CustomerId,
    decimal TotalAmount,
    DateTime PaidAtUtc)
    : IntegrationEvent(nameof(OrderPaidIntegrationEvent), OrderId.ToString());

public sealed record WalletCreditedIntegrationEvent(
    string CustomerId,
    decimal Amount,
    decimal Balance)
    : IntegrationEvent(nameof(WalletCreditedIntegrationEvent), CustomerId);

public sealed record WalletDebitedIntegrationEvent(
    string CustomerId,
    decimal Amount,
    decimal Balance,
    Guid OrderId)
    : IntegrationEvent(nameof(WalletDebitedIntegrationEvent), CustomerId);
