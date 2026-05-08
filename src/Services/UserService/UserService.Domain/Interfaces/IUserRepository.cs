using Shared.Contracts.Common;
using UserService.Domain.Entities;

namespace UserService.Domain.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
}
