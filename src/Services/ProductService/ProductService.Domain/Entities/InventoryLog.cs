namespace ProductService.Domain.Entities;

public class InventoryLog
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public int QuantityChange { get; private set; }
    public string Reason { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    private InventoryLog() { }

    public static InventoryLog Create(Guid productId, int quantityChange, string reason)
    {
        return new InventoryLog
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            QuantityChange = quantityChange,
            Reason = reason,
            CreatedAt = DateTime.UtcNow
        };
    }
}
