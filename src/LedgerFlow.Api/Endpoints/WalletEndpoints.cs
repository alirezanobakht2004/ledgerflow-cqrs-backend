using LedgerFlow.Application.DTOs;
using LedgerFlow.Application.Wallets;

namespace LedgerFlow.Api.Endpoints;

public static class WalletEndpoints
{
    public static IEndpointRouteBuilder MapWalletEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/wallets").WithTags("Wallets");

        group.MapPost("/{customerId}/credit", async (
            string customerId,
            CreditWalletRequest request,
            CreditWalletCommandHandler handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(customerId, request, cancellationToken);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("CreditWallet")
        .WithOpenApi();

        group.MapGet("/{customerId}", async (
            string customerId,
            GetWalletQueryHandler handler,
            CancellationToken cancellationToken) =>
        {
            var wallet = await handler.HandleAsync(customerId, cancellationToken);
            return wallet is null ? Results.NotFound() : Results.Ok(wallet);
        })
        .WithName("GetWallet")
        .WithOpenApi();

        return app;
    }
}
