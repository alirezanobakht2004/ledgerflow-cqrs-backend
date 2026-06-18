using LedgerFlow.Application.Wallets;

namespace LedgerFlow.Api.Endpoints;

public static class AuditEndpoints
{
    public static IEndpointRouteBuilder MapAuditEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/audit").WithTags("Audit");

        group.MapGet("/{aggregateId}", async (
            string aggregateId,
            GetAuditLogQueryHandler handler,
            CancellationToken cancellationToken) =>
        {
            var logs = await handler.HandleAsync(aggregateId, cancellationToken);
            return Results.Ok(logs);
        })
        .WithName("GetAuditLogs")
        .WithOpenApi();

        return app;
    }
}
