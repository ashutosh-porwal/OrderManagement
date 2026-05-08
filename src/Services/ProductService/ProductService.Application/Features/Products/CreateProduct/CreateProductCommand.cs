using MediatR;
using ProductService.Application.DTOs;

namespace ProductService.Application.Features.Products.CreateProduct;

public record CreateProductCommand(string Name, string Description, decimal Price, int StockQuantity)
    : IRequest<ProductResponse>;
