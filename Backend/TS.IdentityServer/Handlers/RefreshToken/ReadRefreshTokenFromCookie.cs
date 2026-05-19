using Microsoft.AspNetCore;
using Microsoft.Extensions.Options;
using OpenIddict.Abstractions;
using OpenIddict.Server;
using TS.IdentityServer.Options;

namespace TS.IdentityServer.Handlers.RefreshToken;

public sealed class ReadRefreshTokenFromCookie(IOptions<RefreshTokenOptions> refreshTokenOptions) :
    IOpenIddictServerHandler<OpenIddictServerEvents.ExtractTokenRequestContext>
{
    public ValueTask HandleAsync(OpenIddictServerEvents.ExtractTokenRequestContext context)
    {
        if ((context.Request is not null && !context.Request.IsRefreshTokenGrantType()) || context.Request is null)
            return default;
        
        if (string.IsNullOrEmpty(context.Request.RefreshToken))
        {
            var http = context.Transaction.GetHttpRequest()?.HttpContext;
            if (http is not null &&
                http.Request.Cookies.TryGetValue(refreshTokenOptions.Value.CookieName, out var rt) &&
                !string.IsNullOrEmpty(rt))
            {
                context.Request.RefreshToken = rt;
            }
        }

        return default;
    }
}