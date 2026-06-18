namespace LedgerFlow.Application.DTOs;

public sealed record OrderItemRequest(string Sku, string Name, int Quantity, decimal UnitPrice);
public sealed record CreateOrderRequest(string CustomerId, IReadOnlyCollection<OrderItemRequest> Items);
public sealed record CreateOrderResponse(Guid OrderId, string CustomerId, decimal TotalAmount, string Status);
public sealed record PayOrderRequest(string CustomerId);

public sealed record OrderItemReadModel(string Sku, string Name, int Quantity, decimal UnitPrice, decimal Total);

public sealed record OrderReadModel(
    Guid OrderId,
    string CustomerId,
    string Status,
    decimal TotalAmount,
    DateTime CreatedAtUtc,
    DateTime? PaidAtUtc,
    IReadOnlyCollection<OrderItemReadModel> Items);
