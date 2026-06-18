using LedgerFlow.Application.Abstractions;
using LedgerFlow.Infrastructure.Messaging;
using LedgerFlow.Infrastructure.Mongo;
using LedgerFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LedgerFlow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("SqlServer"));
        });

        services.Configure<MongoOptions>(configuration.GetSection("Mongo"));
        services.Configure<RabbitMqOptions>(configuration.GetSection("RabbitMq"));

        services.AddSingleton<MongoContext>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IWalletRepository, WalletRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IOrderReadModelStore, MongoOrderReadModelStore>();
        services.AddScoped<IWalletReadModelStore, MongoWalletReadModelStore>();
        services.AddScoped<IAuditLogStore, MongoAuditLogStore>();
        services.AddSingleton<IEventBus, RabbitMqEventBus>();
        services.AddHostedService<RabbitMqProjectionWorker>();

        return services;
    }
}
