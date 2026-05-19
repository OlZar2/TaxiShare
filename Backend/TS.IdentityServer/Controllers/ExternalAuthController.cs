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
using TS.IdentityServer.Views.ExternalAuth.ViewModels;
using TS.IdentityServices.DTOs;
using TS.IdentityServices.ExternalAPI.VK;
using TS.IdentityServices.Models;
using TS.IdentityServices.Services.UserLogic.Interfaces;

namespace TS.IdentityServer.Controllers;

public sealed class ExternalAuthController(
    IOptions<LocalAuthorizationOptions> localAuthorizationOptions,
    IOptions<TelegramOptions> tgOptions,
    IOptions<RedirectOptions> redirectOptions,
    IClaimService claimService,
    IIdentityUserService userService,
    VkApiService vkApiService)
    : Controller
{
    private readonly LocalAuthorizationOptions _localAuthorizationOptions = localAuthorizationOptions.Value;
    private readonly TelegramOptions _tgOptions = tgOptions.Value;
    private readonly RedirectOptions _redirectOptions = redirectOptions.Value;
    
    [HttpGet("/login")]
    public IActionResult Login([FromQuery] string returnUrl)
    {
        if (string.IsNullOrWhiteSpace(returnUrl) || !Url.IsLocalUrl(returnUrl))
            return BadRequest("Invalid returnUrl");

        return View(new LoginVM { ReturnUrl = returnUrl });
    }
    
    [HttpGet("/login/vk", Name = "LoginVk")]
    public IActionResult LoginVk([FromQuery] string returnUrl)
    {
        if (string.IsNullOrWhiteSpace(returnUrl) || !Url.IsLocalUrl(returnUrl))
            return BadRequest("Invalid returnUrl");

        var props = new AuthenticationProperties
        {
            RedirectUri = returnUrl,
            Items =
            {
                ["flow"] = "login"
            }
        };

        props.SetString(
            OpenIddictClientAspNetCoreConstants.Properties.ProviderName,
            OpenIddictClientWebIntegrationConstants.Providers.VkId
        );

        return Challenge(props, OpenIddictClientAspNetCoreDefaults.AuthenticationScheme);
    }
    
    [AllowAnonymous]
    [HttpGet("/callback/login/vk")]
    public async Task<IActionResult> VkCallback(CancellationToken ct)
    {
        var external = await HttpContext.AuthenticateAsync(OpenIddictClientAspNetCoreDefaults.AuthenticationScheme);
        if (!external.Succeeded || external.Principal is null)
            return Forbid(OpenIddictClientAspNetCoreDefaults.AuthenticationScheme);

        var flow = "login";
        if (external.Properties?.Items != null &&
            external.Properties.Items.TryGetValue("flow", out var flowValue) &&
            !string.IsNullOrWhiteSpace(flowValue))
        {
            flow = flowValue;
        }

        if (flow == "link")
        {
            if (external.Properties?.Items == null ||
                !external.Properties.Items.TryGetValue("current_user_id", out var currentUserIdStr) ||
                !Guid.TryParse(currentUserIdStr, out var currentUserId))
            {
                return BadRequest("Missing current user context.");
            }

            var vkId =
                external.Principal.GetClaim("user_id");

            if (string.IsNullOrWhiteSpace(vkId))
                return BadRequest("Missing VK id.");

            await userService.LinkAccountAsync(new LinkAccountData
            {
                CurrentUserId = currentUserId,
                ProviderKey = vkId,
                ProviderType = ProviderType.Vk,
                Link = vkId
            }, ct);

            return Redirect(_redirectOptions.SpaMainPage);
        }
        if (flow == "login")
        {
            var redirect = external.Properties?.RedirectUri;
            if (redirect is null)
            {
                return BadRequest("Missing redirect.");
            }
            var principal = external.Principal;
            var externalUserId = principal.GetClaim("user_id");
            if(externalUserId is null)
                return Forbid();
            var localUser = await userService.FindByExternalAsync(ProviderType.Vk, externalUserId, ct);
        
            if (localUser is null)
            {
                var externalUserInfo = await vkApiService.GetUserInfoAsync(externalUserId);
                if (externalUserInfo is null)
                    return Forbid();
            
                localUser = await userService.CreateFromExternalAsync(new ExternalUser
                {
                    ProviderType = ProviderType.Vk,
                    ProviderKey = externalUserId,
                    Name = externalUserInfo.FirstName,
                    Surname = externalUserInfo.LastName,
                    AvatarUrl = externalUserInfo.AvatarUrl,
                    ExternalLink = externalUserId
                }, ct);
            }

            await HttpContext.SignInAsync(localAuthorizationOptions.Value.SchemeName,
                claimService.GenerateClaims(localUser));
            
            return LocalRedirect(redirect);
        }
        
        return BadRequest();
    }
    
    [HttpGet("/login/tg", Name = "LoginTg")]
    public IActionResult LoginTelegram([FromQuery] string returnUrl)
    {
        if (string.IsNullOrWhiteSpace(returnUrl) || !Url.IsLocalUrl(returnUrl))
            return BadRequest("Invalid returnUrl");

        var callbackUrl = Url.Content(_redirectOptions.TgCallback) + "?returnUrl=" + Uri.EscapeDataString(returnUrl);

        return View(new LoginTelegramVM
        {
            CallbackUrl = callbackUrl,
            BotName = _tgOptions.BotName
        });
    }
    
    [HttpGet("~/callback/login/tg")]
    public async Task<IActionResult> TelegramCallback(
        [FromQuery] TelegramLoginRM loginRM,
        [FromQuery] string returnUrl,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(returnUrl) || !Url.IsLocalUrl(returnUrl))
            return BadRequest("Invalid returnUrl");
        
        if (!TelegramLoginValidator.Validate(loginRM, _tgOptions.BotKey))
            return Unauthorized();
        
        var localUser =
            await userService.FindByExternalAsync(ProviderType.Telegram, loginRM.Id, ct)
            ?? await userService.CreateFromExternalAsync(new ExternalUser
            {
                ProviderType = ProviderType.Telegram,
                ProviderKey  = loginRM.Id,
                Name         = loginRM.FirstName ?? loginRM.UserName ?? "Аноним",
                Surname      = loginRM.LastName,
                AvatarUrl    = loginRM.PhotoUrl,
                ExternalLink = loginRM.UserName
            }, ct);
        
        await HttpContext.SignInAsync(
            _localAuthorizationOptions.SchemeName,
            claimService.GenerateClaims(localUser)
        );

        return LocalRedirect(returnUrl);
    }
    
    [HttpGet("/ProviderAlreadyUsed")]
    public IActionResult ProviderAlreadyUsed()
    {
        return View();
    }
}