using System.Text;
using System.Text.Json;
using LedgerFlow.Application.Abstractions;
using LedgerFlow.Application.Events;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace LedgerFlow.Infrastructure.Messaging;

public sealed class RabbitMqProjectionWorker(
    IServiceProvider serviceProvider,
    IOptions<RabbitMqOptions> options,
    ILogger<RabbitMqProjectionWorker> logger) : BackgroundService
{
    private IConnection? _connection;
    private IModel? _channel;

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var rabbitOptions = options.Value;
        var factory = new ConnectionFactory
        {
            HostName = rabbitOptions.HostName,
            UserName = rabbitOptions.UserName,
            Password = rabbitOptions.Password,
            DispatchConsumersAsync = false
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        _channel.ExchangeDeclare(rabbitOptions.ExchangeName, ExchangeType.Fanout, durable: true);
        _channel.QueueDeclare(rabbitOptions.QueueName, durable: true, exclusive: false, autoDelete: false);
        _channel.QueueBind(rabbitOptions.QueueName, rabbitOptions.ExchangeName, routingKey: string.Empty);
        _channel.BasicQos(prefetchSize: 0, prefetchCount: 10, global: false);

        var consumer = new EventingBasicConsumer(_channel);
        consumer.Received += (_, args) => HandleMessageAsync(args, stoppingToken).GetAwaiter().GetResult();

        _channel.BasicConsume(rabbitOptions.QueueName, autoAck: false, consumer);
        logger.LogInformation("RabbitMQ projection worker started. Queue: {Queue}", rabbitOptions.QueueName);

        return Task.CompletedTask;
    }

    private async Task HandleMessageAsync(BasicDeliverEventArgs args, CancellationToken cancellationToken)
    {
        if (_channel is null) return;

        try
        {
            var json = Encoding.UTF8.GetString(args.Body.ToArray());
            var envelope = JsonSerializer.Deserialize<EventEnvelope>(json)
                ?? throw new InvalidOperationException("Invalid event envelope.");

            using var scope = serviceProvider.CreateScope();
            var orderStore = scope.ServiceProvider.GetRequiredService<IOrderReadModelStore>();
            var walletStore = scope.ServiceProvider.GetRequiredService<IWalletReadModelStore>();
            var auditStore = scope.ServiceProvider.GetRequiredService<IAuditLogStore>();

            switch (envelope.EventType)
            {
                case nameof(OrderCreatedIntegrationEvent):
                {
                    var integrationEvent = JsonSerializer.Deserialize<OrderCreatedIntegrationEvent>(envelope.PayloadJson)!;
                    await orderStore.UpsertCreatedAsync(integrationEvent, cancellationToken);
                    await auditStore.AppendAsync(integrationEvent, cancellationToken);
                    break;
                }
                case nameof(OrderPaidIntegrationEvent):
                {
                    var integrationEvent = JsonSerializer.Deserialize<OrderPaidIntegrationEvent>(envelope.PayloadJson)!;
                    await orderStore.MarkPaidAsync(integrationEvent, cancellationToken);
                    await auditStore.AppendAsync(integrationEvent, cancellationToken);
                    break;
                }
                case nameof(WalletCreditedIntegrationEvent):
                {
                    var integrationEvent = JsonSerializer.Deserialize<WalletCreditedIntegrationEvent>(envelope.PayloadJson)!;
                    await walletStore.UpsertAsync(integrationEvent.CustomerId, integrationEvent.Balance, cancellationToken);
                    await auditStore.AppendAsync(integrationEvent, cancellationToken);
                    break;
                }
                case nameof(WalletDebitedIntegrationEvent):
                {
                    var integrationEvent = JsonSerializer.Deserialize<WalletDebitedIntegrationEvent>(envelope.PayloadJson)!;
                    await walletStore.UpsertAsync(integrationEvent.CustomerId, integrationEvent.Balance, cancellationToken);
                    await auditStore.AppendAsync(integrationEvent, cancellationToken);
                    break;
                }
                default:
                    logger.LogWarning("Unknown event type: {EventType}", envelope.EventType);
                    break;
            }

            _channel.BasicAck(args.DeliveryTag, multiple: false);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to project RabbitMQ message.");
            _channel.BasicNack(args.DeliveryTag, multiple: false, requeue: true);
        }
    }

    public override void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
        base.Dispose();
    }
}
