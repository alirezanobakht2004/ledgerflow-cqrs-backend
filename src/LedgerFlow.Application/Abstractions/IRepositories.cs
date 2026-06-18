using LedgerFlow.Domain.Entities;

namespace LedgerFlow.Application.Abstractions;

public interface IOrderRepository
{
    Task AddAsync(Order order, CancellationToken cancellationToken);
    Task<Order?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken);
}

public interface IWalletRepository
{
    Task<Wallet?> GetByCustomerIdAsync(string customerId, CancellationToken cancellationToken);
    Task AddAsync(Wallet wallet, CancellationToken cancellationToken);
}

public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
