using Microsoft.EntityFrameworkCore;
using TS.Domain.Shared.Exceptions;
using TS.Domain.UserDomain;
using TS.Domain.UserDomain.Enums;
using TS.IdentityServices.DTOs;
using TS.IdentityServices.Interfaces;
using TS.Persistence.Context;

namespace TS.Persistence.Repositories;

public class EFIdentityUserRepository(ApplicationDbContext context) : IIdentityUserRepository
{
    public async Task CreateAsync(User user, CancellationToken ct)
    {
        context.Add(user);
        await context.SaveChangesAsync(ct);
    }

    public async Task<User?> GetByExternalProviderWithExternalLinksAndRolesAsync(ProviderType providerType, string providerKey, CancellationToken ct)
    {
        return await context.Users
            .Include(u => u.ExternalIdentityLinks)
            .Include(u => u.Roles)
            .FirstOrDefaultAsync(
                u => u.ExternalIdentityLinks.Any(p => p.ProviderType == providerType && p.ProviderKey == providerKey),
                cancellationToken: ct);
    }
    
    public async Task<User?> GetByExternalProviderAsync(ProviderType providerType, string providerKey, CancellationToken ct)
    {
        return await context.Users
            .FirstOrDefaultAsync(
                u => u.ExternalIdentityLinks.Any(p => p.ProviderType == providerType && p.ProviderKey == providerKey),
                cancellationToken: ct);
    }

    public async Task UpdateAsync(User user, CancellationToken ct)
    {
        // await context.Requests
        //     .Where(r => r.Participants.Select(u => u.Id).Contains(user.Id) != null && placeIds.Contains(r.StartPlaceId.Value))
        //     .ExecuteUpdateAsync(
        //         s => s.SetProperty(r => r.StartPlaceId, r => null),
        //         ct);
        //
        // await context.Requests
        //     .Where(r => r.EndPlaceId != null && placeIds.Contains(r.EndPlaceId.Value))
        //     .ExecuteUpdateAsync(
        //         s => s.SetProperty(r => r.EndPlaceId, r => null),
        //         ct);
        await context.SaveChangesAsync(ct);
    }
    
    public async Task RemoveAsync(User user, CancellationToken ct)
    {
        context.Remove(user);
        await context.SaveChangesAsync(ct);
    }

    public async Task<UserForClaim> GetUserForClaimInfoAsync(Guid userId, CancellationToken ct)
    {
        return await context.Users
            .Where(u => u.Id == userId)
            .Select(u => new UserForClaim
            {
                Id = u.Id,
                Roles = u.Roles.Select(r => r.Name).ToArray(),
            })
            .FirstOrDefaultAsync(ct) ?? throw new NotFoundException(nameof(User));
    }

    public async Task<User> GetUserWithExternalProvidersAsync(Guid userId, CancellationToken ct)
    {
        return await context.Users
            .Where(u => u.Id == userId)
            .Include(u => u.ExternalIdentityLinks)
            .FirstOrDefaultAsync(ct) ?? throw new NotFoundException(nameof(User));
    }
}