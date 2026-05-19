using System.Security.Claims;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using TS.IdentityServer.Services.ClaimLogic.Interfaces;
using TS.IdentityServices.DTOs;

namespace TS.IdentityServer.Services.ClaimLogic.Implementations;

public class ClaimService : IClaimService
{
    public Guid GetUserGuid(string userIdClaim)
    {
        if (!Guid.TryParse(userIdClaim, out var guid))
            throw new ArgumentException("Некорректный Id пользователя");

        return guid;
    }
    
    public ClaimsPrincipal GenerateClaims(UserForClaim user)
    {
        var identity = new ClaimsIdentity(
            OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
            nameType: OpenIddictConstants.Claims.Name,
            roleType: OpenIddictConstants.Claims.Role);

        identity.AddClaim(new Claim(OpenIddictConstants.Claims.Subject, user.Id.ToString())
            .SetDestinations(OpenIddictConstants.Destinations.AccessToken));

        foreach (var role in user.Roles)
        {
            identity.AddClaim(new Claim(OpenIddictConstants.Claims.Role, role)
                .SetDestinations(OpenIddictConstants.Destinations.AccessToken));
        }

        var principal = new ClaimsPrincipal(identity);
        return principal;
    }
}
