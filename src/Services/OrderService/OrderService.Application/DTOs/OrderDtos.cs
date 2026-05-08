namespace OrderService.Application.DTOs;

public record PlaceOrderRequest(List<OrderItemRequest> Items);

public record OrderItemRequest(Guid ProductId, int Quantity);

public record UpdateOrderStatusRequest(string Status);

public record OrderResponse(
    Guid Id,
    Guid UserId,
    string Status,
    decimal TotalAmount,
    DateTime CreatedAt,
    List<OrderItemResponse> Items);

public record OrderItemResponse(
    Guid Id,
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    decimal Subtotal);

public record ProductStockDto(Guid Id, string Name, decimal Price, int StockQuantity);
