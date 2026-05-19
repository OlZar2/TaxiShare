using TS.Domain.UserDomain;
using TS.Domain.UserDomain.Enums;
using TS.IdentityServices.DTOs;

namespace TS.IdentityServices.Interfaces;

public interface IIdentityUserRepository
{
    Task CreateAsync(User user, CancellationToken ct);

    Task<User?> GetByExternalProviderWithExternalLinksAndRolesAsync(ProviderType providerType, string providerKey, CancellationToken ct);

    Task<User?> GetByExternalProviderAsync(ProviderType providerType, string providerKey, CancellationToken ct);
    
    public Task UpdateAsync(User user, CancellationToken ct);

    Task<UserForClaim> GetUserForClaimInfoAsync(Guid userId, CancellationToken ct);
    
    Task<User> GetUserWithExternalProvidersAsync(Guid userId, CancellationToken ct);

    Task RemoveAsync(User user, CancellationToken ct);
}