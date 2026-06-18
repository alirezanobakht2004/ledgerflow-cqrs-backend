using LedgerFlow.Domain.Entities;
using LedgerFlow.Domain.Enums;

namespace LedgerFlow.Tests;

public sealed class OrderTests
{
    [Fact]
    public void Create_Should_Calculate_Total_Amount()
    {
        var order = Order.Create("user-1", new[]
        {
            new OrderItem("A", "Item A", 2, 50_000),
            new OrderItem("B", "Item B", 1, 25_000)
        });

        Assert.Equal(125_000, order.TotalAmount);
        Assert.Equal(OrderStatus.Pending, order.Status);
    }

    [Fact]
    public void MarkPaid_Should_Change_Status_To_Paid()
    {
        var order = Order.Create("user-1", new[] { new OrderItem("A", "Item A", 1, 50_000) });

        order.MarkPaid();

        Assert.Equal(OrderStatus.Paid, order.Status);
        Assert.NotNull(order.PaidAtUtc);
    }
}
