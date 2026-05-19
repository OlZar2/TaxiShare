using OpenIddict.Abstractions;
using OpenIddict.Validation.AspNetCore;
using TS.API.Options.AuthorizationOptions;

namespace TS.API.Configurations.Authorization;

public static class AuthorizationConfiguration
{
    public static IServiceCollection AddOpenIdDictAuthorization(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var authorizationOptions = configuration.GetSection(nameof(AuthorizationOptions)).Get<AuthorizationOptions>();
        if(authorizationOptions == null)
            throw new InvalidOperationException("AuthorizationOptions is null");
        
        services.AddAuthorization(options =>
        {
            options.AddPolicy(authorizationOptions.RequireTsApiClaimPolicy.PolicyName, policy =>
                policy.RequireClaim(OpenIddictConstants.Claims.Private.Scope, authorizationOptions.RequireTsApiClaimPolicy.RequiredClaim)
                    .AddAuthenticationSchemes(OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme)
                    .RequireAuthenticatedUser());
        });
        
        return services;
    }
}