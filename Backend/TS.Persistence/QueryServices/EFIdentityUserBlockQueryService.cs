using Microsoft.EntityFrameworkCore;
using TS.Domain.Shared.Exceptions;
using TS.Domain.UserDomain;
using TS.IdentityServices.Interfaces;
using TS.Persistence.Context;

namespace TS.Persistence.QueryServices;

public class EFIdentityUserBlockQueryService(ApplicationDbContext context) : IIdentityUserBlockQueryService
{
    public async Task<string> GetBlockingMessageByUserIdAsync(Guid userId, CancellationToken ct)
    {
       return await context.UserBlocks
                  .Where(ub => ub.UserId == userId && ub.UnblockedAt == null)
                  .Select(ub => ub.Message)
                  .FirstOrDefaultAsync(ct)
           ?? throw new NotFoundException(nameof(UserBlock));
    }

    public async Task<bool> HasActiveBlocksByUserId(Guid userId, CancellationToken ct)
    {
        return await context.UserBlocks.Where(ub => ub.UserId == userId && ub.UnblockedAt == null).AnyAsync(ct);
    }
}