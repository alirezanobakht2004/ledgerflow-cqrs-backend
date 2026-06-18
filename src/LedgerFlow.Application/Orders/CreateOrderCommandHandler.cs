using LedgerFlow.Application.Abstractions;
using LedgerFlow.Application.Common;
using LedgerFlow.Application.DTOs;
using LedgerFlow.Application.Events;
using LedgerFlow.Domain.Entities;

namespace LedgerFlow.Application.Orders;

public sealed class CreateOrderCommandHandler(
    IOrderRepository orders,
    IUnitOfWork unitOfWork,
    IEventBus eventBus)
{
    public async Task<Result<CreateOrderResponse>> HandleAsync(CreateOrderRequest request, CancellationToken cancellationToken)
    {
        if (request.Items.Count == 0)
            return Result<CreateOrderResponse>.Failure("Order must contain at least one item.");

        try
        {
            var items = request.Items.Select(item => new OrderItem(item.Sku, item.Name, item.Quantity, item.UnitPrice)).ToList();
            var order = Order.Create(request.CustomerId, items);

            await orders.AddAsync(order, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            var readItems = order.Items
                .Select(item => new OrderItemReadModel(item.Sku, item.Name, item.Quantity, item.UnitPrice, item.Total))
                .ToList();

            await eventBus.PublishAsync(
                new OrderCreatedIntegrationEvent(order.Id, order.CustomerId, order.TotalAmount, readItems),
                cancellationToken);

            return Result<CreateOrderResponse>.Success(
                new CreateOrderResponse(order.Id, order.CustomerId, order.TotalAmount, order.Status.ToString()));
        }
        catch (Exception ex)
        {
            return Result<CreateOrderResponse>.Failure(ex.Message);
        }
    }
}
