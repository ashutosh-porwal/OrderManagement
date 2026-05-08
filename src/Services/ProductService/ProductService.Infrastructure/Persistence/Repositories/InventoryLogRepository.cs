using ProductService.Domain.Entities;
using ProductService.Domain.Interfaces;

namespace ProductService.Infrastructure.Persistence.Repositories;

public class InventoryLogRepository : Repository<InventoryLog>, IInventoryLogRepository
{
    public InventoryLogRepository(ProductDbContext context) : base(context) { }
}
