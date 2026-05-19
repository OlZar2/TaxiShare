using Microsoft.Extensions.Primitives;
using Microsoft.Net.Http.Headers;

namespace TS.IdentityServer.Middlewares;

public class CookieAccessTokenMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue(HeaderNames.Authorization, out StringValues auth) 
            || StringValues.IsNullOrEmpty(auth))
        {
            if (context.Request.Cookies.TryGetValue("at", out var token) && !string.IsNullOrWhiteSpace(token))
            {
                context.Request.Headers[HeaderNames.Authorization] = $"Bearer {token}";
            }
        }

        await next(context);
    }
}