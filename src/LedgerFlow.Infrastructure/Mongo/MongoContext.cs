using LedgerFlow.Application.DTOs;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace LedgerFlow.Infrastructure.Mongo;

public sealed class MongoContext
{
    public MongoContext(IOptions<MongoOptions> options)
    {
        var client = new MongoClient(options.Value.ConnectionString);
        var database = client.GetDatabase(options.Value.DatabaseName);

        Orders = database.GetCollection<OrderDocument>("orders");
        Wallets = database.GetCollection<WalletDocument>("wallets");
        AuditLogs = database.GetCollection<AuditLogDocument>("auditLogs");
    }

    public IMongoCollection<OrderDocument> Orders { get; }
    public IMongoCollection<WalletDocument> Wallets { get; }
    public IMongoCollection<AuditLogDocument> AuditLogs { get; }
}

public sealed record OrderDocument(
    Guid Id,
    string CustomerId,
    string Status,
    decimal TotalAmount,
    DateTime CreatedAtUtc,
    DateTime? PaidAtUtc,
    IReadOnlyCollection<OrderItemReadModel> Items);

public sealed record WalletDocument(
    string CustomerId,
    decimal Balance,
    DateTime UpdatedAtUtc);

public sealed record AuditLogDocument(
    string Id,
    string AggregateId,
    string EventType,
    DateTime CreatedAtUtc,
    string PayloadJson);
