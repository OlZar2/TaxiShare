using OpenIddict.Abstractions;
using TS.IdentityServer.Options;

namespace TS.IdentityServer.Seeders;

public static class OpeniddictSeeder
{
    public static async Task SeedClientsScopesAsync(this WebApplication app, IConfiguration configuration)
    {
        var clientOptions = configuration.GetSection(nameof(ClientOptions)).Get<ClientOptions>();
        
        if(clientOptions == null)
            throw new InvalidOperationException("secretsOptions is null");
        await using var scope = app.Services.CreateAsyncScope();
        
        var applicationManager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();
        await SeedClientsAsync(applicationManager, clientOptions);
            
        var scopeManager = scope.ServiceProvider.GetRequiredService<IOpenIddictScopeManager>();
        await SeedScopesAsync(scopeManager);
    }

    private static async Task SeedClientsAsync(IOpenIddictApplicationManager applicationManager, ClientOptions clientOptions)
    {
        if (await applicationManager.FindByClientIdAsync("spa") is null)
        {
            await applicationManager.CreateAsync(new OpenIddictApplicationDescriptor
            {
                ClientId = "spa",
                ClientType = OpenIddictConstants.ClientTypes.Public,
                RedirectUris =
                {
                    new Uri(clientOptions.RedirectUri),
                },
                Permissions =
                {
                    OpenIddictConstants.Permissions.Endpoints.Authorization,
                    OpenIddictConstants.Permissions.Endpoints.EndSession,
                    OpenIddictConstants.Permissions.Endpoints.Token,
                    OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,
                    OpenIddictConstants.Permissions.GrantTypes.RefreshToken,
                    OpenIddictConstants.Permissions.ResponseTypes.Code,

                    OpenIddictConstants.Permissions.Scopes.Email,
                    OpenIddictConstants.Permissions.Scopes.Profile,
                    OpenIddictConstants.Permissions.Scopes.Roles,

                    OpenIddictConstants.Permissions.Prefixes.Scope + "ts-api",
                },
                Requirements =
                {
                    OpenIddictConstants.Requirements.Features.ProofKeyForCodeExchange,
                },
            });
        }

        if (await applicationManager.FindByClientIdAsync("telegram-bot") is null)
        {
            await applicationManager.CreateAsync(new OpenIddictApplicationDescriptor
            {
                ClientId = "telegram-bot",
                ClientType = OpenIddictConstants.ClientTypes.Public,
                RedirectUris =
                {
                    new Uri("https://ts-app.loca.lt/bot/oauth/callback")
                },
                Permissions =
                {
                    OpenIddictConstants.Permissions.Endpoints.Authorization,
                    OpenIddictConstants.Permissions.Endpoints.Token,

                    OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,
                    OpenIddictConstants.Permissions.GrantTypes.RefreshToken,
                    OpenIddictConstants.Permissions.ResponseTypes.Code,

                    OpenIddictConstants.Permissions.Prefixes.Scope + "ts-api",
                },
                Requirements =
                {
                    OpenIddictConstants.Requirements.Features.ProofKeyForCodeExchange,
                },
            });
        }
    }

    private static async Task SeedScopesAsync(IOpenIddictScopeManager scopeManager)
    {
        if (await scopeManager.FindByNameAsync("ts-api") is null)
        {
            await scopeManager.CreateAsync(new OpenIddictScopeDescriptor
            {
                Name = "ts-api",
                Resources =
                {
                    "resource_server_1"
                }
            });
        }
    }
}