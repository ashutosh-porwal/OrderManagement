using ProductService.Domain.Entities;
using Shared.Contracts.Common;

namespace ProductService.Domain.Interfaces;

public interface IInventoryLogRepository : IRepository<InventoryLog>
{
}
