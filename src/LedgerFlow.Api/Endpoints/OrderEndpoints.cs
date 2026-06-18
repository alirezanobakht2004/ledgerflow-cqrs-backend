using LedgerFlow.Application.DTOs;
using LedgerFlow.Application.Orders;

namespace LedgerFlow.Api.Endpoints;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/orders").WithTags("Orders");

        group.MapPost("/", async (
            CreateOrderRequest request,
            CreateOrderCommandHandler handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(request, cancellationToken);
            return result.IsSuccess
                ? Results.Created($"/api/orders/{result.Value!.OrderId}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        })
        .WithName("CreateOrder")
        .WithOpenApi();

        group.MapGet("/{orderId:guid}", async (
            Guid orderId,
            GetOrderQueryHandler handler,
            CancellationToken cancellationToken) =>
        {
            var order = await handler.HandleAsync(orderId, cancellationToken);
            return order is null ? Results.NotFound() : Results.Ok(order);
        })
        .WithName("GetOrder")
        .WithOpenApi();

        group.MapPost("/{orderId:guid}/pay", async (
            Guid orderId,
            PayOrderRequest request,
            PayOrderCommandHandler handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(orderId, request.CustomerId, cancellationToken);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("PayOrder")
        .WithOpenApi();

        return app;
    }
}
