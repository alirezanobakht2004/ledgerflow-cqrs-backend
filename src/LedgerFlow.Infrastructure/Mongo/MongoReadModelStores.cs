using System.Text.Json;
using LedgerFlow.Application.Abstractions;
using LedgerFlow.Application.DTOs;
using LedgerFlow.Application.Events;
using MongoDB.Driver;

namespace LedgerFlow.Infrastructure.Mongo;

public sealed class MongoOrderReadModelStore(MongoContext context) : IOrderReadModelStore
{
    public async Task<OrderReadModel?> GetAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var document = await context.Orders
            .Find(order => order.Id == orderId)
            .FirstOrDefaultAsync(cancellationToken);

        return document is null
            ? null
            : new OrderReadModel(document.Id, document.CustomerId, document.Status, document.TotalAmount, document.CreatedAtUtc, document.PaidAtUtc, document.Items);
    }

    public async Task UpsertCreatedAsync(OrderCreatedIntegrationEvent integrationEvent, CancellationToken cancellationToken)
    {
        var document = new OrderDocument(
            integrationEvent.OrderId,
            integrationEvent.CustomerId,
            "Pending",
            integrationEvent.TotalAmount,
            integrationEvent.OccurredAtUtc,
            null,
            integrationEvent.Items);

        await context.Orders.ReplaceOneAsync(
            order => order.Id == integrationEvent.OrderId,
            document,
            new ReplaceOptions { IsUpsert = true },
            cancellationToken);
    }

    public async Task MarkPaidAsync(OrderPaidIntegrationEvent integrationEvent, CancellationToken cancellationToken)
    {
        var update = Builders<OrderDocument>.Update
            .Set(order => order.Status, "Paid")
            .Set(order => order.PaidAtUtc, integrationEvent.PaidAtUtc);

        await context.Orders.UpdateOneAsync(
            order => order.Id == integrationEvent.OrderId,
            update,
            cancellationToken: cancellationToken);
    }
}

public sealed class MongoWalletReadModelStore(MongoContext context) : IWalletReadModelStore
{
    public async Task<WalletReadModel?> GetAsync(string customerId, CancellationToken cancellationToken)
    {
        var document = await context.Wallets
            .Find(wallet => wallet.CustomerId == customerId)
            .FirstOrDefaultAsync(cancellationToken);

        return document is null
            ? null
            : new WalletReadModel(document.CustomerId, document.Balance, document.UpdatedAtUtc);
    }

    public async Task UpsertAsync(string customerId, decimal balance, CancellationToken cancellationToken)
    {
        var document = new WalletDocument(customerId, balance, DateTime.UtcNow);
        await context.Wallets.ReplaceOneAsync(
            wallet => wallet.CustomerId == customerId,
            document,
            new ReplaceOptions { IsUpsert = true },
            cancellationToken);
    }
}

public sealed class MongoAuditLogStore(MongoContext context) : IAuditLogStore
{
    public async Task AppendAsync(IntegrationEvent integrationEvent, CancellationToken cancellationToken)
    {
        var document = new AuditLogDocument(
            integrationEvent.EventId,
            integrationEvent.AggregateId,
            integrationEvent.EventType,
            integrationEvent.OccurredAtUtc,
            JsonSerializer.Serialize(integrationEvent, integrationEvent.GetType()));

        await context.AuditLogs.InsertOneAsync(document, cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyCollection<AuditLogReadModel>> GetByAggregateAsync(string aggregateId, CancellationToken cancellationToken)
    {
        var documents = await context.AuditLogs
            .Find(log => log.AggregateId == aggregateId)
            .SortByDescending(log => log.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return documents
            .Select(log => new AuditLogReadModel(log.Id, log.AggregateId, log.EventType, log.CreatedAtUtc, log.PayloadJson))
            .ToList();
    }
}
