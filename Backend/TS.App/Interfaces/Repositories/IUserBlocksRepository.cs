using TS.Domain.UserDomain;

namespace TS.App.Interfaces.Repositories;

public interface IUserBlocksRepository
{
    Task AddAsync(UserBlock userBlock, CancellationToken ct);
    
    Task<UserBlock> GetActiveForUserAsync(Guid id, CancellationToken ct);
}