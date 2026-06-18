using LedgerFlow.Application.Abstractions;
using LedgerFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LedgerFlow.Infrastructure.Persistence;

public sealed class OrderRepository(AppDbContext dbContext) : IOrderRepository
{
    public async Task AddAsync(Order order, CancellationToken cancellationToken) =>
        await dbContext.Orders.AddAsync(order, cancellationToken);

    public Task<Order?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken) =>
        dbContext.Orders
            .Include(order => order.Items)
            .FirstOrDefaultAsync(order => order.Id == orderId, cancellationToken);
}

public sealed class WalletRepository(AppDbContext dbContext) : IWalletRepository
{
    public Task<Wallet?> GetByCustomerIdAsync(string customerId, CancellationToken cancellationToken) =>
        dbContext.Wallets
            .Include(wallet => wallet.Transactions)
            .FirstOrDefaultAsync(wallet => wallet.CustomerId == customerId, cancellationToken);

    public async Task AddAsync(Wallet wallet, CancellationToken cancellationToken) =>
        await dbContext.Wallets.AddAsync(wallet, cancellationToken);
}

public sealed class UnitOfWork(AppDbContext dbContext) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken) =>
        await dbContext.SaveChangesAsync(cancellationToken);
}
