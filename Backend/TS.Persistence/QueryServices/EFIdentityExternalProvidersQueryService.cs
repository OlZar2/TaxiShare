using Microsoft.EntityFrameworkCore;
using TS.Domain.UserDomain.Enums;
using TS.IdentityServices.Interfaces;
using TS.Persistence.Context;

namespace TS.Persistence.QueryServices;

public class EFIdentityExternalProvidersQueryService(ApplicationDbContext context) : IIdentityExternalProvidersQueryService
{
    public async Task<bool> IsExternalProviderBusy(ProviderType providerType, string providerKey, CancellationToken ct)
    {
        return await context.ExternalIdentityLinks
            .Where(e => e.ProviderType == providerType && e.ProviderKey == providerKey)
            .AnyAsync(ct);
    }
}