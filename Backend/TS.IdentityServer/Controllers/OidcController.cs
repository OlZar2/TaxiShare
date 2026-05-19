using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using TS.Domain.Shared.Errors;
using TS.IdentityServer.Options;
using TS.IdentityServer.Services.ClaimLogic.Interfaces;
using TS.IdentityServices.Services.UserLogic.Interfaces;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace TS.IdentityServer.Controllers;

[ApiController]
public class OidcController(
    IIdentityUserService identityUserService,
    IClaimService claimService,
    IOptions<RefreshTokenOptions> refreshTokenOptions,
    IOptions<AccessTokenOptions> accessTokenOptions,
    IOptions<RedirectOptions> redirectOptions,
    IOptions<MyCookieOptions> myCookieOptions,
    IOptions<LocalAuthorizationOptions> localAuthorizationOptions) : ControllerBase
{
    [HttpGet("/connect/authorize")]
    [IgnoreAntiforgeryToken]
    public IActionResult AuthorizeEndpoint()
    {
        var oidcReq = HttpContext.GetOpenIddictServerRequest();
        
        if (oidcReq is null)
            return BadRequest("This endpoint must be invoked by an OpenID Connect authorize request.");
        
        if (!User.Identity?.IsAuthenticated ?? true)
        {
            var returnUrl = Request.PathBase + Request.Path + QueryString.Create(Request.Query);
            return Redirect($"{redirectOptions.Value.LoginPath}?returnUrl={Uri.EscapeDataString(returnUrl)}");
        }

        User.SetScopes(Scopes.OfflineAccess, "ts-api");

        User.SetDestinations(_ => [Destinations.AccessToken]);
        
        HttpContext.Response.Cookies.Delete(localAuthorizationOptions.Value.CookieName);

        return SignIn(User, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }

    [HttpPost("connect/logout")]
    [HttpGet("connect/logout")]
    public IActionResult Logout()
    {
        var cookieOpts = new CookieOptions
        {
            Domain = myCookieOptions.Value.Domain,
            Path = myCookieOptions.Value.Path,
        };

        Response.Cookies.Delete(refreshTokenOptions.Value.CookieName, cookieOpts);
        Response.Cookies.Delete(accessTokenOptions.Value.CookieName, cookieOpts);
        
        return SignOut(
            new AuthenticationProperties
            {
                RedirectUri = redirectOptions.Value.LogoutRedirect
            },
            OpenIddictServerAspNetCoreDefaults.AuthenticationScheme
        );
    }
    
    [HttpPost("~/connect/token")]
    public async Task<IActionResult> Exchange(CancellationToken ct)
    {
        var request = HttpContext.GetOpenIddictServerRequest()
                      ?? throw new InvalidOperationException("OpenIddict request is missing.");

        if (request.IsAuthorizationCodeGrantType())
        {
            var result = await HttpContext.AuthenticateAsync(
                OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

            if (!result.Succeeded || result.Principal is null)
                return Forbid(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            
            var subject = result.Principal.GetClaim(Claims.Subject);
            if (subject is null)
                return Forbid(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

            var userId = claimService.GetUserGuid(subject);

            var blockingInfo = await identityUserService.IsUserBlockedAsync(userId, ct);
            if (blockingInfo.IsBlocked)
            {
                var properties = new AuthenticationProperties(new Dictionary<string, string?>
                {
                    [OpenIddictServerAspNetCoreConstants.Properties.Error] =
                        IssueCodes.User.UserBlocked,

                    [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] =
                        blockingInfo.Message,
                });

                return Forbid(properties, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            }
            
            return SignIn(result.Principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        }
        if (request.IsRefreshTokenGrantType())
        {
            var result = await HttpContext.AuthenticateAsync(
                OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

            if (!result.Succeeded || result.Principal is null)
                return Forbid(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

            var subject = result.Principal.GetClaim(Claims.Subject);
            if (subject is null)
            {
                return Forbid(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            }

            var userId = claimService.GetUserGuid(subject);
            var blockingInfo = await identityUserService.IsUserBlockedAsync(userId, ct);
            if (blockingInfo.IsBlocked)
            {
                var properties = new AuthenticationProperties(new Dictionary<string, string?>
                {
                    [OpenIddictServerAspNetCoreConstants.Properties.Error] =
                        IssueCodes.User.UserBlocked,

                    [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] =
                        blockingInfo.Message,
                });

                return Forbid(properties, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
            }
            
            var user = await identityUserService.GetUserForClaimByIdAsync(userId, ct);
            var principal = claimService.GenerateClaims(user);
            return SignIn(principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        } 
        return BadRequest();
    }
    
    [HttpPost("~/debug/impersonate")]
    public async Task<IActionResult> Impersonate([FromQuery] Guid userId, CancellationToken ct,
        [FromServices] IHostEnvironment env)
    {
        if (!env.IsDevelopment())
            return NotFound();

        var user = await identityUserService.GetUserForClaimByIdAsync(userId, ct);
        
        await HttpContext.SignInAsync(localAuthorizationOptions.Value.SchemeName, claimService.GenerateClaims(user));

        return Ok();
    }
}