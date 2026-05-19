using System.Security.Claims;

namespace TS.API.Services.ClaimLogic.Interfaces;

public interface IClaimService
{
    Guid GetUserGuid(ClaimsPrincipal user);
    Guid? GetNullableUserGuid(ClaimsPrincipal user);
}