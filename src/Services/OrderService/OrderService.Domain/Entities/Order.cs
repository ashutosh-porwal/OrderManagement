using OrderService.Domain.Exceptions;

namespace OrderService.Domain.Entities;

public class Order
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Status { get; private set; } = OrderStatuses.Pending;
    public decimal TotalAmount { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private readonly List<OrderItem> _items = [];
    public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();

    private Order() { }

    public static Order Create(Guid userId, List<OrderItem> items)
    {
        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Status = OrderStatuses.Pending,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        foreach (var item in items)
        {
            item.AssignOrder(order.Id);
            order._items.Add(item);
        }

        order.TotalAmount = order._items.Sum(i => i.Subtotal);
        return order;
    }

    public void Cancel()
    {
        if (Status != OrderStatuses.Pending && Status != OrderStatuses.Confirmed)
            throw new OrderCannotBeCancelledException(Id, Status);

        Status = OrderStatuses.Cancelled;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateStatus(string newStatus)
    {
        if (!OrderStatuses.IsValid(newStatus))
            throw new InvalidOrderStatusException(newStatus);

        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;
    }
}
