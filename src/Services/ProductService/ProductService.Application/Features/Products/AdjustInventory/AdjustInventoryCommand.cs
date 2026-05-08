using MediatR;
using ProductService.Application.DTOs;

namespace ProductService.Application.Features.Products.AdjustInventory;

public record AdjustInventoryCommand(Guid ProductId, int QuantityChange, string Reason)
    : IRequest<ProductResponse>;
