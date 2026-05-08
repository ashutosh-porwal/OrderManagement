using MediatR;
using ProductService.Application.DTOs;
using ProductService.Domain.Entities;
using ProductService.Domain.Exceptions;
using ProductService.Domain.Interfaces;
using Shared.Contracts.Common;
using Shared.Contracts.Events;

namespace ProductService.Application.Features.Products.AdjustInventory;

public class AdjustInventoryCommandHandler : IRequestHandler<AdjustInventoryCommand, ProductResponse>
{
    private readonly IProductRepository _products;
    private readonly IInventoryLogRepository _logs;
    private readonly IUnitOfWork _uow;
    private readonly IEventBus _eventBus;

    public AdjustInventoryCommandHandler(
        IProductRepository products,
        IInventoryLogRepository logs,
        IUnitOfWork uow,
        IEventBus eventBus)
    {
        _products = products;
        _logs = logs;
        _uow = uow;
        _eventBus = eventBus;
    }

    public async Task<ProductResponse> Handle(AdjustInventoryCommand cmd, CancellationToken ct)
    {
        var product = await _products.GetByIdAsync(cmd.ProductId, ct)
            ?? throw new ProductNotFoundException(cmd.ProductId);

        product.AdjustStock(cmd.QuantityChange);

        var log = InventoryLog.Create(product.Id, cmd.QuantityChange, cmd.Reason);
        await _logs.AddAsync(log, ct);

        await _uow.SaveChangesAsync(ct);

        await _eventBus.PublishAsync(
            new StockUpdatedEvent(product.Id, product.StockQuantity, DateTime.UtcNow), ct);

        return new ProductResponse(product.Id, product.Name, product.Description, product.Price, product.StockQuantity, product.CreatedAt);
    }
}
