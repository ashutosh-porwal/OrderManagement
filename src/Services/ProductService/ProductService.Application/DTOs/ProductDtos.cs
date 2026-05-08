namespace ProductService.Application.DTOs;

public record CreateProductRequest(string Name, string Description, decimal Price, int StockQuantity);

public record AdjustInventoryRequest(int QuantityChange, string Reason);

public record ProductResponse(Guid Id, string Name, string Description, decimal Price, int StockQuantity, DateTime CreatedAt);

public record InventoryLogResponse(Guid Id, Guid ProductId, int QuantityChange, string Reason, DateTime CreatedAt);
