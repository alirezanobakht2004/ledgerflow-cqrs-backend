using LedgerFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LedgerFlow.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Wallet> Wallets => Set<Wallet>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureOrders(modelBuilder.Entity<Order>());
        ConfigureOrderItems(modelBuilder.Entity<OrderItem>());
        ConfigureWallets(modelBuilder.Entity<Wallet>());
        ConfigureWalletTransactions(modelBuilder.Entity<WalletTransaction>());
    }

    private static void ConfigureOrders(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(order => order.Id);
        builder.Property(order => order.CustomerId).HasMaxLength(80).IsRequired();
        builder.Property(order => order.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(order => order.CreatedAtUtc).IsRequired();
        builder.Property(order => order.PaidAtUtc);

        builder.HasMany(order => order.Items)
            .WithOne()
            .HasForeignKey("OrderId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(order => order.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
    }

    private static void ConfigureOrderItems(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems");
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Sku).HasMaxLength(80).IsRequired();
        builder.Property(item => item.Name).HasMaxLength(160).IsRequired();
        builder.Property(item => item.Quantity).IsRequired();
        builder.Property(item => item.UnitPrice).HasColumnType("decimal(18,2)").IsRequired();
    }

    private static void ConfigureWallets(EntityTypeBuilder<Wallet> builder)
    {
        builder.ToTable("Wallets");
        builder.HasKey(wallet => wallet.Id);
        builder.HasIndex(wallet => wallet.CustomerId).IsUnique();
        builder.Property(wallet => wallet.CustomerId).HasMaxLength(80).IsRequired();
        builder.Property(wallet => wallet.Balance).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(wallet => wallet.CreatedAtUtc).IsRequired();

        builder.HasMany(wallet => wallet.Transactions)
            .WithOne()
            .HasForeignKey(transaction => transaction.WalletId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(wallet => wallet.Transactions).UsePropertyAccessMode(PropertyAccessMode.Field);
    }

    private static void ConfigureWalletTransactions(EntityTypeBuilder<WalletTransaction> builder)
    {
        builder.ToTable("WalletTransactions");
        builder.HasKey(transaction => transaction.Id);
        builder.Property(transaction => transaction.Amount).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(transaction => transaction.Type).HasMaxLength(30).IsRequired();
        builder.Property(transaction => transaction.Reason).HasMaxLength(240).IsRequired();
        builder.Property(transaction => transaction.CreatedAtUtc).IsRequired();
    }
}
