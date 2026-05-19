using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;
using OpenIddict.Server;
using TS.IdentityServer.Handlers.AccessToken;
using TS.IdentityServer.Handlers.RefreshToken;
using TS.IdentityServer.Options;
using TS.IdentityServer.Secrets;

namespace TS.IdentityServer.Configurations.OpenIdDict;

public static class OpenIddictServerConfiguration
{
    public static OpenIddictBuilder AddOpenIddictServer(
        this OpenIddictBuilder builder,
        IConfiguration configuration)
    {
        var jweOptions = configuration.GetSection(nameof(JweOptions)).Get<JweOptions>();
        var refreshTokenOptions = configuration.GetSection(nameof(RefreshTokenOptions)).Get<RefreshTokenOptions>();
        var accessTokenOptions = configuration.GetSection(nameof(AccessTokenOptions)).Get<AccessTokenOptions>();
        var openIddictOptions = configuration.GetSection(nameof(OpenIddictOptions)).Get<OpenIddictOptions>();
        var secretsOptions = configuration.GetSection(nameof(SecretsOptions)).Get<SecretsOptions>();
        
        if(jweOptions == null)
            throw new InvalidOperationException("JweOptions is null");
        if(refreshTokenOptions == null)
            throw new InvalidOperationException("refreshTokenOptions is null");
        if(accessTokenOptions == null)
            throw new InvalidOperationException("accessTokenOptions is null");
        if(openIddictOptions == null)
            throw new InvalidOperationException("openIddictOptions is null");
        if(secretsOptions == null)
            throw new InvalidOperationException("secretsOptions is null");
        
        builder.AddServer(options =>
        {
            options.SetAuthorizationEndpointUris("connect/authorize")
                .SetTokenEndpointUris("connect/token")
                .SetEndSessionEndpointUris("/connect/logout");

            options.AllowAuthorizationCodeFlow()
                .AllowRefreshTokenFlow();
            
            options.SetIssuer(new Uri(openIddictOptions.IssuerUri));

            options.AddEncryptionKey(new SymmetricSecurityKey(
                Convert.FromBase64String(jweOptions.EncryptionKey)));

            options.RegisterScopes(OpenIddictConstants.Scopes.Profile, OpenIddictConstants.Scopes.Email, "ts-api");

            var certificate = SelectelSigningCertBuilder.BuildSigningCert(secretsOptions).Result;
            options.AddSigningCertificate(certificate);

            options.UseAspNetCore()
                .EnableAuthorizationEndpointPassthrough()
                .EnableTokenEndpointPassthrough()
                .DisableTransportSecurityRequirement()
                .EnableEndSessionEndpointPassthrough()
                .EnableStatusCodePagesIntegration();

            options.AddEventHandler<OpenIddictServerEvents.ExtractTokenRequestContext>(b =>
                b.UseScopedHandler<ReadRefreshTokenFromCookie>());
            
            options.AddEventHandler<OpenIddictServerEvents.ApplyTokenResponseContext>(b =>
                b.UseScopedHandler<WriteRefreshTokenToCookie>());

            options.AddEventHandler<OpenIddictServerEvents.ApplyTokenResponseContext>(b =>
                b.UseScopedHandler<WriteAccessTokenToCookie>());

            options.SetAccessTokenLifetime(TimeSpan.FromMinutes(accessTokenOptions.MinutesLifeTime));
            options.SetRefreshTokenLifetime(TimeSpan.FromDays(refreshTokenOptions.DaysLifeTime));
        });
        
        return builder;
    }
}