namespace LedgerFlow.Infrastructure.Messaging;

public sealed class RabbitMqOptions
{
    public string HostName { get; init; } = "localhost";
    public string UserName { get; init; } = "guest";
    public string Password { get; init; } = "guest";
    public string ExchangeName { get; init; } = "ledgerflow.events";
    public string QueueName { get; init; } = "ledgerflow.projections";
}
