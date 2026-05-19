using System.Security.Claims;
using Microsoft.Extensions.Options;
using TS.API.Options;
using TS.API.Services.ClaimLogic.Interfaces;

namespace TS.API.Services.ClaimLogic.Implementations;

public class ClaimService(IOptions<ClaimOptions> claimOptions) : IClaimService
{
    public Guid GetUserGuid(ClaimsPrincipal user)
    {
        var userIdClaim = user.Claims.FirstOrDefault(c => c.Type == claimOptions.Value.UserIdClaimName)?.Value;
        
        if (!Guid.TryParse(userIdClaim, out var guid))
            throw new ArgumentException("Некорректный Id пользователя");

        return guid;
    }

    public Guid? GetNullableUserGuid(ClaimsPrincipal user)
    {
        var userIdClaim = user.Claims.FirstOrDefault(c => c.Type == claimOptions.Value.UserIdClaimName)?.Value;

        if (!Guid.TryParse(userIdClaim, out var guid))
            return null;

        return guid;
    }
}
