namespace LedgerFlow.Infrastructure.Messaging;

public sealed record EventEnvelope(string EventType, string PayloadJson);
