using Microsoft.EntityFrameworkCore;
using TS.Domain.UserDomain.Enums;
using TS.IdentityServices.DTOs;
using TS.IdentityServices.Interfaces;
using TS.Persistence.Context;

namespace TS.Persistence.QueryServices;

public class EFIdentityUserQueryService(ApplicationDbContext context) : IIdentityUserQueryService
{
    public async Task<UserForClaim?> GetUserByProviderAsync(string providerKey, ProviderType providerType, CancellationToken ct)
    {
        return await context.Users
            .Where(u => u.ExternalIdentityLinks.Any(p => 
                p.ProviderType == providerType &&
                p.ProviderKey == providerKey))
            .Select(u => UserForClaim.FromUser(u))
            .FirstOrDefaultAsync(ct);
    }
}