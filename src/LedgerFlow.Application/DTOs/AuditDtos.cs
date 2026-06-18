namespace LedgerFlow.Application.DTOs;

public sealed record AuditLogReadModel(
    string Id,
    string AggregateId,
    string EventType,
    DateTime CreatedAtUtc,
    string PayloadJson);
