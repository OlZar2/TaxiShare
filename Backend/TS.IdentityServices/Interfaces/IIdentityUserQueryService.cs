using TS.Domain.UserDomain.Enums;
using TS.IdentityServices.DTOs;

namespace TS.IdentityServices.Interfaces;

public interface IIdentityUserQueryService
{
    Task<UserForClaim?> GetUserByProviderAsync(string providerKey, ProviderType providerType, CancellationToken ct);
}