using Microsoft.AspNetCore;
using Microsoft.Extensions.Options;
using OpenIddict.Abstractions;
using OpenIddict.Server;
using TS.IdentityServer.Options;
using CookieOptions = Microsoft.AspNetCore.Http.CookieOptions;

namespace TS.IdentityServer.Handlers.RefreshToken;

public sealed class WriteRefreshTokenToCookie(
    IOptions<RefreshTokenOptions> refreshTokenOptions,
    IOptions<MyCookieOptions> myCookieOptions) :
    IOpenIddictServerHandler<OpenIddictServerEvents.ApplyTokenResponseContext>
{
    public ValueTask HandleAsync(OpenIddictServerEvents.ApplyTokenResponseContext context)
    {
        var refreshToken = (string?) context.Response.GetParameter(OpenIddictConstants.Parameters.RefreshToken);
        if (string.IsNullOrEmpty(refreshToken))
            return ValueTask.CompletedTask;

        var http = context.Transaction.GetHttpRequest()?.HttpContext;
        if (http is null) return ValueTask.CompletedTask;

        http.Response.Cookies.Append(refreshTokenOptions.Value.CookieName, refreshToken, new CookieOptions {
            HttpOnly = true,
            Secure   = true,
            SameSite = SameSiteMode.None,
            Path     = myCookieOptions.Value.Path,
            Expires  = DateTimeOffset.UtcNow.AddDays(refreshTokenOptions.Value.DaysLifeTime),
            Domain = myCookieOptions.Value.Domain
        });
        
        return ValueTask.CompletedTask;
    }
}