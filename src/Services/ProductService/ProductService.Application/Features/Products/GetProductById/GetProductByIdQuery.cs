using MediatR;
using ProductService.Application.DTOs;

namespace ProductService.Application.Features.Products.GetProductById;

public record GetProductByIdQuery(Guid ProductId) : IRequest<ProductResponse>;
