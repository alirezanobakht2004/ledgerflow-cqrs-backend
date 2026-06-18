using LedgerFlow.Domain.Enums;

namespace LedgerFlow.Domain.Entities;

public sealed class Order
{
    private readonly List<OrderItem> _items = [];

    private Order() { }

    private Order(string customerId, IEnumerable<OrderItem> items)
    {
        if (string.IsNullOrWhiteSpace(customerId)) throw new ArgumentException("Customer id is required.", nameof(customerId));

        Id = Guid.NewGuid();
        CustomerId = customerId.Trim();
        Status = OrderStatus.Pending;
        CreatedAtUtc = DateTime.UtcNow;
        _items.AddRange(items);

        if (_items.Count == 0) throw new InvalidOperationException("Order must contain at least one item.");
    }

    public Guid Id { get; private set; }
    public string CustomerId { get; private set; } = string.Empty;
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? PaidAtUtc { get; private set; }
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public decimal TotalAmount => _items.Sum(item => item.Total);

    public static Order Create(string customerId, IEnumerable<OrderItem> items) => new(customerId, items);

    public void MarkPaid()
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Only pending orders can be paid.");

        Status = OrderStatus.Paid;
        PaidAtUtc = DateTime.UtcNow;
    }
}
