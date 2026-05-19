using Microsoft.EntityFrameworkCore;
using TS.App.Interfaces.Repositories;
using TS.Domain.Shared.Exceptions;
using TS.Domain.UserDomain;
using TS.Persistence.Context;

namespace TS.Persistence.Repositories;

public class EFUserBlocksRepository(ApplicationDbContext context) : IUserBlocksRepository
{
    public async Task AddAsync(UserBlock userBlock, CancellationToken ct)
    {
        context.UserBlocks.Add(userBlock);
        await context.SaveChangesAsync(ct);
    }

    public async Task<UserBlock> GetActiveForUserAsync(Guid id, CancellationToken ct)
    {
        var userBlock = await context.UserBlocks
                            .Where(ub => ub.UserId == id && ub.UnblockedAt == null)
                            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException(nameof(UserBlock));
        
        return userBlock;
    }
}