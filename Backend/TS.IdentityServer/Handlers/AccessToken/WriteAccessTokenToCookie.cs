using Microsoft.AspNetCore;
using Microsoft.Extensions.Options;
using OpenIddict.Abstractions;
using OpenIddict.Server;
using TS.IdentityServer.Options;

namespace TS.IdentityServer.Handlers.AccessToken;

public sealed class WriteAccessTokenToCookie(
    IOptions<AccessTokenOptions> accessTokenOptions,
    IOptions<MyCookieOptions> myCookieOptions) :
    IOpenIddictServerHandler<OpenIddictServerEvents.ApplyTokenResponseContext>
{
    public ValueTask HandleAsync(OpenIddictServerEvents.ApplyTokenResponseContext context)
    {
        var accessToken = (string?)context.Response.GetParameter(OpenIddictConstants.Parameters.AccessToken);
        if (string.IsNullOrEmpty(accessToken))
            return ValueTask.CompletedTask;

        var expires = context.Response.ExpiresIn != null
            ? DateTimeOffset.UtcNow.AddSeconds((double)context.Response.ExpiresIn)
            : (DateTimeOffset?)null;
        
        var http = context.Transaction.GetHttpRequest()?.HttpContext;
        if (http is null) return ValueTask.CompletedTask;

        http.Response.Cookies.Append(accessTokenOptions.Value.CookieName, accessToken, new CookieOptions {
            HttpOnly = true,
            Secure   = true,
            SameSite = SameSiteMode.None,
            Path     = myCookieOptions.Value.Path,
            Expires  = expires,
            Domain = myCookieOptions.Value.Domain,
        });
        
        return ValueTask.CompletedTask;
    }
}