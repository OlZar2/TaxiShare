using Microsoft.EntityFrameworkCore;
using TS.App.Interfaces.QueryServices;
using TS.Persistence.Context;

namespace TS.Persistence.QueryServices;

public class EfUserBlockQueryService(ApplicationDbContext context) : IUserBlockQueryService
{
    public async Task<int> GetActiveBlocksCountByUserId(Guid userId, CancellationToken ct)
    {
        return await context.UserBlocks.Where(ub => ub.UserId == userId && ub.UnblockedAt == null).CountAsync(ct);
    }
}