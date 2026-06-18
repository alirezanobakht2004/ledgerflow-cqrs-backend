using System.Text;
using System.Text.Json;
using LedgerFlow.Application.Abstractions;
using LedgerFlow.Application.Events;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace LedgerFlow.Infrastructure.Messaging;

public sealed class RabbitMqEventBus : IEventBus, IDisposable
{
    private readonly RabbitMqOptions _options;
    private readonly IConnection _connection;
    private readonly IModel _channel;

    public RabbitMqEventBus(IOptions<RabbitMqOptions> options)
    {
        _options = options.Value;
        var factory = new ConnectionFactory
        {
            HostName = _options.HostName,
            UserName = _options.UserName,
            Password = _options.Password,
            DispatchConsumersAsync = false
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        _channel.ExchangeDeclare(_options.ExchangeName, ExchangeType.Fanout, durable: true);
    }

    public Task PublishAsync(IntegrationEvent integrationEvent, CancellationToken cancellationToken)
    {
        var envelope = new EventEnvelope(
            integrationEvent.EventType,
            JsonSerializer.Serialize(integrationEvent, integrationEvent.GetType()));

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(envelope));
        var properties = _channel.CreateBasicProperties();
        properties.Persistent = true;
        properties.MessageId = integrationEvent.EventId;
        properties.Type = integrationEvent.EventType;
        properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());

        _channel.BasicPublish(
            exchange: _options.ExchangeName,
            routingKey: string.Empty,
            mandatory: false,
            basicProperties: properties,
            body: body);

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _channel.Dispose();
        _connection.Dispose();
    }
}
