using OpenIddict.Validation.AspNetCore;

namespace TS.IdentityServer.Configurations.Authentication;

public static class AuthenticationConfiguration
{
    public static IServiceCollection AddLocalCookieAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(options =>
            {
                options.DefaultScheme = "Local";
            })
            .AddPolicyScheme("App", "App auth", options =>
            {
                options.ForwardDefaultSelector = context =>
                {
                    // если есть Authorization: Bearer -> используем validation
                    var auth = context.Request.Headers["Authorization"].ToString();
                    if (!string.IsNullOrWhiteSpace(auth) && auth.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                        return OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme;
            
                    // иначе cookie
                    return "Local";
                };
            })
            .AddCookie("Local", o =>
            {
                o.Cookie.Name = "__local";
                o.ExpireTimeSpan = TimeSpan.FromMinutes(10);
                o.SlidingExpiration = false;
                o.Cookie.HttpOnly = true;
                o.Cookie.SameSite = SameSiteMode.None;
            });

        return services;
    }
}