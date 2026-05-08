using MediatR;
using ProductService.Application.DTOs;
using ProductService.Domain.Interfaces;

namespace ProductService.Application.Features.Products.GetAllProducts;

public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, List<ProductResponse>>
{
    private readonly IProductRepository _products;

    public GetAllProductsQueryHandler(IProductRepository products) => _products = products;

    public async Task<List<ProductResponse>> Handle(GetAllProductsQuery query, CancellationToken ct)
    {
        var products = await _products.GetAllAsync(ct);
        return products
            .Select(p => new ProductResponse(p.Id, p.Name, p.Description, p.Price, p.StockQuantity, p.CreatedAt))
            .ToList();
    }
}
