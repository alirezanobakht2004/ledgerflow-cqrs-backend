using LedgerFlow.Application.Events;

namespace LedgerFlow.Application.Abstractions;

public interface IEventBus
{
    Task PublishAsync(IntegrationEvent integrationEvent, CancellationToken cancellationToken);
}
