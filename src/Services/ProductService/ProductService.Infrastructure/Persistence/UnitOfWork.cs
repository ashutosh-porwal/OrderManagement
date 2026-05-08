using Shared.Contracts.Common;

namespace ProductService.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly ProductDbContext _context;

    public UnitOfWork(ProductDbContext context) => _context = context;

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _context.SaveChangesAsync(ct);

    public void Dispose() => _context.Dispose();
}
