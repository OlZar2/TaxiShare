using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using OpenIddict.Abstractions;
using OpenIddict.Client.AspNetCore;
using OpenIddict.Client.WebIntegration;
using TS.Domain.UserDomain.Enums;
using TS.IdentityServer.Controllers.RequestModels;
using TS.IdentityServer.Options;
using TS.IdentityServer.Services;
using TS.IdentityServer.Services.ClaimLogic.Interfaces;
using TS.IdentityServices.DTOs;
using TS.IdentityServices.Services.UserLogic.Interfaces;

namespace TS.IdentityServer.Controllers;

public class AccountLinkController(
    IOptions<TelegramOptions> tgOptions,
    IOptions<RedirectOptions> redirectOptions,
    IIdentityUserService userService,
    IClaimService claimService)
    : Controller
{
    private readonly TelegramOptions _tgOptions = tgOptions.Value;
    private readonly RedirectOptions _redirectOptions = redirectOptions.Value;

    [Authorize(AuthenticationSchemes = "App")]
    [HttpGet("/link/vk")]
    public IActionResult LinkVk()
    {
        var subject = User.FindFirst(OpenIddictConstants.Claims.Subject)?.Value;
        if (string.IsNullOrWhiteSpace(subject))
            return Unauthorized();
        
        var props = new AuthenticationProperties
        {
            RedirectUri = _redirectOptions.VkCallback,
            Items =
            {
                ["flow"] = "link",
                ["current_user_id"] = claimService.GetUserGuid(subject).ToString()
            }
        };

        props.SetString(
            OpenIddictClientAspNetCoreConstants.Properties.ProviderName,
            OpenIddictClientWebIntegrationConstants.Providers.VkId
        );
        
        props.SetString(
            OpenIddictClientAspNetCoreConstants.Properties.GrantType,
            OpenIddictConstants.GrantTypes.AuthorizationCode
        );

        props.SetString(
            OpenIddictClientAspNetCoreConstants.Properties.ResponseType,
            OpenIddictConstants.ResponseTypes.Code
        );
        
        return Challenge(props, OpenIddictClientAspNetCoreDefaults.AuthenticationScheme);
    }
    
    [HttpGet("/link/tg")]
    public IActionResult LinkTelegram()
    {
        return View();
    }
    
    [HttpGet("~/callback/link/tg")]
    [Authorize(AuthenticationSchemes = "App")]
    public async Task<IActionResult> LinkTelegramCallback(
        [FromQuery] TelegramLoginRM loginRM,
        CancellationToken ct)
    {
        var subject = User.FindFirst(OpenIddictConstants.Claims.Subject)?.Value;
        if (string.IsNullOrWhiteSpace(subject))
            return Unauthorized();
        
        var currentUserId = claimService.GetUserGuid(subject);

        var ok = TelegramLoginValidator.Validate(loginRM, _tgOptions.BotKey);
        if (!ok) return BadRequest();

        await userService.LinkAccountAsync(new LinkAccountData
        {
            CurrentUserId = currentUserId,
            ProviderKey = loginRM.Id,
            Link = loginRM.UserName,
            ProviderType = ProviderType.Telegram
        }, ct);

        return Redirect(_redirectOptions.SpaMainPage);
    }
}