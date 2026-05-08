using OrderService.Application.DTOs;

namespace OrderService.Application.Interfaces;

public interface IProductServiceClient
{
    Task<ProductStockDto> GetProductAsync(Guid productId, CancellationToken ct = default);
}
