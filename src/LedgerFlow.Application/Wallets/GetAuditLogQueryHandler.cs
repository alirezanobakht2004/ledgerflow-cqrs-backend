using LedgerFlow.Application.Abstractions;
using LedgerFlow.Application.DTOs;

namespace LedgerFlow.Application.Wallets;

public sealed class GetAuditLogQueryHandler(IAuditLogStore auditLogStore)
{
    public Task<IReadOnlyCollection<AuditLogReadModel>> HandleAsync(string aggregateId, CancellationToken cancellationToken) =>
        auditLogStore.GetByAggregateAsync(aggregateId, cancellationToken);
}
