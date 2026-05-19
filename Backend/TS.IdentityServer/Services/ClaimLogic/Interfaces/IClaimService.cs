using System.Security.Claims;
using TS.IdentityServices.DTOs;

namespace TS.IdentityServer.Services.ClaimLogic.Interfaces;

public interface IClaimService
{
    Guid GetUserGuid(string userIdClaim);

    ClaimsPrincipal GenerateClaims(UserForClaim user);
}