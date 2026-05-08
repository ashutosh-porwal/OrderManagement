using MediatR;
using ProductService.Application.DTOs;

namespace ProductService.Application.Features.Products.GetAllProducts;

public record GetAllProductsQuery : IRequest<List<ProductResponse>>;
